using System;
using System.IO;
using UnityEngine;

// No product catalog, profile, v1 writer or UI is loaded by these tests.
public static class DeliveryGrowthLedgerV2Verify
{
    private static string fixture;
    private static int checks;
    private const string Profile = "08100000-1111-2222-3333-444444444444";
    private const string Other = "08100000-1111-2222-3333-555555555555";
    private sealed class Memory : IDeliveryGrowthV2Store
    {
        public string Raw;
        public int Writes;
        public bool Before, After, Readback;
        public Action Interleave;
        private bool readbackPending;
        public string Read()
        {
            if (readbackPending) { readbackPending = false; throw new IOException("Test readback outcome unknown"); }
            return Raw;
        }
        public void CompareExchange(string expected, string replacement)
        {
            var action = Interleave; Interleave = null; action?.Invoke();
            if (Before) { Before = false; throw new IOException("Test before commit"); }
            if (Raw != expected) throw new IOException("Test stale CAS");
            Raw = replacement; Writes++;
            if (After) { After = false; throw new IOException("Test response after commit"); }
            if (Readback) { Readback = false; readbackPending = true; }
        }
    }
    private static DeliveryGrowthV2Catalog Catalog() => JsonUtility.FromJson<DeliveryGrowthV2Catalog>(fixture);
    private static DeliveryGrowthLedgerV2 Ledger(Memory store, DeliveryGrowthV2Catalog catalog = null, string profile = Profile)
        => new(store, catalog ?? Catalog(), profile);
    private static void Check(bool condition, string description)
    {
        if (!condition) throw new InvalidOperationException("CODE081 FAILED: " + description);
        checks++;
    }
    private static void Reject(Action action, string description)
    {
        bool rejected = false;
        try { action(); }
        catch (ArgumentException) { rejected = true; }
        catch (InvalidOperationException) { rejected = true; }
        catch (IOException) { rejected = true; }
        catch (OverflowException) { rejected = true; }
        Check(rejected, description);
    }
    private static DeliveryGrowthV2Token Begin(DeliveryGrowthLedgerV2 ledger, string contract = "TEST_B", int version = 1, int tier = 1)
        => ledger.BeginRun(Guid.NewGuid(), contract, version, tier);
    private static DeliveryGrowthV2Receipt Complete(DeliveryGrowthLedgerV2 ledger, string contract = "TEST_B", int version = 1, int tier = 1)
    {
        var token = Begin(ledger, contract, version, tier); ledger.MarkEligible(token); return ledger.Complete(token);
    }
    private static DeliveryGrowthV2Receipt Maintain(DeliveryGrowthLedgerV2 ledger, string instance, Guid? request = null,
        string recipe = "TEST_MAINT", int level = 0)
        => ledger.ApplyRecipe(request ?? Guid.NewGuid(), instance, recipe, 1, level, ledger.Snapshot.revision, ledger.RecipeHash(recipe, 1));

    public static string RunAll(string testCatalogJson)
    {
        fixture = testCatalogJson; checks = 0; Catalog().Validate();
        BasicsAndFixedTier(); AtomicMaterialsAndRecipes(); RecoveryAndCompetition(); CorruptionAndCatalogs();
        return "CODE081 GROWTH V2 " + checks + " PASS\n" +
            "Injected TEST catalog only; fixed contracts/tiers, material vectors, slot stages, ordered replay, CAS, recovery and corruption rejection.";
    }

