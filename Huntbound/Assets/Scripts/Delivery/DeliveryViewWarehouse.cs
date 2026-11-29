using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public sealed partial class DeliveryView
{
    public DeliveryWarehouseSession Warehouse { get; private set; }
    private DeliveryRegionToken pendingRegionToken;
    private VisualElement minimap, mapGrid;
    private Label mapTitle;
    private Button supplyButton, warehouseComplete, progressRetry;
    private VisualElement supplyPanel;
    private Label supplyInfo, supplyState;
    private readonly Dictionary<string, (SpriteRenderer floor, Label label)> warehouseDoors = new();
    private SpriteRenderer supplyMarker;
    private string mapRevision;
    private readonly List<Rect> doorLabelObstacles = new();
    private static readonly CustomStyleProperty<float> doorLabelInset = new("--warehouse-door-inset");
    private static readonly CustomStyleProperty<float> doorLabelGap = new("--warehouse-door-gap");
    private static readonly CustomStyleProperty<float> combatMapSpacing = new("--warehouse-combat-map-spacing");
    private static readonly CustomStyleProperty<float> combatMapCell = new("--warehouse-combat-map-cell");
    private static readonly CustomStyleProperty<float> combatMapGap = new("--warehouse-combat-map-gap");

    private void BuildWarehouse()
    {
        var style = Resources.Load<StyleSheet>("Delivery/Warehouse");
        if (style == null) throw new ArgumentException("Missing Delivery/Warehouse stylesheet.");
        root.styleSheets.Add(style);
        root.Q<Button>("deliveryRestart").text = Warehouse.Settings.restartLabel;
        supplyPanel = new VisualElement { name = "warehouseSupplyPanel" };
        supplyPanel.AddToClassList("warehouse-supply-panel"); safe.Add(supplyPanel);
        supplyInfo = new Label { name = "warehouseSupplyPreview", pickingMode = PickingMode.Ignore };
        supplyInfo.AddToClassList("warehouse-supply-info"); supplyPanel.Add(supplyInfo);
        supplyState = new Label { name = "warehouseSupplyState", pickingMode = PickingMode.Ignore };
        supplyState.AddToClassList("warehouse-supply-info"); supplyPanel.Add(supplyState);
        supplyButton = Button(Warehouse.Settings.supplyLabel, "warehouseSupply", () => { Warehouse.UseSupply(); SyncWarehouseRun(); Render(); });
        supplyButton.AddToClassList("warehouse-supply"); supplyPanel.Add(supplyButton);
        warehouseComplete = Button(Warehouse.Settings.completeLabel, "warehouseComplete", () =>
        { if (Warehouse.Central != null) ShowCentralConfirmation(); else { Warehouse.Complete(); SyncWarehouseRun(); Render(); } });
        warehouseComplete.AddToClassList("delivery-continue"); safe.Add(warehouseComplete);
        if (Warehouse.ProgressBinding != null)
        {
            message.name = "warehouseProgressResult";
            progressRetry = Button(Warehouse.ProgressBinding.Integration.Ui.retry, "warehouseProgressRetry", () =>
            { Warehouse.RetryProgress(); SyncWarehouseRun(); Render(); });
            progressRetry.AddToClassList("delivery-continue"); safe.Add(progressRetry);
        }
        if (Warehouse.EntryRoute.showMinimap)
        {
            minimap = new VisualElement { name = "warehouseMinimap", pickingMode = PickingMode.Ignore };
            minimap.AddToClassList("warehouse-minimap");
            minimap.RegisterCallback<CustomStyleResolvedEvent>(_ => mapRevision = null);
            mapTitle = new Label { name = "warehouseMapTitle", pickingMode = PickingMode.Ignore }; mapTitle.AddToClassList("warehouse-map-title"); minimap.Add(mapTitle);
            mapGrid = new VisualElement { pickingMode = PickingMode.Ignore }; mapGrid.AddToClassList("warehouse-map-grid"); minimap.Add(mapGrid);
            var legend = new Label(Warehouse.Settings.legend) { name = "warehouseMapLegend", pickingMode = PickingMode.Ignore }; legend.AddToClassList("warehouse-map-legend"); minimap.Add(legend);
            safe.Add(minimap);
        }
        foreach (var renderer in world.GetComponentsInChildren<SpriteRenderer>())
            if (renderer.name == "Lane edge") renderer.enabled = false;
        foreach (string side in new[] { "N", "S", "E", "W" })
        {
            var wall = Sprite("Warehouse boundary " + side, groundSquare, -90, false);
            wall.transform.rotation = Quaternion.Euler(90, 0, 0);
            wall.transform.position = Ground(Warehouse.Definition.DoorCenter(side)) + Vector3.up * .01f;
            wall.transform.localScale = side == "N" || side == "S"
                ? new Vector3(config.arena.x * 2, .08f, 1) : new Vector3(.08f, config.arena.y * 2, 1);
            wall.color = new Color(.75f, .67f, .4f);
        }
        foreach (var door in Warehouse.Definition.doors)
        {
            var floor = Sprite("Warehouse door " + door.id, groundSquare, -80, false);
            floor.transform.rotation = Quaternion.Euler(90, 0, 0);
            var label = new Label { name = "warehouseDoor-" + door.id, pickingMode = PickingMode.Ignore };
            label.AddToClassList("warehouse-door-label"); root.Add(label);
            warehouseDoors.Add(door.id, (floor, label));
        }
        supplyMarker = Sprite("Warehouse supply point", groundSquare, -80, false);
        supplyMarker.transform.rotation = Quaternion.Euler(90, 0, 0);
        supplyMarker.transform.localScale = new Vector3(1, 1, 1);
        if (Warehouse.Central != null) BuildCentralCombat();
    }

    private void ClearRoomCombatInput()
    {
        pendingInputs.Clear(); pendingRegionToken = default;
        specialPressed = false;
        if (specialPointer.HasValue && special.HasPointerCapture(specialPointer.Value)) special.ReleasePointer(specialPointer.Value);
        specialPointer = null;
    }

    private void ClearWarehouseInput()
    {
        ClearRoomCombatInput();
        var stick = root.Q("deliveryStick");
        if (pointer.HasValue && stick.HasPointerCapture(pointer.Value)) stick.ReleasePointer(pointer.Value);
        pointer = null; movement = Vector2.zero;
    }
    private void SyncWarehouseRun()
    {
        if (Warehouse == null || ReferenceEquals(Run, Warehouse.Run)) return;
        Run = Warehouse.Run; ClearWarehouseInput();
    }

    private void RenderWarehouse()
    {
        var region = Warehouse.Region;
        var settings = Warehouse.Settings;
        var room = Warehouse.Definition.Room(region.CurrentRoomId);
        bool active = region.Status == DeliveryRegionStatus.Exploring;
        bool blocked = Warehouse.ProgressBlocked;
        objective.text = settings.title + " · " + room.title;
        status.text = $"HP {region.Health}/{region.MaxHealth}" + (region.EncounterActive ? " · " + string.Format(config.enemyCountFormat, Run.Enemies.FindAll(enemy => enemy.Health > 0).Count) : "");
        if (region.EncounterActive && room.kind == "boss")
        {
            var boss = Run.Enemies.Find(enemy => enemy.Health > 0);
            status.text = string.Format(Run.Config.statusFormat, Run.Health, Run.Config.health, Run.Config.patrolName, boss?.Health ?? 0, Run.Config.enemyHealth, boss?.Guard ?? 0);
        }
        message.text = Warehouse.Guidance;
        if (Warehouse.Definition.IsLinear && active)
            message.text = region.RoomState(room.id).Cleared ? room.clearedObjective : room.objective;
        if (room.kind != "boss" || !active || !region.EncounterActive)
            phaseLabel.text = region.Status == DeliveryRegionStatus.Failed ? settings.failed : region.Status == DeliveryRegionStatus.Completed ? settings.completed :
                region.EncounterActive ? Warehouse.Definition.IsLinear ? Warehouse.Guidance : settings.fighting :
                region.RoomState(room.id).Cleared ? settings.cleared : settings.navigation;
        if (active && Warehouse.Definition.IsLinear && region.CompletionEligible) phaseLabel.text = settings.completionReady;
        if (Warehouse.ProgressBinding is { } binding)
        {
            if (Warehouse.EntryKind == DeliveryProgressEntryKind.Verification) objective.text += " · " + binding.Integration.Ui.verificationNote;
            if (binding.Receipt != null) message.text = binding.Integration.Result(binding.Receipt);
            if (binding.Error != null) { message.text = binding.Integration.Ui.error; phaseLabel.text = binding.Integration.Ui.pending; }
            progressRetry.style.display = binding.Error != null ? DisplayStyle.Flex : DisplayStyle.None;
        }
        message.style.display = message.text == phaseLabel.text ? DisplayStyle.None : DisplayStyle.Flex;
        continueButton.style.display = DisplayStyle.None;
        controls.style.display = active && !blocked ? DisplayStyle.Flex : DisplayStyle.None;
        root.Q<Button>("deliveryAttack").SetEnabled(active && !blocked && region.EncounterActive);
        special.SetEnabled(active && !blocked && region.EncounterActive);
        dodge.SetEnabled(active && !blocked && region.EncounterActive && Run.CanDodge);
        supplyPanel.style.display = active && room.kind == "supply" ? DisplayStyle.Flex : DisplayStyle.None;
        var supply = Warehouse.SupplyPreview;
        supplyButton.SetEnabled(supply.State == DeliverySupplyState.Ready);
        supplyInfo.text = Warehouse.LastSupplyResult is { } receipt
            ? string.Format(settings.supplySuccessFormat, receipt.Healed, receipt.Before, receipt.After, receipt.MaxHealth)
            : supply.State == DeliverySupplyState.Used ? string.Format(settings.supplyCurrentFormat, supply.Before, supply.MaxHealth)
            : string.Format(settings.supplyPreviewFormat, supply.Before, supply.MaxHealth, supply.After, supply.Healed, supply.Nominal,
                (decimal)Warehouse.Definition.supplyFraction * 100);
        supplyState.text = supply.State switch
        {
            DeliverySupplyState.Ready => settings.supplyReady,
            DeliverySupplyState.TooFar => settings.supplyTooFar,
            DeliverySupplyState.Full => settings.supplyFull,
            DeliverySupplyState.Used => settings.supplyUsed,
            DeliverySupplyState.NoRecovery => settings.supplyNoRecovery,
            _ => settings.supplyUnavailable
        };
        warehouseComplete.style.display = active && !blocked && region.CompletionEligible ? DisplayStyle.Flex : DisplayStyle.None;
        supplyMarker.enabled = active && room.kind == "supply";
        supplyMarker.transform.position = Ground(settings.supplyPosition) + Vector3.up * .012f;
        supplyMarker.color = region.RoomState(room.id).SupplyUsed ? Color.gray : new Color(.3f, .8f, .55f);

        var visibleDoors = new HashSet<string>();
        if (minimap != null)
        {
            PositionWarehouseMap(active && region.EncounterActive);
            var snapshot = region.MapSnapshot();
            foreach (var value in snapshot.Doors) visibleDoors.Add(value.Id);
            string revision = region.RunId + region.CurrentRoomId + region.Status + region.EncounterActive;
            foreach (var value in snapshot.Rooms) revision += value.Id + value.Visited + value.Cleared + value.SupplyUsed;
            if (mapRevision != revision) { DrawWarehouseMap(snapshot); mapRevision = revision; }
        }
        GatherDoorLabelObstacles();
        foreach (var door in Warehouse.Definition.doors)
        {
            var visual = warehouseDoors[door.id];
            string destination = door.Other(room.id);
            bool visible = destination != null && (Warehouse.Definition.IsLinear ? door.a == room.id : visibleDoors.Contains(door.id));
            visual.floor.enabled = visible;
            visual.label.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
            if (!visible) continue;
            bool open = region.IsDoorOpen(door.id);
            string side = door.Side(room.id);
            Vector2 center = Warehouse.Definition.DoorCenter(side);
            visual.floor.transform.position = Ground(center) + Vector3.up * .02f;
            visual.floor.transform.localScale = side == "N" || side == "S"
                ? new Vector3(Warehouse.Definition.doorWidth, .3f, 1) : new Vector3(.3f, Warehouse.Definition.doorWidth, 1);
            visual.floor.color = open ? settings.doorOpenColor : settings.doorLockedColor;
            visual.label.EnableInClassList("warehouse-door-locked", !open);
            visual.label.text = side + " · " + (open ? settings.doorOpen : settings.doorLocked) + " · " + Warehouse.Definition.Room(destination).title;
            Vector2 position = ProjectSignal(Ground(center * .92f) + Vector3.up * .08f);
            PositionWarehouseDoorLabel(visual.label, position);
        }
        if (Warehouse.Central != null) RenderCentralCombat();
    }

    private void PositionWarehouseMap(bool compact)
    {
        minimap.EnableInClassList("warehouse-minimap-combat", compact);
        if (compact)
        {
            var actions = root.Q(className: "delivery-actions");
            Rect bounds = safe.WorldToLocal(actions.worldBound);
            if (bounds.width > 0 && bounds.height > 0)
            {
                float gap = minimap.customStyle.TryGetValue(combatMapGap, out float value) ? value : 8;
                minimap.style.right = Mathf.Max(0, safe.layout.width - bounds.xMin + gap);
                minimap.style.bottom = Mathf.Max(0, safe.layout.height - bounds.yMax);
                return;
            }
        }
        minimap.style.right = StyleKeyword.Null;
        minimap.style.bottom = StyleKeyword.Null;
    }

    private void GatherDoorLabelObstacles()
    {
        doorLabelObstacles.Clear();
        AddDoorLabelObstacle(root.Q("deliveryStick"));
        AddDoorLabelObstacle(root.Q(className: "delivery-actions"));
        AddDoorLabelObstacle(root.Q(className: "delivery-header"));
        AddDoorLabelObstacle(root.Q(className: "delivery-top"));
        AddDoorLabelObstacle(minimap);
        AddDoorLabelObstacle(supplyPanel);
        AddDoorLabelObstacle(warehouseComplete);
        AddDoorLabelObstacle(progressRetry);
        AddDoorLabelPlayerObstacle();
    }

    private void AddDoorLabelPlayerObstacle()
    {
        if (PlayerSprite == null || !PlayerSprite.enabled || PlayerSprite.sprite == null) return;
        var bounds = PlayerSprite.sprite.bounds;
        Vector2 min = new(float.PositiveInfinity, float.PositiveInfinity);
        Vector2 max = new(float.NegativeInfinity, float.NegativeInfinity);
        // Protect the rendered quad, including transparent margins, without changing the actor's hitbox.
        for (int x = 0; x < 2; x++)
        for (int y = 0; y < 2; y++)
        {
            Vector3 corner = new(x == 0 ? bounds.min.x : bounds.max.x, y == 0 ? bounds.min.y : bounds.max.y, 0);
            if (PlayerSprite.flipX) corner.x = -corner.x;
            if (PlayerSprite.flipY) corner.y = -corner.y;
            Vector2 point = ProjectSignal(PlayerSprite.transform.TransformPoint(corner));
            if (!float.IsFinite(point.x) || !float.IsFinite(point.y)) return;
            min = Vector2.Min(min, point); max = Vector2.Max(max, point);
        }
        if (max.x > min.x && max.y > min.y) doorLabelObstacles.Add(Rect.MinMaxRect(min.x, min.y, max.x, max.y));
    }

    private void AddDoorLabelObstacle(VisualElement element)
    {
        if (element == null || element.resolvedStyle.display == DisplayStyle.None || !element.visible) return;
        Rect bounds = root.WorldToLocal(element.worldBound);
        if (bounds.width > 0 && bounds.height > 0) doorLabelObstacles.Add(bounds);
    }

    private void PositionWarehouseDoorLabel(Label label, Vector2 projected)
    {
        float inset = label.customStyle.TryGetValue(doorLabelInset, out float edge) ? edge : 12;
        float gap = label.customStyle.TryGetValue(doorLabelGap, out float clearance) ? clearance : 8;
        Rect panel = root.panel.visualTree.worldBound;
        Rect screen = Screen.safeArea;
        Vector2 min = root.WorldToLocal(new Vector2(panel.xMin + screen.xMin / Screen.width * panel.width,
            panel.yMin + (1 - screen.yMax / Screen.height) * panel.height));
        Vector2 max = root.WorldToLocal(new Vector2(panel.xMin + screen.xMax / Screen.width * panel.width,
            panel.yMin + (1 - screen.yMin / Screen.height) * panel.height));
        Rect area = Rect.MinMaxRect(min.x + inset, min.y + inset, max.x - inset, max.y - inset);
        var style = label.resolvedStyle;
        Vector2 text = label.MeasureTextSize(label.text, 0, VisualElement.MeasureMode.Undefined,
            0, VisualElement.MeasureMode.Undefined);
        Vector2 size = new(Mathf.Ceil(text.x + style.paddingLeft + style.paddingRight + style.borderLeftWidth + style.borderRightWidth),
            Mathf.Ceil(text.y + style.paddingTop + style.paddingBottom + style.borderTopWidth + style.borderBottomWidth));
        if (!float.IsFinite(size.x) || !float.IsFinite(size.y) || size.x <= 0 || size.y <= 0) return;
        label.style.width = size.x;
        label.style.height = size.y;
        Vector2 half = size * .5f;
        float left = area.xMin + half.x, right = Mathf.Max(left, area.xMax - half.x);
        float top = area.yMin + half.y, bottom = Mathf.Max(top, area.yMax - half.y);
        var xs = new List<float> { Mathf.Clamp(projected.x, left, right), left, right };
        var ys = new List<float> { Mathf.Clamp(projected.y, top, bottom), top, bottom };
        foreach (Rect obstacle in doorLabelObstacles)
        {
            xs.Add(Mathf.Clamp(obstacle.xMin - gap - half.x, left, right));
            xs.Add(Mathf.Clamp(obstacle.xMax + gap + half.x, left, right));
            ys.Add(Mathf.Clamp(obstacle.yMin - gap - half.y, top, bottom));
            ys.Add(Mathf.Clamp(obstacle.yMax + gap + half.y, top, bottom));
        }
        Vector2 best = new(xs[0], ys[0]);
        float distance = float.PositiveInfinity;
        foreach (float x in xs)
        foreach (float y in ys)
        {
            Rect candidate = new(new Vector2(x, y) - half, size);
            bool blocked = false;
            foreach (Rect obstacle in doorLabelObstacles)
            {
                Rect exclusion = Rect.MinMaxRect(obstacle.xMin - gap, obstacle.yMin - gap, obstacle.xMax + gap, obstacle.yMax + gap);
                if (candidate.Overlaps(exclusion)) { blocked = true; break; }
            }
            float score = (new Vector2(x, y) - projected).sqrMagnitude;
            if (!blocked && score < distance) { best = new Vector2(x, y); distance = score; }
        }
        label.style.left = best.x;
        label.style.top = best.y;
        doorLabelObstacles.Add(new Rect(best - half, size));
    }

    private void DrawWarehouseMap(DeliveryRegionMapSnapshot snapshot)
    {
        minimap.userData = snapshot; mapGrid.Clear();
        mapTitle.text = Warehouse.Definition.Room(Warehouse.Region.CurrentRoomId).title;
        int minX = int.MaxValue, maxY = int.MinValue;
        foreach (var room in Warehouse.Definition.rooms) { minX = Math.Min(minX, room.x); maxY = Math.Max(maxY, room.y); }
        float spacing = Warehouse.Settings.mapSpacing, cell = Warehouse.Settings.mapCellSize;
        if (minimap.ClassListContains("warehouse-minimap-combat"))
        {
            if (minimap.customStyle.TryGetValue(combatMapSpacing, out float compactSpacing)) spacing = compactSpacing;
            if (minimap.customStyle.TryGetValue(combatMapCell, out float compactCell)) cell = compactCell;
        }
        foreach (var door in snapshot.Doors)
        {
            var a = Warehouse.Definition.Room(door.A); var b = Warehouse.Definition.Room(door.B);
            float ax = (a.x - minX) * spacing + cell * .5f, ay = (maxY - a.y) * spacing + cell * .5f;
            float bx = (b.x - minX) * spacing + cell * .5f, by = (maxY - b.y) * spacing + cell * .5f;
            var line = new Label(door.Open ? "" : "x") { name = "mapDoor-" + door.Id, pickingMode = PickingMode.Ignore, userData = door };
            line.AddToClassList("warehouse-map-door"); line.EnableInClassList("warehouse-locked", !door.Open);
            line.EnableInClassList("warehouse-map-vertical", a.x == b.x);
            line.style.left = Math.Min(ax, bx); line.style.top = Math.Min(ay, by);
            line.style.width = Math.Max(3, Math.Abs(bx - ax)); line.style.height = Math.Max(3, Math.Abs(by - ay)); mapGrid.Add(line);
        }
        foreach (var room in snapshot.Rooms)
        {
            var node = new Label(room.Kind == "supply" ? Warehouse.Settings.supplyMapSymbol : room.Kind == "boss" ? Warehouse.Settings.bossMapSymbol : "")
            { name = "mapRoom-" + room.Id, pickingMode = PickingMode.Ignore, userData = room };
            node.AddToClassList("warehouse-map-room"); node.EnableInClassList("warehouse-current", room.Current);
            node.EnableInClassList("warehouse-visited", room.Visited); node.EnableInClassList("warehouse-cleared", room.Cleared);
            node.style.left = (room.X - minX) * spacing; node.style.top = (maxY - room.Y) * spacing;
            node.style.width = node.style.height = cell; mapGrid.Add(node);
            if (room.Current)
            {
                var ring = new VisualElement { name = "mapCurrent-" + room.Id, pickingMode = PickingMode.Ignore };
                ring.AddToClassList("warehouse-map-current-ring"); node.Add(ring);
            }
            if (room.SupplyUsed)
            {
                var used = new VisualElement { name = "mapSupplyUsed-" + room.Id, pickingMode = PickingMode.Ignore };
                used.AddToClassList("warehouse-map-supply-used"); node.Add(used);
            }
        }
    }
}
