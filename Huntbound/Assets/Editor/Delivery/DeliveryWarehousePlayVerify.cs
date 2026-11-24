using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

[InitializeOnLoad]
public static class DeliveryWarehousePlayVerify
{
    private const string Key = "CODE030.WarehousePlay";
    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    private static DeliveryView view;
    private static UIDocument owner;
    private static VisualElement root;
    private static RenderTexture target;
    private static int frame, count;
    private static long sequence;
    private static string evidence;
    private static Guid previousRun;
    private static DeliveryRegionToken lowerToken;

    static DeliveryWarehousePlayVerify()
    {
        if (SessionState.GetBool(Key, false)) EditorApplication.update += Sample;
    }

    public static void Run()
    {
        DeliveryPlayTestProfile.Prepare(Key);
        EditorSceneManager.OpenScene("Assets/Scenes/Hunt.unity");
        SessionState.SetBool(Key, true);
        EditorApplication.EnterPlaymode();
    }

    private static void Sample()
    {
        if (!EditorApplication.isPlaying) return;
        try
        {
            switch (++frame)
            {
                case 20:
                    Time.timeScale = 0;
                    evidence = Environment.GetEnvironmentVariable("DELIVERY_PLAY_EVIDENCE") ?? throw new InvalidOperationException("Set DELIVERY_PLAY_EVIDENCE explicitly.");
                    string taskRoot = Directory.GetParent(Application.dataPath).Parent.FullName.Replace('\\', '/').TrimEnd('/') + "/";
                    Check((Path.GetFullPath(evidence).Replace('\\', '/').TrimEnd('/') + "/").StartsWith(taskRoot, StringComparison.OrdinalIgnoreCase),
                        "warehouse evidence is explicitly isolated under the current verification task.");
                    Directory.CreateDirectory(evidence);
                    owner = UnityEngine.Object.FindAnyObjectByType<HuntView>().GetComponent<UIDocument>();
                    Check(owner.rootVisualElement.Q<Button>("warehouseStart") != null,
                        "Lem title exposes the warehouse verification expedition.");
                    Click(owner.rootVisualElement.Q<Button>("warehouseStart"));
                    Bind();
                    break;
                case 35:
                    Check(view.Warehouse.Region.CurrentRoomId == "WH_ENTRY" && view.Run.Enemies.Count == 0 &&
                        view.Run.State == DeliveryState.Battle, "safe entry uses navigation without a phantom encounter or room victory.");
                    CheckMap(false);
                    Capture("warehouse-entry-16x9");
                    WalkDoor("WH_D01"); WalkDoor("WH_D06");
                    lowerToken = view.Warehouse.Region.CurrentToken;
                    Check(view.Warehouse.Region.EncounterActive && view.Run.Enemies.Count == 2 &&
                        !view.Warehouse.Region.IsDoorOpen("WH_D06"), "actual lower encounter spawns two enemies and locks its exit.");
                    Fight();
                    break;
                case 45:
                    Capture("lower-clear");
                    int health = view.Warehouse.Region.Health;
                    long carry = view.Warehouse.Region.StoredAttack?.SourceInstanceId ?? 0;
                    WalkDoor("WH_D06"); WalkDoor("WH_D06");
                    Check(!view.Warehouse.Region.EncounterActive && view.Run.Enemies.Count == 0 &&
                        view.Warehouse.Region.RoomState("WH_LOWER").EncounterStarts == 1 &&
                        view.Warehouse.Region.Health == health && (view.Warehouse.Region.StoredAttack?.SourceInstanceId ?? 0) == carry,
                        "walking fork-lower round trip preserves HP and unused carry without enemy respawn.");
                    WalkDoor("WH_D07"); Fight(); WalkDoor("WH_D08");
                    CheckMap(false);
                    break;
                case 55:
                    Capture("south-inspection-boss-hidden");
                    Fight(); CheckMap(true);
                    break;
                case 65:
                    Capture("south-inspection-cleared");
                    previousRun = view.Warehouse.Region.RunId;
                    Click(root.Q<Button>("deliveryRestart"));
                    CheckFreshRun();
                    Resize(1600, 720);
                    break;
                case 75:
                    CheckMap(false); Capture("warehouse-new-run-20x9");
                    WalkDoor("WH_D01"); WalkDoor("WH_D02");
                    WaitForRealDamage(false); Fight();
                    WalkDoor("WH_D03"); Fight(); WalkDoor("WH_D04");
                    VerifySupply();
                    break;
                case 85:
                    CheckMapGeometry();
                    Capture("supply-used-20x9");
                    WalkDoor("WH_D04"); WalkDoor("WH_D05"); CheckMap(false);
                    break;
                case 95:
                    Capture("north-inspection-boss-hidden");
                    Fight(); CheckMap(true); WalkDoor("WH_D09");
                    Check(view.Warehouse.Region.CurrentRoomId == "WH_BOSS" && view.Warehouse.Region.EncounterActive &&
                        !view.Warehouse.Region.CompletionEligible && !view.Warehouse.Region.IsDoorOpen("WH_D09"),
                        "inspection clear opens the final temporary encounter without completing the expedition on arrival.");
                    break;
                case 105:
                    Capture("temporary-final-encounter");
                    Fight();
                    Check(view.Warehouse.Region.CompletionEligible && root.Q<Button>("warehouseComplete").enabledInHierarchy,
                        "clearing the temporary final encounter exposes the separate expedition completion action.");
                    Click(root.Q<Button>("warehouseComplete"));
                    Check(view.Warehouse.Region.Status == DeliveryRegionStatus.Completed && !view.Warehouse.Complete(),
                        "visible completion action finishes the verification expedition only once without rewards.");
                    break;
                case 115:
                    Capture("warehouse-completed");
                    previousRun = view.Warehouse.Region.RunId;
                    Click(root.Q<Button>("deliveryRestart")); CheckFreshRun();
                    WalkDoor("WH_D01"); WalkDoor("WH_D06");
                    WaitForRealDamage(true);
                    Check(!view.Warehouse.Region.CompletionEligible && view.Warehouse.Region.StoredAttack == null,
                        "failed encounter does not grant completion and clears its carry.");
                    break;
                case 125:
                    Capture("warehouse-failed");
                    previousRun = view.Warehouse.Region.RunId;
                    Click(root.Q<Button>("deliveryRestart")); CheckFreshRun(); CheckMap(false);
                    break;
                case 135:
                    Capture("failed-run-restarted-at-entry");
                    Click(root.Q<Button>("deliveryExit"));
                    break;
                case 145:
                    Check(owner.rootVisualElement.Q<Button>("warehouseStart") != null &&
                        owner.rootVisualElement.Q<Button>("titleStart") != null &&
                        UnityEngine.Object.FindAnyObjectByType<DeliveryView>() == null,
                        "warehouse exit returns to the Lem title with both current entry buttons.");
                    Debug.Log($"DELIVERY WAREHOUSE PLAY {count} PASS");
                    Finish(0);
                    break;
            }
        }
        catch (Exception error) { Debug.LogException(error); Finish(1); }
    }