    private static void BasicsAndFixedTier()
    {
        var store = new Memory(); var ledger = Ledger(store);
        Check(ledger.Snapshot.schemaVersion == 2 && ledger.Snapshot.revision == 0 && ledger.Balance("TEST_PART") == 0 && store.Raw == null, "read-only new profile");
        Reject(() => ledger.Balance("unregistered"), "unknown material is not a zero wallet");
        Check(!ledger.CanEnter("TEST_B", 2, 2), "catalog gate starts locked");
        Reject(() => Begin(ledger, "TEST_B", 2, 2), "locked run cannot register");
        Reject(() => ledger.BeginRun(Guid.Empty, "TEST_B", 1, 1), "empty run ID");
        Reject(() => Begin(ledger, "TEST_B", 1, 2), "picker tier mismatch");
        Check(store.Writes == 0, "invalid entry no writes");
        var lower = Begin(ledger); string registered = store.Raw;
        ledger.BeginRun(Guid.Parse(lower.RunId), "TEST_B", 1, 1);
        Check(store.Raw == registered && ledger.Receipt(Guid.Parse(lower.RunId)) == null, "same run registration read-only");
        Reject(() => ledger.BeginRun(Guid.Parse(lower.RunId), "TEST_ONCE", 1, 1), "same run different contract");
        Reject(() => ledger.Complete(lower), "completion before eligibility rejected");
        Reject(() => ledger.MarkEligible(new DeliveryGrowthV2Token(Other, lower.RunId, lower.ContractHash)), "foreign token");
        var gate = Complete(ledger, "TEST_GATE");
        Check(ledger.HasCompletion("TEST_GATE_2") && ledger.CanEnter("TEST_B", 2, 2), "injected completion opens test tier2 only");
        Check(gate.equipment.Count == 0 && gate.materials.Count == 0, "unlock does not invent a payout");
        ledger.MarkEligible(lower); string eligible = store.Raw; ledger.MarkEligible(lower);
        Check(store.Raw == eligible, "eligible repeat read-only");
        var reward = ledger.Complete(lower);
        Check(reward.tier == 1 && reward.equipment[0].tier == 1 && reward.equipment[0].rarityId == "TEST_COMMON" &&
            ledger.Balance("TEST_PART") == 9 && ledger.Balance("TEST_FABRIC") == 6, "entry contract stays tier1 after tier2 entitlement");
        string paid = store.Raw; ledger.Complete(lower);
        Check(store.Raw == paid && ledger.Receipt(Guid.Parse(lower.RunId)).id == lower.RunId, "same settlement receipt no reroll/no write");
        reward.materials[0].after = 999;
        Check(ledger.Balance("TEST_PART") == 9, "returned receipt cannot mutate storage");
        var high = Complete(ledger, "TEST_B", 2, 2);
        Check(high.tier == 2 && high.equipment[0].rarityId == "TEST_RARE" && ledger.Balance("TEST_PART") == 23 && ledger.Balance("TEST_FABRIC") == 14,
            "new tier2 contract has its own exact material vector");
        var lowAgain = Complete(ledger);
        Check(lowAgain.tier == 1 && ledger.Balance("TEST_PART") == 32, "lower tier still playable after unlock");
        var reopened = Ledger(store);
        Check(reopened.Snapshot.equipment.Count == 3 && reopened.Snapshot.receipts.Count == 4, "raw snapshot reload reconstructs inventory");

        var failures = Ledger(new Memory()); var failed = Begin(failures);
        failures.EndRun(failed, DeliveryGrowthV2RunState.Failed);
        Check(failures.Balance("TEST_PART") == 0 && failures.Snapshot.equipment.Count == 0, "failed run no grants");
        Reject(() => failures.Complete(failed), "failed terminal cannot become completed");
        var abandoned = Begin(failures); failures.EndRun(abandoned, DeliveryGrowthV2RunState.Abandoned);
        Check(failures.Balance("TEST_FABRIC") == 0, "abandoned no grants");
        var waiting = Begin(failures); failures.MarkEligible(waiting);
        Reject(() => failures.EndRun(waiting, DeliveryGrowthV2RunState.Abandoned), "eligible completion cannot be bypassed");
        Reject(() => failures.EndRun(waiting, DeliveryGrowthV2RunState.Completed), "explicit completion API");
        Complete(failures, "TEST_ONCE"); var repeat = Complete(failures, "TEST_ONCE");
        Check(!repeat.rewardGranted && repeat.materials.Count == 0 && repeat.equipment.Count == 0 && failures.Balance("TEST_PART") == 2,
            "profile claim deduplicates rewards across different runs");

        var sourceCatalog = Catalog(); var frozen = Ledger(new Memory(), sourceCatalog);
        sourceCatalog.contracts[1].materials[0].amount = 1000;
        Check(Complete(frozen).materials[0].delta == 9, "catalog caller mutation cannot change captured contract");
    }

