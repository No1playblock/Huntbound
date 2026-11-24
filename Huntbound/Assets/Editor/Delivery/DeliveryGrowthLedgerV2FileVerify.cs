using System;
using System.IO;
using System.Threading;
using UnityEngine;
#if !UNITY_EDITOR
using System.Diagnostics;
#endif

// Every fixture path must be within CODE-084 evidence. Never opens a production profile.
public static class DeliveryGrowthLedgerV2FileVerify
{
    private static int checks;
    private static string input, fixtures;
    [Serializable] private sealed class Counter { public int schemaVersion; public string profileId; public int value; }
    [Serializable] private sealed class RecordFixture
    {
        public int format;
        public string profileId, selectionId;
        public DeliveryGrowthWriterVersion writer;
        public bool initialized;
        public string payload;
    }
    [Serializable] private sealed class ReopenFixture
    {
        public string root, profile, instanceId, recipeRequestId, payloadHash, fileHash;
        public long expectedRevision;
    }
    private sealed class Faults { public bool Before, After, Read; }
    private static IDeliveryGrowthV2Store Atomic(string path)
    {
        var existing = new DeliveryProgressStore(path); // Actual existing atomic file implementation.
        return new DeliveryGrowthV2AtomicBridge(existing.Read, existing.CompareExchange);
    }
    private static IDeliveryGrowthV2Store Faulting(string path, Faults faults)
    {
        var inner = Atomic(path);
        return new DeliveryGrowthV2AtomicBridge(() =>
        {
            if (faults.Read) { faults.Read = false; throw new IOException("Injected read failure, not absence."); }
            return inner.Read();
        }, (expected, next) =>
        {
            if (faults.Before) { faults.Before = false; throw new IOException("Injected failure before atomic file commit."); }
            inner.CompareExchange(expected, next);
            if (faults.After) { faults.After = false; throw new IOException("Injected response failure after atomic file commit."); }
        });
    }
    private static void Check(bool result, string description)
    {
        if (!result) throw new InvalidOperationException("CODE084 FAILED: " + description);
        checks++;
    }
    private static void Reject(Action action, string description)
    {
        bool rejected = false;
        try { action(); }
        catch (IOException) { rejected = true; }
        catch (ArgumentException) { rejected = true; }
        catch (InvalidOperationException) { rejected = true; }
        catch (UnauthorizedAccessException) { rejected = true; }
        Check(rejected, description);
    }
    private static string Root(string root)
    {
        string full = Path.GetFullPath(root);
        if (!full.Replace('\\', '/').Contains("/evidence/CODE-084/")) throw new ArgumentException("Fixture root must be under CODE-084 evidence.");
        return full;
    }
    private static DeliveryGrowthV2Catalog Catalog() => JsonUtility.FromJson<DeliveryGrowthV2Catalog>(input);
    private static DeliveryGrowthV2ProfileFiles Files(string profile, Faults faults = null)
        => new(fixtures, profile, path => faults == null ? Atomic(path) : Faulting(path, faults));
    private static string Payload(string profile, int schema, int value) => JsonUtility.ToJson(new Counter { profileId = profile, schemaVersion = schema, value = value });
    private static string HashFile(string path) => DeliveryGrowthV2Catalog.Hash(File.ReadAllText(path));
    private static DeliveryGrowthV2Token Eligible(DeliveryGrowthLedgerV2 ledger)
    {
        var token = ledger.BeginRun(Guid.NewGuid(), "TEST_B", 1, 1); ledger.MarkEligible(token); return token;
    }
    public static string RunAll(string catalogJson, string root)
    {
        input = catalogJson; fixtures = Root(root); Directory.CreateDirectory(fixtures); checks = 0;
        SelectionAndCAS(); Recovery(); MissingAndCorrupt();
        return "CODE084 FILE CORE " + checks + " PASS\nActual DeliveryProgressStore + immutable writer container; isolated files only.";
    }

