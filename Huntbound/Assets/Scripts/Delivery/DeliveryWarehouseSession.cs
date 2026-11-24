using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public sealed class DeliveryWarehouseSettings
{
    public string entryLabel, title, sealerNote, patrolNote, navigation, fighting, cleared, failed, completed, supplyLabel, completeLabel, legend;
    public string doorOpen, doorLocked;
    public Color doorOpenColor, doorLockedColor;
    public string restartLabel, supplyMapSymbol, bossMapSymbol;
    public string completionReady;
    public string supplyPreviewFormat, supplySuccessFormat, supplyCurrentFormat;
    public string supplyReady, supplyTooFar, supplyFull, supplyUsed, supplyUnavailable, supplyNoRecovery;
    public float supplyRadius, mapSpacing, mapCellSize;
    public Vector2 supplyPosition;
    public DeliveryWarehouseEncounter[] encounters;
    public static DeliveryWarehouseSettings Load(DeliveryRegionDefinition region, string resource = "Delivery/WarehouseEncounters")
    {
        var asset = Resources.Load<TextAsset>(resource);
        if (asset == null) throw new ArgumentException("Missing encounter resource: " + resource);
        var settings = JsonUtility.FromJson<DeliveryWarehouseSettings>(asset.text);
        if (settings == null || settings.encounters == null || !float.IsFinite(settings.supplyRadius) || settings.supplyRadius <= 0 ||
            !float.IsFinite(settings.mapSpacing) || settings.mapSpacing <= 0 || !float.IsFinite(settings.mapCellSize) || settings.mapCellSize <= 0 ||
            string.IsNullOrWhiteSpace(settings.entryLabel) || string.IsNullOrWhiteSpace(settings.sealerNote) ||
            string.IsNullOrWhiteSpace(settings.patrolNote) || string.IsNullOrWhiteSpace(settings.doorOpen) || string.IsNullOrWhiteSpace(settings.doorLocked) ||
            !ValidDoorColor(settings.doorOpenColor) || !ValidDoorColor(settings.doorLockedColor) || settings.doorOpenColor == settings.doorLockedColor)
            throw new ArgumentException("Invalid WarehouseEncounters settings.");
        foreach (string text in new[] { settings.supplyPreviewFormat, settings.supplySuccessFormat, settings.supplyCurrentFormat,
            settings.supplyReady, settings.supplyTooFar, settings.supplyFull, settings.supplyUsed, settings.supplyUnavailable, settings.supplyNoRecovery })
            if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Missing WarehouseEncounters supply presentation setting.");
        try
        {
            string.Format(settings.supplyPreviewFormat, 0, 0, 0, 0, 0, 0m);
            string.Format(settings.supplySuccessFormat, 0, 0, 0, 0);
            string.Format(settings.supplyCurrentFormat, 0, 0);
        }
        catch (FormatException error) { throw new ArgumentException("Invalid WarehouseEncounters supply text format.", error); }
        if (region.IsLinear && string.IsNullOrWhiteSpace(settings.completionReady)) throw new ArgumentException("Missing main-route completion guidance.");
        var ids = new HashSet<string>();
        foreach (var encounter in settings.encounters)
        {
            if (encounter == null || string.IsNullOrWhiteSpace(encounter.id) || !ids.Add(encounter.id) || encounter.spawns == null ||
                encounter.delays?.Length != encounter.spawns.Length || encounter.actors?.Length != encounter.spawns.Length) throw new ArgumentException("Invalid warehouse encounter.");
            for (int i = 0; i < encounter.spawns.Length; i++)
                if (!float.IsFinite(encounter.spawns[i].x) || !float.IsFinite(encounter.spawns[i].y) ||
                    Math.Abs(encounter.spawns[i].x) >= region.arena.x || Math.Abs(encounter.spawns[i].y) >= region.arena.y ||
                    !float.IsFinite(encounter.delays[i]) || encounter.delays[i] <= 0)
                    throw new ArgumentException("Invalid warehouse spawn or initial delay.");
            foreach (string actor in encounter.actors)
                if (actor != "patrol" && actor != "sealer" && actor != "supervisor") throw new ArgumentException("Unknown warehouse actor role.");
        }
        foreach (var room in region.rooms)
            if (room.HasEncounter && Array.Find(settings.encounters, value => value.id == room.encounterId)?.spawns.Length != room.enemyCount)
                throw new ArgumentException($"Missing warehouse encounter: {room.encounterId}");
        return settings;
    }
    private static bool ValidDoorColor(Color color) =>
        float.IsFinite(color.r) && color.r >= 0 && color.r <= 1 && float.IsFinite(color.g) && color.g >= 0 && color.g <= 1 &&
        float.IsFinite(color.b) && color.b >= 0 && color.b <= 1 && float.IsFinite(color.a) && color.a > 0 && color.a <= 1;
}