    private static void AtomicMaterialsAndRecipes()
    {
        var store = new Memory(); var ledger = Ledger(store); var reward = Complete(ledger); string item = reward.equipment[0].instanceId;
        var id = Guid.NewGuid(); long expected = ledger.Snapshot.revision; string recipeHash = ledger.RecipeHash("TEST_MAINT", 1);
        var receipt = ledger.ApplyRecipe(id, item, "TEST_MAINT", 1, 0, expected, recipeHash);
        Check(receipt.materials.Count == 2 && receipt.materials[0].before == 9 && receipt.materials[0].after == 6 &&
            receipt.materials[1].before == 6 && receipt.materials[1].after == 4, "two materials debit in one receipt");
        Check(ledger.Balance("TEST_PART") == 6 && ledger.Balance("TEST_FABRIC") == 4 && ledger.Snapshot.slots[0].level == 1, "material vector and slot stage commit together");
        Check(ledger.Snapshot.equipment[0].tier == 1 && ledger.Snapshot.equipment[0].rarityId == "TEST_COMMON", "maintenance level does not change tier/rarity");
        string raw = store.Raw;
        ledger.ApplyRecipe(id, item, "TEST_MAINT", 1, 0, expected, recipeHash);
        Check(store.Raw == raw, "same recipe receipt read before current stage check");
        Reject(() => ledger.ApplyRecipe(id, item, "TEST_MAINT", 1, 1, expected, recipeHash), "same approval cannot change stage");
        Reject(() => ledger.ApplyRecipe(id, item, "TEST_MAINT", 1, 0, expected + 1, recipeHash), "same approval cannot change revision");
        Reject(() => Maintain(ledger, item), "different request cannot consume same stage again");
        Reject(() => ledger.ApplyRecipe(Guid.NewGuid(), item, "TEST_MAINT", 1, 0, ledger.Snapshot.revision, "different"), "changed recipe approval");
        Reject(() => ledger.ApplyRecipe(Guid.Parse(reward.id), item, "TEST_MAINT", 1, 0, ledger.Snapshot.revision, recipeHash), "settlement/run ID cannot become recipe ID");
        Maintain(ledger, item, recipe: "TEST_NEXT", level: 1);
        Check(ledger.Balance("TEST_PART") == 0 && ledger.Balance("TEST_FABRIC") == 0 && ledger.Snapshot.slots[0].level == 2,
            "test-only next recipe permits exact zero balances; no product stage introduced");
        Check(ledger.Snapshot.equipment[0].tier == 1 && ledger.Snapshot.receipts[0].materials[0].after == 9, "history retains original grant after spending");
        Reject(() => ledger.BeginRun(id, "TEST_B", 1, 1), "recipe ID cannot become a run ID");

        var poorStore = new Memory(); var poor = Ledger(poorStore); var poorReward = Complete(poor, "TEST_POOR"); string before = poorStore.Raw;
        Reject(() => Maintain(poor, poorReward.equipment[0].instanceId), "insufficient second material");
        Check(poorStore.Raw == before && poor.Balance("TEST_PART") == 9 && poor.Balance("TEST_FABRIC") == 1 && poor.Snapshot.slots.Count == 0,
            "failure in second row never commits partial first-row debit");
        Reject(() => Maintain(poor, Guid.NewGuid().ToString("D")), "unowned instance");
        var tool = Complete(poor, "TEST_ONCE");
        Reject(() => Maintain(poor, tool.equipment[0].instanceId), "wrong slot/equipment for recipe");

        var overflowStore = new Memory(); var overflow = Ledger(overflowStore); Complete(overflow, "TEST_OVERFLOW");
        var next = Begin(overflow, "TEST_OVERFLOW"); overflow.MarkEligible(next); string beforeOverflow = overflowStore.Raw;
        Reject(() => overflow.Complete(next), "integer overflow must reject");
        Check(overflowStore.Raw == beforeOverflow && overflow.Balance("TEST_PART") == int.MaxValue && overflow.Receipt(Guid.Parse(next.RunId)) == null,
            "overflow no partial receipt or balance wrap");
    }