    private static void SelectionAndCAS()
    {
        string profile = Guid.NewGuid().ToString("D"); var files = Files(profile); var operation = Guid.NewGuid();
        Check(!Directory.Exists(Path.GetDirectoryName(files.RecordPath)), "constructor read-only/no profile creation");
        Reject(() => files.OpenExisting(DeliveryGrowthWriterVersion.V2), "missing existing profile is not new");
        Check(!File.Exists(files.RecordPath), "missing existing open no record creation");
        Reject(() => files.SelectNew(operation, (DeliveryGrowthWriterVersion)99), "unknown writer rejected");
        var selection = files.SelectNew(operation, DeliveryGrowthWriterVersion.V2); var store = files.Open(selection);
        Check(store.Read() == null && File.Exists(files.RecordPath), "valid selected new profile alone is empty");
        string selected = HashFile(files.RecordPath);
        files.SelectNew(operation, DeliveryGrowthWriterVersion.V2);
        Check(HashFile(files.RecordPath) == selected, "same selection ID is idempotent/no rewrite");
        Reject(() => files.SelectNew(Guid.NewGuid(), DeliveryGrowthWriterVersion.V1), "cannot switch v2 to v1");
        Reject(() => files.SelectNew(Guid.NewGuid(), DeliveryGrowthWriterVersion.V2), "cannot replace immutable selection identity");
        Reject(() => files.OpenExisting(DeliveryGrowthWriterVersion.V1), "wrong reader/writer selection");
        Reject(() => store.CompareExchange(null, Payload(profile, 1, 0)), "v2 cannot write v1 schema");
        Reject(() => store.CompareExchange(null, Payload(Guid.NewGuid().ToString("D"), 2, 0)), "foreign payload profile");
        Reject(() => store.CompareExchange(null, ""), "empty payload cannot reset profile");
        Check(HashFile(files.RecordPath) == selected, "invalid writer/payload attempts preserve selection file");

        string zero = Payload(profile, 2, 0), one = Payload(profile, 2, 1), two = Payload(profile, 2, 2);
        store.CompareExchange(null, zero);
        var reopenedFiles = Files(profile); var reopened = reopenedFiles.Open(reopenedFiles.OpenExisting(DeliveryGrowthWriterVersion.V2));
        Check(reopened.Read() == zero, "new object reopens exact actual file payload");
        store.CompareExchange(zero, one);
        Reject(() => reopened.CompareExchange(zero, two), "same expected payload second request stale");
        Check(reopened.Read() == one && files.OpenExisting(DeliveryGrowthWriterVersion.V2).selectionId == selection.selectionId, "one CAS succeeds, writer remains immutable");
        string before = HashFile(files.RecordPath); reopened.Read();
        Check(HashFile(files.RecordPath) == before, "readback preserves exact bytes");

        string v1Profile = Guid.NewGuid().ToString("D"); var v1 = Files(v1Profile); var v1Selection = v1.SelectNew(Guid.NewGuid(), DeliveryGrowthWriterVersion.V1);
        var v1Store = v1.Open(v1Selection); v1Store.CompareExchange(null, Payload(v1Profile, 1, 7));
        string v1Bytes = HashFile(v1.RecordPath);
        Reject(() => v1.OpenExisting(DeliveryGrowthWriterVersion.V2), "v1 selected profile denies v2");
        Reject(() => v1Store.CompareExchange(v1Store.Read(), Payload(v1Profile, 2, 8)), "v1 selected gateway denies v2 schema");
        Reject(() => files.Open(v1Selection), "foreign selection handle");
        Check(HashFile(v1.RecordPath) == v1Bytes, "synthetic v1 fixture preserved without running v1 ledger");
        Reject(() => new DeliveryGrowthV2ProfileFiles("relative", profile, Atomic), "relative profile root");
        Reject(() => new DeliveryGrowthV2ProfileFiles("C:drive-relative", profile, Atomic), "drive-relative profile root");
        Reject(() => new DeliveryGrowthV2ProfileFiles("\\root-relative", profile, Atomic), "root-relative path without explicit drive");
        Reject(() => new DeliveryGrowthV2ProfileFiles(fixtures, "../outside", Atomic), "profile traversal rejected");
    }

