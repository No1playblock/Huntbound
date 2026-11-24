using System;
using System.IO;
using UnityEngine;

// Composition adapter: callers can reuse DeliveryProgressStore.Read/CompareExchange without
// making the independent V2 module depend on any v1 model, factory or production path.
public sealed class DeliveryGrowthV2AtomicBridge : IDeliveryGrowthV2Store
{
    private readonly Func<string> read;
    private readonly Action<string, string> exchange;
    public DeliveryGrowthV2AtomicBridge(Func<string> read, Action<string, string> exchange)
    { this.read = read ?? throw new ArgumentNullException(nameof(read)); this.exchange = exchange ?? throw new ArgumentNullException(nameof(exchange)); }
    public string Read() => read();
    public void CompareExchange(string expected, string replacement) => exchange(expected, replacement);
}

public enum DeliveryGrowthWriterVersion { V1 = 1, V2 = 2 }
[Serializable] public sealed class DeliveryGrowthWriterSelection
{
    public string profileId, selectionId;
    public DeliveryGrowthWriterVersion writer;
}

// Opt-in, explicit-root test/profile boundary. No live writer switching or migration.
// The immutable selection and its payload share ONE atomic backend record, so the first
// data write cannot commit independently from an "initialised" flag in another file.
public sealed class DeliveryGrowthV2ProfileFiles
{
    [Serializable] private sealed class Record
    {
        public int format;
        public string profileId, selectionId;
        public DeliveryGrowthWriterVersion writer;
        public bool initialized;
        public string payload = "";
    }
    [Serializable] private sealed class Header { public int schemaVersion = 0; public string profileId = ""; }
    private readonly string root, profile, directory, gatePath;
    private readonly Func<string, IDeliveryGrowthV2Store> atomicFactory;
    public string RecordPath { get; }