    private static void RecoveryAndCompetition()
    {
        foreach (int mode in new[] { 0, 1, 2 })
        {
            var store = new Memory(); var ledger = Ledger(store); var token = Begin(ledger); ledger.MarkEligible(token); int before = store.Writes;
            store.Before = mode == 0; store.After = mode == 1; store.Readback = mode == 2;
            Reject(() => ledger.Complete(token), "settlement injected I/O " + mode);
            var reloaded = Ledger(store); reloaded.Complete(token);
            Check(store.Writes == before + 1 && reloaded.Balance("TEST_PART") == 9 && reloaded.Balance("TEST_FABRIC") == 6 && reloaded.Snapshot.equipment.Count == 1,
                "same settlement recovery commits once " + mode);
        }
        foreach (int mode in new[] { 0, 1, 2 })
        {
            var store = new Memory(); var ledger = Ledger(store); string instance = Complete(ledger).equipment[0].instanceId;
            long expected = ledger.Snapshot.revision; int before = store.Writes; var request = Guid.NewGuid(); string hash = ledger.RecipeHash("TEST_MAINT", 1);
            store.Before = mode == 0; store.After = mode == 1; store.Readback = mode == 2;
            Reject(() => ledger.ApplyRecipe(request, instance, "TEST_MAINT", 1, 0, expected, hash), "recipe injected I/O " + mode);
            var reloaded = Ledger(store); reloaded.ApplyRecipe(request, instance, "TEST_MAINT", 1, 0, expected, hash);
            Check(store.Writes == before + 1 && reloaded.Balance("TEST_PART") == 6 && reloaded.Balance("TEST_FABRIC") == 4 && reloaded.Snapshot.slots[0].level == 1,
                "same recipe recovery commits one vector " + mode);
        }
        var claims = new Memory(); var a = Ledger(claims); var b = Ledger(claims);
        var ra = Begin(a, "TEST_ONCE"); var rb = Begin(b, "TEST_ONCE"); a.MarkEligible(ra); b.MarkEligible(rb);
        claims.Interleave = () => b.Complete(rb);
        Reject(() => a.Complete(ra), "competing different-run claim CAS");
        Check(!a.Complete(ra).rewardGranted && a.Balance("TEST_PART") == 2 && a.Balance("TEST_FABRIC") == 1 && a.Snapshot.equipment.Count == 1,
            "claim race one reward across both runs");

        var costs = new Memory(); var x = Ledger(costs); string item = Complete(x).equipment[0].instanceId; var y = Ledger(costs);
        long revision = x.Snapshot.revision; string recipeHash = x.RecipeHash("TEST_MAINT", 1); var winner = Guid.NewGuid(); var loser = Guid.NewGuid();
        costs.Interleave = () => y.ApplyRecipe(winner, item, "TEST_MAINT", 1, 0, revision, recipeHash);
        Reject(() => x.ApplyRecipe(loser, item, "TEST_MAINT", 1, 0, revision, recipeHash), "competing recipe CAS");
        Reject(() => x.ApplyRecipe(loser, item, "TEST_MAINT", 1, 0, revision, recipeHash), "stale losing approval not auto-updated");
        Check(x.Balance("TEST_PART") == 6 && x.Balance("TEST_FABRIC") == 4 && x.Receipt(loser) == null && x.Receipt(winner) != null, "concurrent vector cost once");
    }