    private static void Recovery()
    {
        foreach (bool after in new[] { false, true })
        {
            string profile = Guid.NewGuid().ToString("D"); var fault = new Faults(); var files = Files(profile, fault);
            var selected = files.SelectNew(Guid.NewGuid(), DeliveryGrowthWriterVersion.V2);
            var ledger = new DeliveryGrowthLedgerV2(files.Open(selected), Catalog(), profile); var runId = Guid.NewGuid();
            fault.Before = !after; fault.After = after;
            Reject(() => ledger.BeginRun(runId, "TEST_B", 1, 1), "initial payload commit failure " + (after ? "after" : "before"));
            var fresh = Files(profile); var data = fresh.Open(fresh.OpenExisting(DeliveryGrowthWriterVersion.V2));
            Check((data.Read() != null) == after, "payload and initialization marker share atomic outcome");
            var reopened = new DeliveryGrowthLedgerV2(data, Catalog(), profile); reopened.BeginRun(runId, "TEST_B", 1, 1);
            Check(reopened.Snapshot.runs.Count == 1 && reopened.Snapshot.revision == 1 && reopened.Balance("TEST_PART") == 0,
                "first data retry does not initialize another run or payout");
        }
        foreach (bool after in new[] { false, true })
        {
            string profile = Guid.NewGuid().ToString("D"); var faults = new Faults(); var files = Files(profile, faults);
            var selection = files.SelectNew(Guid.NewGuid(), DeliveryGrowthWriterVersion.V2); var store = files.Open(selection);
            var ledger = new DeliveryGrowthLedgerV2(store, Catalog(), profile); var token = Eligible(ledger); string before = HashFile(files.RecordPath);
            faults.Before = !after; faults.After = after;
            Reject(() => ledger.Complete(token), "real-file settlement injected " + (after ? "after" : "before"));
            var freshFiles = Files(profile); var freshStore = freshFiles.Open(freshFiles.OpenExisting(DeliveryGrowthWriterVersion.V2));
            var fresh = new DeliveryGrowthLedgerV2(freshStore, Catalog(), profile);
            Check((fresh.Receipt(Guid.Parse(token.RunId)) != null) == after, "file determines actual settlement outcome");
            if (!after) Check(HashFile(files.RecordPath) == before, "before-write failure preserves bytes");
            var reward = fresh.Complete(token);
            Check(fresh.Balance("TEST_PART") == 9 && fresh.Balance("TEST_FABRIC") == 6 && fresh.Snapshot.equipment.Count == 1, "same settlement recovers both materials once");

            long expected = fresh.Snapshot.revision; var request = Guid.NewGuid();
            var injected = new DeliveryGrowthLedgerV2(store, Catalog(), profile);
            faults.Before = !after; faults.After = after;
            Reject(() => injected.ApplyRecipe(request, reward.equipment[0].instanceId, "TEST_MAINT", 1, 0, expected, injected.RecipeHash("TEST_MAINT", 1)),
                "real-file recipe injected " + (after ? "after" : "before"));
            var reloaded = new DeliveryGrowthLedgerV2(freshStore, Catalog(), profile);
            Check((reloaded.Receipt(request) != null) == after, "file determines actual recipe outcome");
            reloaded.ApplyRecipe(request, reward.equipment[0].instanceId, "TEST_MAINT", 1, 0, expected, reloaded.RecipeHash("TEST_MAINT", 1));
            Check(reloaded.Balance("TEST_PART") == 6 && reloaded.Balance("TEST_FABRIC") == 4 && reloaded.Snapshot.slots[0].level == 1 &&
                reloaded.Snapshot.receipts.Count == 2, "real-file recipe recovered, one cost vector/receipt");
            Check(freshFiles.OpenExisting(DeliveryGrowthWriterVersion.V2).selectionId == selection.selectionId, "failure/reload does not reselect writer");
            if (after)
            {
                var descriptor = new ReopenFixture { root = fixtures, profile = profile, instanceId = reward.equipment[0].instanceId,
                    recipeRequestId = request.ToString("D"), expectedRevision = expected, payloadHash = DeliveryGrowthV2Catalog.Hash(freshStore.Read()), fileHash = HashFile(files.RecordPath) };
                File.WriteAllText(Path.Combine(fixtures, "reopen-fixture.json"), JsonUtility.ToJson(descriptor));
            }
        }
        string freshProfile = Guid.NewGuid().ToString("D"); var createFaults = new Faults { After = true }; var create = Files(freshProfile, createFaults);
        var stableId = Guid.NewGuid(); Reject(() => create.SelectNew(stableId, DeliveryGrowthWriterVersion.V2), "selection response error after atomic commit");
        var recovered = create.SelectNew(stableId, DeliveryGrowthWriterVersion.V2);
        Check(create.Open(recovered).Read() == null, "same creation selection recovers valid empty state");
        createFaults.Read = true;
        Reject(() => create.OpenExisting(DeliveryGrowthWriterVersion.V2), "read I/O is not absence/new profile");
        Check(create.Open(recovered).Read() == null, "transient read I/O did not initialize data");

        string interruptedProfile = Guid.NewGuid().ToString("D"); var beforeCreate = Files(interruptedProfile, new Faults { Before = true });
        var createId = Guid.NewGuid(); Reject(() => beforeCreate.SelectNew(createId, DeliveryGrowthWriterVersion.V2), "creation before manifest write interrupted");
        Reject(() => beforeCreate.SelectNew(createId, DeliveryGrowthWriterVersion.V2), "ambiguous incomplete directory quarantined, not reset");
        Check(!File.Exists(beforeCreate.RecordPath), "incomplete creation did not invent a record");
    }