[Serializable]
public sealed class DeliveryWarehouseEncounter
{
    public string id;
    public Vector2[] spawns;
    public float[] delays;
    public string[] actors;
}

public sealed class DeliveryWarehouseSession
{
    public DeliveryRegionDefinition Definition { get; }
    public DeliveryWarehouseSettings Settings { get; }
    public DeliverySupervisorConfig Supervisor { get; }
    public DeliverySealerConfig Sealer { get; }
    public DeliveryRegionRun Region { get; }
    public DeliveryRegionBattle Adapter { get; }
    public DeliveryRun Run { get; private set; }
    public DeliveryEntryRoute EntryRoute { get; }
    public string ModeId => EntryRoute.id;
    public DeliveryProgressEntryKind EntryKind { get; }
    public DeliveryBadgeLoadout BadgeLoadout { get; }
    public DeliveryProgressBinding ProgressBinding { get; private set; }
    public DeliveryProgressReceipt ProgressReceipt => ProgressBinding?.Receipt;
    public DeliveryCentralSession Central { get; }
    public bool ProgressBlocked => Central != null ? Central.Blocked :
        ProgressBinding != null && (ProgressBinding.Blocked || ProgressBinding.Receipt != null);
    private readonly DeliveryConfig template;
    public DeliverySupplyReceipt? LastSupplyResult { get; private set; }

    public DeliverySupplyPreview SupplyPreview
    {
        get
        {
            var preview = Region.PreviewSupply(Region.CurrentToken);
            return preview.State == DeliverySupplyState.Ready && !NearSupply ? preview.WithState(DeliverySupplyState.TooFar) : preview;
        }
    }

    public string Guidance
    {
        get
        {
            if (Region.Status == DeliveryRegionStatus.Failed) return Settings.failed;
            if (Region.Status == DeliveryRegionStatus.Completed) return Settings.completed;
            var room = Definition.Room(Region.CurrentRoomId);
            if (room.kind == "boss") return Supervisor.note;
            if (!Region.EncounterActive) return Region.RoomState(room.id).Cleared ? Settings.cleared : Settings.navigation;
            bool sealerActive = Run.Enemies.Exists(enemy => enemy.Health > 0 && enemy.Profile?.id == Sealer.profile.id);
            if (!sealerActive)
                sealerActive = Run.Projectiles.Exists(shot => shot.Active && Array.Exists(Sealer.attacks, attack => attack.id == shot.Attack.Definition.id));
            return sealerActive ? Settings.sealerNote : Settings.patrolNote;
        }
    }

    public DeliveryWarehouseSession(DeliveryConfig config, DeliveryEntryRoute route = null,
        DeliveryProgressIntegration progress = null, DeliveryProgressEntryKind kind = DeliveryProgressEntryKind.Verification,
        DeliveryCentralSession central = null)
    {
        EntryRoute = JsonUtility.FromJson<DeliveryEntryRoute>(JsonUtility.ToJson(route ?? DeliveryEntryDefinition.Load().DefaultRoute));
        EntryRoute.Validate();
        Definition = DeliveryRegionDefinition.Load(EntryRoute.regionResource);
        if (Definition.IsLinear && EntryRoute.showMinimap) throw new ArgumentException("Linear main route cannot display the grid minimap.");
        if (central != null)
        {
            if (kind != DeliveryProgressEntryKind.Product || progress != null)
                throw new ArgumentException("Central Product expeditions require only their separate confirmed ledger.");
            central.ValidateRoute(EntryRoute, Definition);
            if (central.Blocked) throw new InvalidOperationException("Central registration must be confirmed before battle starts.");
        }
        Central = central;
        Settings = DeliveryWarehouseSettings.Load(Definition, EntryRoute.settingsResource);
        Sealer = DeliverySealerConfig.Load();
        template = Sealer.RegisterInto(config);
        template.arena = Definition.arena;
        template.resendHpBonus = 0;
        BadgeLoadout = new DeliveryBadgeLoadout("", 0, 0, 0);
        if (kind == DeliveryProgressEntryKind.Product && Central == null)
        {
            if (progress == null) throw new ArgumentException("Product badge effects require a confirmed progress profile.");
            BadgeLoadout = DeliveryBadgeEffects.Load().Resolve(progress.Progress.Snapshot);
            template.health = checked(template.health + BadgeLoadout.MaxHealthBonus);
            template.resendHpBonus = BadgeLoadout.ResendHpBonus;
        }
        Region = new DeliveryRegionRun(Definition, template.health);
        Supervisor = DeliverySupervisorConfig.Load();
        Adapter = new DeliveryRegionBattle(Definition, Region, template, Supervisor);
        EntryKind = kind;
        if (progress != null)
        {
            progress.ValidateRoute(EntryRoute, Definition);
            ProgressBinding = new DeliveryProgressBinding(progress, Region.RunId, ModeId, kind);
        }
        Navigate(Region.ArrivalPosition, Region.ArrivalFacing);
    }