    private static void CorruptionAndCatalogs()
    {
        var source = new Memory(); var ledger = Ledger(source); var grant = Complete(ledger); Maintain(ledger, grant.equipment[0].instanceId);
        string valid = source.Raw;
        Reject(() => Ledger(new Memory { Raw = valid }, profile: Other), "foreign profile rejected");
        Reject(() => Ledger(new Memory(), profile: "not-a-guid"), "invalid profile rejected");
        Reject(() => Ledger(new Memory { Raw = "{\"schemaVersion\":1}" }), "v1 is not auto imported");
        foreach (Action<DeliveryGrowthV2Snapshot> corrupt in new Action<DeliveryGrowthV2Snapshot>[]
        {
            s => s.schemaVersion = 99,
            s => s.catalogId = "another",
            s => s.balances[0].quantity = -1,
            s => s.balances[0].quantity++,
            s => s.balances.Add(DeliveryGrowthV2Catalog.Copy(s.balances[0])),
            s => s.balances.Add(new DeliveryGrowthV2Balance { itemId = "UNKNOWN", quantity = 0 }),
            s => s.receipts.Add(DeliveryGrowthV2Catalog.Copy(s.receipts[0])),
            s => s.receipts[0].materials.Add(DeliveryGrowthV2Catalog.Copy(s.receipts[0].materials[0])),
            s => s.receipts[1].materials[1].delta--,
            s => s.receipts[1].materials[0].after++,
            s => s.equipment[0].tier = 2,
            s => s.equipment[0].rarityId = "TEST_RARE",
            s => s.equipment.Add(DeliveryGrowthV2Catalog.Copy(s.equipment[0])),
            s => s.slots[0].level++,
            s => s.receipts[1].expectedRevision--,
            s => s.receipts[0].tier = 2,
            s => s.runs[0].contractHash = "changed",
            s => s.runs[0].receiptId = "",
            s => s.runs[0].eligibleRevision = s.runs[0].createdRevision,
            s => s.revision++
        })
        {
            var snapshot = JsonUtility.FromJson<DeliveryGrowthV2Snapshot>(valid); corrupt(snapshot);
            var broken = new Memory { Raw = JsonUtility.ToJson(snapshot) }; string before = broken.Raw;
            Reject(() => Ledger(broken), "tampered snapshot must fail explicit replay");
            Check(broken.Raw == before && broken.Writes == 0, "tampered snapshot never reset/rewritten");
        }
        foreach (Action<DeliveryGrowthV2Catalog> corrupt in new Action<DeliveryGrowthV2Catalog>[]
        {
            c => c.schemaVersion = 3,
            c => c.materialIds[1] = c.materialIds[0],
            c => c.contracts[1].materials[1].itemId = c.contracts[1].materials[0].itemId,
            c => c.recipes[0].costs[1].itemId = c.recipes[0].costs[0].itemId,
            c => c.recipes[0].costs[0].amount = -1,
            c => c.contracts[1].equipment[0].tier = 2,
            c => c.contracts[1].equipment[0].rarityId = "UNKNOWN",
            c => c.contracts[2].requiresCompletions[0] = "UNKNOWN"
        })
        {
            var broken = Catalog(); corrupt(broken); Reject(() => Ledger(new Memory(), broken), "invalid test catalog rejected");
        }
        var changedContract = Catalog(); changedContract.contracts[1].materials[0].amount++;
        Reject(() => Ledger(new Memory { Raw = valid }, changedContract), "archived contract cannot silently change");
        var changedRecipe = Catalog(); changedRecipe.recipes[0].costs[0].amount++;
        Reject(() => Ledger(new Memory { Raw = valid }, changedRecipe), "archived recipe cannot silently change");

        // Current entitlement exists, but a forged high-tier run predates that entitlement.
        var order = new Memory(); var ordered = Ledger(order); var low = Begin(ordered); Complete(ordered, "TEST_GATE");
        var forged = JsonUtility.FromJson<DeliveryGrowthV2Snapshot>(order.Raw);
        forged.runs[0].contractJson = JsonUtility.ToJson(Catalog().contracts[2]);
        forged.runs[0].contractHash = DeliveryGrowthV2Catalog.Hash(forged.runs[0].contractJson);
        Reject(() => Ledger(new Memory { Raw = JsonUtility.ToJson(forged) }), "gate must have existed at run entry, not just now");
    }

#if UNITY_EDITOR
    public static void RunBatch()
    {
        if (!Application.dataPath.Replace('\\', '/').Contains("/evidence/CODE-081/Huntbound/Assets"))
            throw new InvalidOperationException("CODE081 native verification requires its isolated evidence project.");
        string input = File.ReadAllText(Path.Combine(Application.dataPath, "TestCatalog.json"));
        string report = RunAll(input);
        string root = Directory.GetParent(Application.dataPath).Parent.FullName;
        Directory.CreateDirectory(Path.Combine(root, "unity"));
        File.WriteAllText(Path.Combine(root, "unity", "verification.txt"), report);
        Debug.Log(report);
    }
#endif
}