    private static void Bind()
    {
        view = UnityEngine.Object.FindAnyObjectByType<DeliveryView>();
        Check(view != null && view.Warehouse != null, "title warehouse callback opens the actual warehouse session.");
        view.enabled = false;
        root = view.GetComponent<UIDocument>().rootVisualElement;
        target = new RenderTexture(1280, 720, 24); target.Create();
        owner.panelSettings.targetTexture = target; view.ViewCamera.targetTexture = target;
        view.Render();
    }

    private static void Step(double delta, Vector2 direction)
    {
        view.Warehouse.Step(delta, direction);
        view.Render();
    }

    private static void Resize(int width, int height)
    {
        target.Release(); UnityEngine.Object.Destroy(target);
        target = new RenderTexture(width, height, 24); target.Create();
        owner.panelSettings.targetTexture = target; view.ViewCamera.targetTexture = target;
        view.Render();
    }

    private static void CheckFreshRun()
    {
        var region = view.Warehouse.Region;
        Check(region.RunId != previousRun && region.CurrentRoomId == "WH_ENTRY" && region.Health == region.MaxHealth &&
            region.StoredAttack == null && !region.EncounterActive && !region.RoomState("WH_LOWER").Visited &&
            !region.RoomState("WH_INSPECT").Cleared && !region.RoomState("WH_SUPPLY").SupplyUsed,
            "restart callback starts a new expedition at entry with full HP, empty carry and reset rooms/supply.");
        view.Warehouse.Flush(lowerToken, new[] { new DeliveryInput(DeliveryAction.Attack, ++sequence, 0, Vector2.right) }, Vector2.right, false);
        Check(view.Run.Step == 0 && region.Health == region.MaxHealth && region.CurrentRoomId == "WH_ENTRY",
            "previous expedition token cannot inject an attack into fresh navigation.");
    }