    private void Navigate(Vector2 position, Vector2 facing)
    {
        var config = DeliveryConfig.Parse(JsonUtility.ToJson(template));
        config.playerSpawn = position; config.initialForward = facing;
        Run = new DeliveryRun(config, true);
        if (!Run.TryRestoreEntry(Region.Health, Region.StoredAttack)) throw new InvalidOperationException("Cannot restore warehouse navigation.");
    }
    public void Flush(DeliveryRegionToken token, IReadOnlyList<DeliveryInput> inputs, Vector2 movement, bool held)
    {
        if (ProgressBlocked) return;
        if (token.RunId != Region.RunId || token.EntryId != Region.CurrentToken.EntryId || token.RoomId != Region.CurrentRoomId) return;
        if (Region.EncounterActive)
        {
            Run.SetMovement(movement);
            Adapter.TryCommandBatch(token, inputs);
            if (!held) Run.ReleaseSpecial();
            Adapter.TryTick(token, 0, movement);
            AdoptFinished();
        }
    }
    public void Step(double delta, Vector2 movement)
    {
        if (ProgressBlocked) return;
        if (Region.Status != DeliveryRegionStatus.Exploring) return;
        if (Region.EncounterActive) { Adapter.TryTick(Region.CurrentToken, delta, movement); AdoptFinished(); }
        else
        {
            Run.Tick(delta, movement);
            Region.ReleaseDoorLatch(Region.CurrentToken, Run.PlayerPosition);
            foreach (var door in Definition.doors)
            {
                if (door.Other(Region.CurrentRoomId) == null || !Definition.AtDoor(Run.PlayerPosition, door.Side(Region.CurrentRoomId))) continue;
                if (!Region.TryBeginDoor(Region.CurrentToken, door.id, Run.PlayerPosition, Guid.NewGuid(), out var entry)) continue;
                Adapter.TrySuspendForDoor(entry);
                if (!Region.TryCommitDoor(entry)) throw new InvalidOperationException("Warehouse door commit failed.");
                LastSupplyResult = null;
                if (entry.RequiresEncounter)
                {
                    var encounter = Array.Find(Settings.encounters, value => value.id == entry.EncounterId);
                    if (!Adapter.TryStartEncounter(entry, encounter.spawns)) throw new InvalidOperationException("Warehouse encounter start failed.");
                    Run = Adapter.Battle;
                    for (int i = 0; i < Run.Enemies.Count; i++)
                    {
                        if (encounter.actors[i] == "sealer") Run.ConfigureEnemy(Run.Enemies[i], Sealer.profile);
                        Run.Enemies[i].NextEvent = encounter.delays[i];
                    }
                }
                else Navigate(entry.Position, entry.Facing);
                break;
            }
        }
    }
    private void AdoptFinished()
    {
        if (Central != null)
        {
            if (Region.Status == DeliveryRegionStatus.Failed)
                Central.Binding.Settle(DeliveryProgressRunState.Failed);
            if (Region.CompletionEligible && !Central.Binding.EligibilityRequested)
                Central.ReportEligibility(Region);
        }
        if (Region.Status == DeliveryRegionStatus.Failed && ProgressBinding != null)
            ProgressBinding.Settle(DeliveryProgressRunState.Failed);
        if (Region.CompletionEligible && ProgressBinding != null && !ProgressBinding.EligibilityRequested)
            ProgressBinding.ReportEligibility();
        if (!Region.EncounterActive && Region.Status == DeliveryRegionStatus.Exploring && !Run.NavigationOnly && Run.State == DeliveryState.Won)
            Navigate(Run.PlayerPosition, Run.Forward);
    }
    public bool NearSupply => Definition.Room(Region.CurrentRoomId).kind == "supply" &&
        Vector2.Distance(Run.PlayerPosition, Settings.supplyPosition) <= Settings.supplyRadius;
    public bool UseSupply()
    {
        if (ProgressBlocked) return false;
        if (SupplyPreview.State != DeliverySupplyState.Ready) return false;
        int before = Region.Health;
        if (!Region.TryUseSupply(Region.CurrentToken, Guid.NewGuid(), out int healed)) return false;
        LastSupplyResult = new DeliverySupplyReceipt(before, Region.Health, Region.MaxHealth, healed);
        Navigate(Run.PlayerPosition, Run.Forward);
        return true;
    }
    public bool Complete()
    {
        if (!Region.CompletionEligible || Region.Status != DeliveryRegionStatus.Exploring) return false;
        if (Central != null && !Central.Complete(Region)) return false;
        if (ProgressBinding != null && !ProgressBinding.ReportEligibility()) return false;
        if (ProgressBinding != null && !ProgressBinding.Settle(DeliveryProgressRunState.Completed)) return false;
        if (!Region.TryCompleteRegion(Region.CurrentToken)) return false;
        Navigate(Run.PlayerPosition, Run.Forward);
        return true;
    }
    private bool PersistEnd()
    {
        if (Central != null) return Central.PersistEnd(Region);
        if (ProgressBinding == null || ProgressBinding.Receipt != null) return true;
        return ProgressBinding.Pending.HasValue ? ProgressBinding.Retry() :
            ProgressBinding.Settle(Region.Status == DeliveryRegionStatus.Failed ? DeliveryProgressRunState.Failed : DeliveryProgressRunState.Abandoned);
    }
    public bool RetryProgress()
    {
        if (Central != null)
        {
            if (!Central.RetryProgress()) return false;
            if (Central.Binding.Receipt?.outcome == DeliveryProgressRunState.Completed && Region.Status == DeliveryRegionStatus.Exploring)
            {
                if (!Region.TryCompleteRegion(Region.CurrentToken)) throw new InvalidOperationException("Saved central completion no longer matches the current region.");
                Navigate(Run.PlayerPosition, Run.Forward);
            }
            return true;
        }
        if (ProgressBinding == null || !ProgressBinding.Retry()) return false;
        if (ProgressReceipt?.outcome == DeliveryProgressRunState.Completed && Region.Status == DeliveryRegionStatus.Exploring)
        {
            if (!Region.TryCompleteRegion(Region.CurrentToken)) throw new InvalidOperationException("Saved completion no longer matches the current region.");
            Navigate(Run.PlayerPosition, Run.Forward);
        }
        return true;
    }
    public void Restart()
    {
        // Central re-entry is a new title-approved registration, never a new ID hidden in this session.
        if (Central != null) return;
        if (!PersistEnd()) return;
        LastSupplyResult = null; Adapter.RestartNewRun();
        if (ProgressBinding != null)
            ProgressBinding = new DeliveryProgressBinding(ProgressBinding.Integration, Region.RunId, ModeId, EntryKind);
        Navigate(Region.ArrivalPosition, Region.ArrivalFacing);
    }
    public bool Close()
    {
        if (!PersistEnd()) return false;
        LastSupplyResult = null; Adapter.Close(); Run.Close(); return true;
    }
}