    public DeliveryGrowthV2ProfileFiles(string isolatedRoot, string profileId, Func<string, IDeliveryGrowthV2Store> atomicFactory)
    {
        if (string.IsNullOrWhiteSpace(isolatedRoot) || !Path.IsPathRooted(isolatedRoot)) throw new ArgumentException("Provide an explicit absolute profile root.");
        if (!Guid.TryParseExact(profileId, "D", out var id) || id == Guid.Empty) throw new ArgumentException("Invalid profile ID.");
        string full = Path.GetFullPath(isolatedRoot);
        if (!string.Equals(Path.GetPathRoot(isolatedRoot), Path.GetPathRoot(full), StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Drive-relative/root-relative paths are not explicit absolute roots.");
        root = full; profile = profileId;
        directory = Path.Combine(root, profile); gatePath = Path.Combine(root, profile + ".writer.lock");
        RecordPath = Path.Combine(directory, "profile.json");
        this.atomicFactory = atomicFactory ?? throw new ArgumentNullException(nameof(atomicFactory));
    }
    private static void Writer(DeliveryGrowthWriterVersion writer)
    { if (!Enum.IsDefined(typeof(DeliveryGrowthWriterVersion), writer)) throw new ArgumentException("Unknown writer version."); }
    private FileStream Gate(bool creating) => Gate(creating, out _);
    private FileStream Gate(bool creating, out bool freshMarker)
    {
        freshMarker = false;
        if (creating) Directory.CreateDirectory(root);
        else if (!Directory.Exists(directory)) throw new IOException("Existing profile directory is missing; not a new profile.");
        if (creating)
        {
            try
            {
                var first = new FileStream(gatePath, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None);
                freshMarker = true; return first;
            }
            catch (IOException) when (File.Exists(gatePath))
            { return new FileStream(gatePath, FileMode.Open, FileAccess.ReadWrite, FileShare.None); }
        }
        return new FileStream(gatePath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
    }
    private IDeliveryGrowthV2Store Backend() => atomicFactory(RecordPath) ?? throw new InvalidOperationException("Atomic factory returned null.");
    private Record ReadRecord(IDeliveryGrowthV2Store backend, out string raw)
    {
        raw = backend.Read();
        if (raw == null) throw new IOException("Existing profile selection record is missing; explicit recovery required.");
        Record record;
        try { record = JsonUtility.FromJson<Record>(raw); }
        catch (Exception error) { throw new IOException("Unreadable profile selection record.", error); }
        if (record == null || record.format != 1 || record.profileId != profile ||
            !Guid.TryParseExact(record.selectionId, "D", out var id) || id == Guid.Empty || !Enum.IsDefined(typeof(DeliveryGrowthWriterVersion), record.writer) ||
            record.payload == null || !record.initialized && record.payload != "")
            throw new IOException("Unknown, foreign or corrupt profile selection.");
        if (record.initialized) ValidatePayload(record.payload, record.writer);
        return record;
    }
    private void ValidatePayload(string payload, DeliveryGrowthWriterVersion writer)
    {
        if (string.IsNullOrWhiteSpace(payload)) throw new ArgumentException("Cannot initialize/write an empty profile payload.");
        Header header;
        try { header = JsonUtility.FromJson<Header>(payload); }
        catch (Exception error) { throw new ArgumentException("Unreadable profile payload header.", error); }
        if (header == null || header.profileId != profile || header.schemaVersion != (int)writer)
            throw new ArgumentException("Payload profile/schema does not match the selected writer.");
    }
    private static DeliveryGrowthWriterSelection Selection(Record record)
        => new() { profileId = record.profileId, selectionId = record.selectionId, writer = record.writer };
    private void Match(Record record, DeliveryGrowthWriterSelection selection)
    {
        if (selection == null || selection.profileId != profile || selection.selectionId != record.selectionId || selection.writer != record.writer)
            throw new InvalidOperationException("Profile is owned by another immutable writer/selection.");
    }

    public DeliveryGrowthWriterSelection SelectNew(Guid selectionId, DeliveryGrowthWriterVersion writer)
    {
        Writer(writer);
        if (selectionId == Guid.Empty) throw new ArgumentException("New profile selection needs a stable operation ID.");
        // Retained gate files also quarantine lost/unfinished profile creation. They are never
        // deleted as stale locks: OS locking, not file existence, provides mutual exclusion.
        using var gate = Gate(true, out bool freshMarker);
        var requested = new DeliveryGrowthWriterSelection { profileId = profile, selectionId = selectionId.ToString("D"), writer = writer };
        if (Directory.Exists(directory))
        {
            var existing = ReadRecord(Backend(), out _); Match(existing, requested); return Selection(existing);
        }
        if (!freshMarker || File.Exists(directory)) throw new IOException("Profile creation is missing/incomplete; refusing arbitrary reinitialization.");
        Directory.CreateDirectory(directory);
        var backend = Backend();
        if (backend.Read() != null) throw new IOException("New profile already has data.");
        var record = new Record { format = 1, profileId = profile, selectionId = requested.selectionId, writer = writer };
        string next = JsonUtility.ToJson(record);
        backend.CompareExchange(null, next);
        if (backend.Read() != next) throw new IOException("Profile selection outcome unconfirmed; query the SAME selection ID.");
        return requested;
    }

    public DeliveryGrowthWriterSelection OpenExisting(DeliveryGrowthWriterVersion expectedWriter)
    {
        Writer(expectedWriter);
        using var gate = Gate(false);
        var record = ReadRecord(Backend(), out _);
        if (record.writer != expectedWriter) throw new InvalidOperationException("Requested writer is not selected for this profile.");
        return Selection(record);
    }
    public IDeliveryGrowthV2Store Open(DeliveryGrowthWriterSelection selection)
    {
        if (selection == null) throw new ArgumentNullException(nameof(selection));
        var captured = new DeliveryGrowthWriterSelection { profileId = selection.profileId, selectionId = selection.selectionId, writer = selection.writer };
        using (var gate = Gate(false)) Match(ReadRecord(Backend(), out _), captured);
        return new SelectedStore(this, captured);
    }
    private sealed class SelectedStore : IDeliveryGrowthV2Store
    {
        private readonly DeliveryGrowthV2ProfileFiles owner;
        private readonly DeliveryGrowthWriterSelection selection;
        public SelectedStore(DeliveryGrowthV2ProfileFiles owner, DeliveryGrowthWriterSelection selection) { this.owner = owner; this.selection = selection; }
        public string Read()
        {
            using var gate = owner.Gate(false);
            var record = owner.ReadRecord(owner.Backend(), out _); owner.Match(record, selection);
            return record.initialized ? record.payload : null;
        }
        public void CompareExchange(string expected, string replacement)
        {
            owner.ValidatePayload(replacement, selection.writer);
            using var gate = owner.Gate(false);
            var backend = owner.Backend(); var record = owner.ReadRecord(backend, out string raw); owner.Match(record, selection);
            string current = record.initialized ? record.payload : null;
            if (!string.Equals(current, expected, StringComparison.Ordinal)) throw new IOException("Profile payload changed; reload the same operation.");
            record.initialized = true; record.payload = replacement;
            string next = JsonUtility.ToJson(record);
            backend.CompareExchange(raw, next);
            if (backend.Read() != next) throw new IOException("Profile payload commit unconfirmed; query the same receipt.");
        }
    }
}