    private static void CheckMap(bool bossVisible)
    {
        var region = view.Warehouse.Region;
        var minimap = root.Q("warehouseMinimap");
        Check(minimap != null && minimap.pickingMode == PickingMode.Ignore && minimap.userData is DeliveryRegionMapSnapshot,
            "warehouse minimap uses the actual region snapshot and ignores pointer picking.");
        var snapshot = (DeliveryRegionMapSnapshot)minimap.userData;
        int current = 0;
        foreach (var room in snapshot.Rooms)
        {
            var cell = minimap.Q("mapRoom-" + room.Id);
            Check(cell != null && cell.pickingMode == PickingMode.Ignore &&
                cell.ClassListContains("warehouse-current") == room.Current &&
                cell.ClassListContains("warehouse-visited") == room.Visited &&
                cell.ClassListContains("warehouse-cleared") == room.Cleared,
                "map cell matches current, visited and cleared state: " + room.Id);
            if (room.Current) current++;
        }
        foreach (var door in snapshot.Doors)
        {
            var line = minimap.Q("mapDoor-" + door.Id);
            Check(line is { pickingMode: PickingMode.Ignore } && line.ClassListContains("warehouse-locked") == !door.Open &&
                line.userData is DeliveryRegionMapDoor actual && actual.Id == door.Id && actual.Open == door.Open,
                "map passage matches actual door openness and ignores pointer picking: " + door.Id);
        }
        Check(current == 1 && snapshot.Rooms.Count == region.MapSnapshot().Rooms.Count &&
            (minimap.Q("mapRoom-WH_BOSS") != null) == bossVisible && (minimap.Q("mapDoor-WH_D09") != null) == bossVisible &&
            minimap.Q("mapDoor-WH_FORK-WH_INSPECT") == null,
            "map has one current room and gates the boss cell and passage together.");
        Rect panel = root.panel.visualTree.worldBound;
        Check(minimap.worldBound.width > 0 && minimap.worldBound.height > 0 &&
            panel.Contains(minimap.worldBound.min) && panel.Contains(minimap.worldBound.max),
            "warehouse minimap stays visible inside the current mobile aspect ratio.");
    }

    private static void CheckMapGeometry()
    {
        var map = root.Q("warehouseMinimap");
        var legend = map.Q(className: "warehouse-map-legend");
        var snapshot = (DeliveryRegionMapSnapshot)map.userData;
        foreach (var room in snapshot.Rooms)
        {
            var cell = map.Q("mapRoom-" + room.Id);
            Check(cell.worldBound.width > 0 && map.worldBound.Contains(cell.worldBound.min) &&
                map.worldBound.Contains(cell.worldBound.max) && !legend.worldBound.Overlaps(cell.worldBound),
                "settled map cell remains inside the panel without overlapping its legend: " + room.Id);
        }
        Check(!map.worldBound.Overlaps(root.Q<Button>("deliverySpecial").worldBound),
            "minimap keeps a visible gap above the mobile action buttons.");
    }