    private static void MissingAndCorrupt()
    {
        string legacy = Guid.NewGuid().ToString("D"); var legacyFiles = Files(legacy);
        Directory.CreateDirectory(Path.GetDirectoryName(legacyFiles.RecordPath));
        var unselectedLegacy = new DeliveryProgressStore(legacyFiles.RecordPath);
        unselectedLegacy.CompareExchange(null, Payload(legacy, 1, 123));
        string legacyHash = HashFile(legacyFiles.RecordPath);
        Reject(() => legacyFiles.OpenExisting(DeliveryGrowthWriterVersion.V1), "pre-existing unselected v1-shaped file not implicitly adopted");
        Reject(() => legacyFiles.SelectNew(Guid.NewGuid(), DeliveryGrowthWriterVersion.V2), "pre-existing v1 file not converted to v2 selection");
        Check(HashFile(legacyFiles.RecordPath) == legacyHash, "pre-existing synthetic payload preserved without copying/migration");
        foreach (Action<RecordFixture> corrupt in new Action<RecordFixture>[]
        {
            r => r.format = 99,
            r => r.writer = (DeliveryGrowthWriterVersion)99,
            r => r.profileId = Guid.NewGuid().ToString("D"),
            r => r.selectionId = "",
            r => { r.initialized = true; r.payload = ""; },
            r => r.payload = "unexpected uninitialised content"
        })
        {
            string profile = Guid.NewGuid().ToString("D"); var files = Files(profile);
            files.SelectNew(Guid.NewGuid(), DeliveryGrowthWriterVersion.V2);
            var raw = new DeliveryProgressStore(files.RecordPath); string original = raw.Read();
            var record = JsonUtility.FromJson<RecordFixture>(original); corrupt(record); raw.CompareExchange(original, JsonUtility.ToJson(record));
            string before = HashFile(files.RecordPath);
            Reject(() => files.OpenExisting(DeliveryGrowthWriterVersion.V2), "foreign/unknown/corrupt selection record");
            Reject(() => files.SelectNew(Guid.NewGuid(), DeliveryGrowthWriterVersion.V2), "corrupt selection cannot be initialized anew");
            Check(HashFile(files.RecordPath) == before, "corrupt selection preserved byte-for-byte");
        }
        string missing = Guid.NewGuid().ToString("D"); var missingFiles = Files(missing); var selection = missingFiles.SelectNew(Guid.NewGuid(), DeliveryGrowthWriterVersion.V2);
        Check(!File.Exists(missingFiles.RecordPath + ".bak"), "new selection has no replacement backup yet");
        File.Delete(missingFiles.RecordPath);
        Reject(() => missingFiles.OpenExisting(DeliveryGrowthWriterVersion.V2), "lost selection primary without backup is not new");
        Reject(() => missingFiles.SelectNew(Guid.Parse(selection.selectionId), DeliveryGrowthWriterVersion.V2), "stable creation ID cannot reset missing existing record");
        Check(!File.Exists(missingFiles.RecordPath), "lost primary not silently recreated");

        string backed = Guid.NewGuid().ToString("D"); var backupFiles = Files(backed); var backupSelection = backupFiles.SelectNew(Guid.NewGuid(), DeliveryGrowthWriterVersion.V2);
        var backupStore = backupFiles.Open(backupSelection); backupStore.CompareExchange(null, Payload(backed, 2, 1));
        string backupHash = HashFile(backupFiles.RecordPath + ".bak"); File.Delete(backupFiles.RecordPath);
        Reject(() => backupStore.Read(), "backup-only primary requires explicit recovery");
        Check(!File.Exists(backupFiles.RecordPath) && HashFile(backupFiles.RecordPath + ".bak") == backupHash, "backup neither promoted nor modified");

        string corruptEnvelope = Guid.NewGuid().ToString("D"); var broken = Files(corruptEnvelope); broken.SelectNew(Guid.NewGuid(), DeliveryGrowthWriterVersion.V2);
        File.WriteAllText(broken.RecordPath, "corrupt envelope");
        Reject(() => broken.OpenExisting(DeliveryGrowthWriterVersion.V2), "existing atomic envelope rejects corruption");
        Check(File.ReadAllText(broken.RecordPath) == "corrupt envelope", "corrupt file not erased");
    }

#if !UNITY_EDITOR
    public static int Child(string[] args)
    {
        try
        {
            if (args[0] == "race-child")
            {
                string root = Root(args[1]), profile = args[2], expected = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(args[3]));
                string next = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(args[4])), barrier = args[5], result = args[6];
                IDeliveryGrowthV2Store store = null; var timer = Stopwatch.StartNew();
                while (store == null && timer.ElapsedMilliseconds < 15000)
                {
                    try { var files = new DeliveryGrowthV2ProfileFiles(root, profile, Atomic); store = files.Open(files.OpenExisting(DeliveryGrowthWriterVersion.V2)); Check(store.Read() == expected, "child read common expected payload"); }
                    catch (IOException) { store = null; Thread.Sleep(10); }
                }
                if (store == null) throw new IOException("Race child setup timed out.");
                File.WriteAllText(result + ".ready", "ready");
                while (!File.Exists(barrier) && timer.ElapsedMilliseconds < 15000) Thread.Sleep(10);
                if (!File.Exists(barrier)) throw new IOException("Race barrier timed out.");
                try { store.CompareExchange(expected, next); File.WriteAllText(result, "success"); return 0; }
                catch (IOException error) { File.WriteAllText(result, "conflict: " + error.Message); return 3; }
            }
            if (args[0] == "reopen-child")
            {
                var descriptor = JsonUtility.FromJson<ReopenFixture>(File.ReadAllText(args[1])); Root(descriptor.root);
                var files = new DeliveryGrowthV2ProfileFiles(descriptor.root, descriptor.profile, Atomic);
                var store = files.Open(files.OpenExisting(DeliveryGrowthWriterVersion.V2));
                var ledger = new DeliveryGrowthLedgerV2(store, JsonUtility.FromJson<DeliveryGrowthV2Catalog>(File.ReadAllText(args[2])), descriptor.profile);
                Check(ledger.Balance("TEST_PART") == 6 && ledger.Balance("TEST_FABRIC") == 4 && ledger.Snapshot.slots[0].level == 1, "fresh process exact ledger reload");
                ledger.ApplyRecipe(Guid.Parse(descriptor.recipeRequestId), descriptor.instanceId, "TEST_MAINT", 1, 0,
                    descriptor.expectedRevision, ledger.RecipeHash("TEST_MAINT", 1));
                Check(DeliveryGrowthV2Catalog.Hash(store.Read()) == descriptor.payloadHash && HashFile(files.RecordPath) == descriptor.fileHash, "fresh process same receipt preserves payload/file bytes");
                File.WriteAllText(args[3], "reopen ledger/receipt/bytes PASS"); return 0;
            }
            throw new ArgumentException("Unknown CODE084 child mode.");
        }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }
    private static Process Spawn(string dll, params string[] arguments)
    {
        var start = new ProcessStartInfo("dotnet") { UseShellExecute = false, CreateNoWindow = true };
        start.ArgumentList.Add(dll); foreach (string argument in arguments) start.ArgumentList.Add(argument);
        return Process.Start(start) ?? throw new InvalidOperationException("Unable to start isolated child.");
    }
    private static void Wait(Process process)
    {
        if (!process.WaitForExit(20000)) { process.Kill(true); throw new IOException("Isolated child timed out."); }
    }
    public static string RunProcesses(string dll, string catalogPath, string root)
    {
        int before = checks; root = Root(root);
        string profile = Guid.NewGuid().ToString("D"); var files = new DeliveryGrowthV2ProfileFiles(root, profile, Atomic);
        var store = files.Open(files.SelectNew(Guid.NewGuid(), DeliveryGrowthWriterVersion.V2));
        string expected = Payload(profile, 2, 0), one = Payload(profile, 2, 1), two = Payload(profile, 2, 2); store.CompareExchange(null, expected);
        string race = Path.Combine(root, "race-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(race);
        string barrier = Path.Combine(race, "release"), aPath = Path.Combine(race, "a.txt"), bPath = Path.Combine(race, "b.txt");
        Func<string, string> encode = value => Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(value));
        using var a = Spawn(dll, "race-child", root, profile, encode(expected), encode(one), barrier, aPath);
        using var b = Spawn(dll, "race-child", root, profile, encode(expected), encode(two), barrier, bPath);
        var timer = Stopwatch.StartNew();
        while ((!File.Exists(aPath + ".ready") || !File.Exists(bPath + ".ready")) && timer.ElapsedMilliseconds < 15000)
        {
            if (a.HasExited || b.HasExited) throw new IOException("Race child exited before both were ready.");
            Thread.Sleep(10);
        }
        Check(File.Exists(aPath + ".ready") && File.Exists(bPath + ".ready"), "both independent processes read same expected value");
        File.WriteAllText(barrier, "go"); Wait(a); Wait(b);
        Check(a.ExitCode == 0 && b.ExitCode == 3 || a.ExitCode == 3 && b.ExitCode == 0, "two actual processes: one commit, one conflict");
        Check(store.Read() == one || store.Read() == two, "race final file is one complete payload");
        string reopenResult = Path.Combine(root, "reopen-process.txt");
        using var reopen = Spawn(dll, "reopen-child", Path.Combine(root, "reopen-fixture.json"), catalogPath, reopenResult); Wait(reopen);
        Check(reopen.ExitCode == 0 && File.ReadAllText(reopenResult).Contains("PASS"), "separate process ledger reload and idempotent receipt");
        return "CODE084 ACTUAL PROCESS " + (checks - before) + " PASS; race child exits " + a.ExitCode + "/" + b.ExitCode + ", reopen exit " + reopen.ExitCode;
    }
#endif

#if UNITY_EDITOR
    public static void RunBatch()
    {
        if (!Application.dataPath.Replace('\\', '/').Contains("/evidence/CODE-084/Huntbound/Assets")) throw new InvalidOperationException("CODE084 requires isolated project.");
        string task = Directory.GetParent(Application.dataPath).Parent.FullName;
        string report = RunAll(File.ReadAllText(Path.Combine(Application.dataPath, "TestCatalog.json")), Path.Combine(task, "unity-fixtures"));
        File.WriteAllText(Path.Combine(task, "unity-result.txt"), report); Debug.Log(report);
    }
#endif
}