[Serializable]
public sealed class DeliveryEntryRoute
{
    public string id, buttonName, label, regionResource, settingsResource;
    public bool showMinimap;
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(buttonName) || buttonName == "titleStart" ||
            string.IsNullOrWhiteSpace(label) || string.IsNullOrWhiteSpace(regionResource) || string.IsNullOrWhiteSpace(settingsResource))
            throw new ArgumentException("Invalid Delivery/DeliveryEntry route.");
    }
}

[Serializable]
public sealed class DeliveryEntryDefinition
{
    public string defaultRegionId, entryNote, profileId;
    public DeliveryProgressPresentation progressUi;
    public DeliveryEntryRoute[] entries;
    public DeliveryEntryRoute DefaultRoute => Find(defaultRegionId);
    public DeliveryEntryRoute Find(string id) => Array.Find(entries, entry => entry.id == id) ?? throw new ArgumentException("Unknown delivery entry: " + id);
    public static DeliveryEntryDefinition Load()
    {
        var asset = Resources.Load<TextAsset>("Delivery/DeliveryEntry");
        if (asset == null) throw new ArgumentException("Missing Delivery/DeliveryEntry.");
        var definition = JsonUtility.FromJson<DeliveryEntryDefinition>(asset.text);
        if (definition?.entries == null || definition.entries.Length == 0) throw new ArgumentException("Missing delivery entry routes.");
        var ids = new HashSet<string>(); var buttons = new HashSet<string>(); var maps = new HashSet<string>();
        foreach (var route in definition.entries)
        {
            if (route == null) throw new ArgumentException("Null delivery entry route.");
            route.Validate();
            if (!ids.Add(route.id) || !buttons.Add(route.buttonName) || !maps.Add(route.regionResource)) throw new ArgumentException("Duplicate delivery entry identity, button or map.");
        }
        _ = definition.DefaultRoute;
        return definition;
    }
}

public readonly struct DeliverySupplyReceipt
{
    public readonly int Before, After, MaxHealth, Healed;
    internal DeliverySupplyReceipt(int before, int after, int maxHealth, int healed)
    { Before = before; After = after; MaxHealth = maxHealth; Healed = healed; }
}