    private static void VerifySupply()
    {
        var session = view.Warehouse;
        Check(!session.NearSupply && !session.UseSupply() && !session.Region.RoomState("WH_SUPPLY").SupplyUsed,
            "entering supply from its door does not consume healing at a distance.");
        WalkTo(session.Settings.supplyPosition); view.Render();
        int before = session.Region.Health;
        Check(session.NearSupply && before < session.Region.MaxHealth && root.Q<Button>("warehouseSupply").enabledInHierarchy,
            "walking to the actual supply point enables its explicit interaction.");
        Click(root.Q<Button>("warehouseSupply"));
        int expected = Math.Min(session.Region.MaxHealth, before + (int)Math.Floor(session.Region.MaxHealth * (double)session.Definition.supplyFraction + .000001));
        Check(session.Region.Health == expected && session.Run.Health == expected && session.Region.RoomState("WH_SUPPLY").SupplyUsed,
            "supply button heals the stated fraction once and updates the active navigation HP.");
        Check(!session.UseSupply() && session.Region.Health == expected && !root.Q<Button>("warehouseSupply").enabledInHierarchy,
            "consumed supply cannot heal again and the visible button is disabled.");
    }

    private static void Input(DeliveryAction action, Vector2 direction)
    {
        var session = view.Warehouse;
        session.Flush(session.Region.CurrentToken,
            new[] { new DeliveryInput(action, ++sequence, session.Run.Time, direction) }, direction, false);
        view.Render();
    }

    private static void WalkTo(Vector2 destination)
    {
        for (int i = 0; i < 4000; i++)
        {
            Vector2 offset = destination - view.Run.PlayerPosition;
            if (offset.magnitude < .05f) return;
            Step(.01, offset.normalized);
        }
        throw new InvalidOperationException("Walking failed to reach " + destination + " from " + view.Run.PlayerPosition);
    }

    private static void WalkDoor(string id)
    {
        var session = view.Warehouse;
        string from = session.Region.CurrentRoomId;
        var door = session.Definition.Door(id);
        string destination = door.Other(from);
        Check(destination != null && session.Region.IsDoorOpen(id), "actual unlocked door is available: " + id + " from " + from);
        WalkTo(Vector2.zero);
        Vector2 targetPosition = session.Definition.DoorCenter(door.Side(from));
        for (int i = 0; i < 4000 && session.Region.CurrentRoomId == from; i++)
            Step(.01, (targetPosition - view.Run.PlayerPosition).normalized);
        Check(session.Region.CurrentRoomId == destination && session.Region.RoomState(destination).Visited &&
            Vector2.Distance(view.Run.PlayerPosition, door.Anchor(destination)) < .15f,
            "walking through " + id + " arrives at the opposite safe anchor in " + destination);
    }

    private static void Fight()
    {
        var session = view.Warehouse;
        var combat = session.Run;
        string room = session.Region.CurrentRoomId;
        int attacks = 0, absorbs = 0, resends = 0, dodges = 0;
        for (int i = 0; i < 30000 && session.Region.EncounterActive && session.Region.Status == DeliveryRegionStatus.Exploring; i++)
        {
            var run = session.Run;
            DeliveryEnemy nearest = null;
            float distance = float.PositiveInfinity;
            foreach (var enemy in run.Enemies)
            {
                float candidate = Vector2.Distance(enemy.Position, run.PlayerPosition);
                if (enemy.Health > 0 && candidate < distance) { distance = candidate; nearest = enemy; }
            }
            if (nearest == null) { Step(.01, Vector2.zero); continue; }
            Vector2 toward = (nearest.Position - run.PlayerPosition).normalized;
            if (run.AbsorbAvailable)
            { Input(DeliveryAction.Special, toward); absorbs++; }
            else if (run.Envelope && run.CanSpecial && distance < run.StoredAttack.Resend.distance)
            { Input(DeliveryAction.Special, toward); resends++; }
            else
            {
                DeliveryEnemy urgent = null;
                double lead = .16;
                foreach (var enemy in run.Enemies)
                {
                    double candidate = run.ContactLead(enemy);
                    if (candidate >= 0 && candidate < lead) { lead = candidate; urgent = enemy; }
                }
                if (urgent != null && run.CanDodge)
                {
                    Vector2 danger = urgent.ChargeTo - urgent.ChargeFrom;
                    Input(DeliveryAction.Dodge, new Vector2(-danger.y, danger.x).normalized); dodges++;
                }
                else if (distance <= run.Config.range * .98f && !run.Absorbing && !run.Resending && !run.Dodging &&
                    (run.Step == 0 || run.Step == 1 && run.AttackElapsed >= run.Config.followFrom &&
                        run.AttackElapsed <= run.Config.followUntil && !run.Queued))
                { Input(DeliveryAction.Attack, toward); attacks++; }
            }
            Step(.01, distance > .75f && !run.Absorbing && !run.Resending ? toward : Vector2.zero);
        }
        if (!session.Region.RoomState(room).Cleared)
            foreach (var enemy in combat.Enemies)
                Debug.Log($"WAREHOUSE COMBAT REMAIN room={room} time={combat.Time:F3} player={combat.PlayerPosition} enemy={enemy.Id} position={enemy.Position} HP={enemy.Health} guard={enemy.Guard} phase={enemy.Phase}");
        Check(session.Region.Status == DeliveryRegionStatus.Exploring && session.Region.RoomState(room).Cleared &&
            !session.Region.EncounterActive && combat.State == DeliveryState.Won && combat.Enemies.TrueForAll(enemy => enemy.Health == 0) && attacks + resends > 0,
            $"actual combat clears {room}; basic={attacks}, absorb={absorbs}, resend={resends}, dodge={dodges}, HP={session.Region.Health}.");
    }

    private static void WaitForRealDamage(bool fatal)
    {
        int before = view.Run.Health;
        for (int i = 0; i < 30000 && view.Warehouse.Region.Status == DeliveryRegionStatus.Exploring &&
            (fatal || view.Run.Health == before); i++) Step(.01, Vector2.zero);
        Check(fatal ? view.Warehouse.Region.Status == DeliveryRegionStatus.Failed : view.Run.Health < before && view.Run.Health > 0,
            fatal ? "actual enemy attacks produce a failed expedition." : "actual enemy contact damages the expedition without direct HP edits.");
    }

    private static void Click(Button button)
    {
        if (button == null || !button.enabledInHierarchy) throw new InvalidOperationException("Expected enabled warehouse button.");
        ((Action)typeof(Clickable).GetField("clicked", Private).GetValue(button.clickable))();
        if (view != null && view.gameObject.activeInHierarchy) view.Render();
    }

    private static void Capture(string name)
    {
        var previous = RenderTexture.active; RenderTexture.active = target;
        var image = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
        image.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0); image.Apply(); RenderTexture.active = previous;
        File.WriteAllBytes(Path.Combine(evidence, name + ".png"), image.EncodeToPNG());
        UnityEngine.Object.Destroy(image);
    }

    private static void Check(bool result, string message)
    {
        if (!result) throw new InvalidOperationException("WAREHOUSE PLAY FAIL " + message);
        count++; Debug.Log("WAREHOUSE PLAY PASS " + message);
    }

    private static void Finish(int exit)
    {
        EditorApplication.update -= Sample; SessionState.EraseBool(Key); DeliveryPlayTestProfile.Release(Key); EditorApplication.Exit(exit);
    }
}
