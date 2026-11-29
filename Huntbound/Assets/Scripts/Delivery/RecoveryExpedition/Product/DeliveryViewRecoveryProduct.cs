using System;
using System.Linq;
using System.Collections.Generic;
using Delivery.RecoveryExpedition;
using Delivery.RecoveryExpedition.Product;
using UnityEngine;
using UnityEngine.UIElements;

public sealed partial class DeliveryView
{
    public RecoveryProductSession RecoverySession { get; private set; }
    private RecoveryProductContext recoveryOwner;
    private RecoveryProductPresentation recoveryText;
    private VisualElement recoveryPanel, recoveryMenu, recoveryMap;
    private Label recoveryState;
    private DeliveryReceipt04 recoveryReceiptView;
    private readonly Dictionary<string, Label> recoveryCells = new();
    private string recoveryRoom, recoveryMenuKey;
    private RecoveryState recoveryBoundState = (RecoveryState)(-1);
    private RecoveryToken recoveryInputToken;
    public bool RecoveryProductBlocked => recoveryOwner?.Blocked == true;
    public DeliveryGrowthV2Receipt RecoveryProductReceipt => recoveryOwner?.LastReceipt;
    public static DeliveryView OpenRecoveryProduct(UIDocument owner, Action closed = null)
    {
        if (owner == null) throw new ArgumentNullException(nameof(owner));
        DeliveryView result = null; OpenRecoveryProductHost(owner, closed, ref result);
        return result ?? throw new InvalidOperationException("B product View host hooks are not integrated.");
    }
    static partial void OpenRecoveryProductHost(UIDocument owner, Action closed, ref DeliveryView result);
    private void InitializeRecoveryProduct()
    {
        recoveryOwner = RecoveryProductSettlement.Current; recoveryText = recoveryOwner.Text;
        RecoverySession = recoveryOwner.Start();
        config = RecoverySession.Battle?.Config ?? DeliveryConfig.Load();
        config.arena = RecoverySession.Content.arena; config.playerSpawn = RecoverySession.Content.playerSpawn; config.health = RecoverySession.EffectiveStats.maximumHealth;
    }
    private void BuildRecoveryProduct()
    {
        const string resource = "Delivery/RecoveryExpedition/Product/Panel";
        var tree = Resources.Load<VisualTreeAsset>(resource); var style = Resources.Load<StyleSheet>("Delivery/RecoveryExpedition/Product/RecoveryProductPanel");
        if (tree == null || style == null) throw new ArgumentException("Missing B panel resource.");
        recoveryPanel = tree.CloneTree(); recoveryPanel.pickingMode = PickingMode.Ignore; recoveryPanel.style.position = Position.Absolute; recoveryPanel.style.left = recoveryPanel.style.right = recoveryPanel.style.top = recoveryPanel.style.bottom = 0; recoveryPanel.styleSheets.Add(style); root.Add(recoveryPanel);
        recoveryMap = recoveryPanel.Q("recoveryProductMap"); recoveryMenu = recoveryPanel.Q("recoveryProductMenu"); recoveryState = recoveryPanel.Q<Label>("recoveryProductState");
        combatHudCanvas.styleSheets.Add(style);
        var hud = combatHudCanvas.Q("deliveryCombatLayout");
        hud.Add(recoveryMap);
        hud.Add(recoveryState);
        foreach (var node in RecoverySession.Content.nodes)
        {
            var label = new Label { name = "b-map-" + node.id, pickingMode = PickingMode.Ignore };
            label.AddToClassList("b-map-cell"); label.style.left = 14 + node.x * 52; label.style.top = 64 - node.y * 48;
            recoveryMap.Add(label); recoveryCells.Add(node.id, label);
        }
        SyncRecoveryProduct();
    }
    private bool AcceptRecoveryProductInput()
    {
        recoveryOwner.RequireCurrentSource();
        if (RecoveryProductBlocked || RecoverySession.State != RecoveryState.Fighting || RecoverySession.Battle == null || Run != RecoverySession.Battle || Run.State != DeliveryState.Battle) return false;
        if (pendingInputs.Count == 0) recoveryInputToken = RecoverySession.Token;
        return true;
    }
    private void FlushRecoveryProductInput()
    {
        recoveryOwner.RequireCurrentSource();
        if (RecoveryProductBlocked) { ClearWarehouseInput(); return; }
        foreach (var input in pendingInputs) RecoverySession.TryCommand(recoveryInputToken, input.action, input.id, input.direction);
        pendingInputs.Clear(); if (!specialPressed) RecoverySession.ReleaseSpecial(RecoverySession.Token); SyncHitFeedback();
    }
    private void StepRecoveryProduct(double delta)
    {
        recoveryOwner.RequireCurrentSource();
        if (!RecoveryProductBlocked && RecoverySession.State == RecoveryState.Fighting) RecoverySession.TryTick(RecoverySession.Token, delta, movement);
        SyncHitFeedback(); recoveryOwner.Observe();
    }
    private void SyncRecoveryProduct()
    {
        if (RecoverySession == null || world == null) return;
        bool fighting = RecoverySession.State == RecoveryState.Fighting && RecoverySession.Battle != null && !RecoveryProductBlocked;
        var next = fighting ? RecoverySession.Battle : null;
        if (recoveryRoom == RecoverySession.CurrentNode.id && recoveryBoundState == RecoverySession.State && (!fighting || ReferenceEquals(Run, next)) &&
            (!RecoveryProductBlocked || Run.NavigationOnly)) return;
        config = fighting ? next.Config : DeliveryConfig.Parse(JsonUtility.ToJson(Run?.Config ?? config));
        config.health = RecoverySession.EffectiveStats.maximumHealth;
        bool roomCleared = !fighting && recoveryRoom == RecoverySession.CurrentNode.id && Run?.State == DeliveryState.Won;
        if (!fighting)
        {
            if (roomCleared)
            {
                config.playerSpawn = Run.PlayerPosition;
                config.initialForward = Run.Forward;
            }
            next = new DeliveryRun(config, true);
            if (RecoverySession.Health > 0 && !next.TryRestoreEntry(RecoverySession.Health, RecoverySession.StoredAttack)) throw new InvalidOperationException("Cannot display captured B room state.");
            if (roomCleared) CarryRoomClearHitFeedback(next);
        }
        Run = next; ClearWarehouseInput(); walkSource = null; patrolSprite = LoadSprite(config.enemySprite);
        recoveryBoundState = RecoverySession.State;
        if (roomCleared) return;
        foreach (var item in environmentRoots.Values) Destroy(item.gameObject);
        environmentRoots.Clear(); environmentDefinitions.Clear(); environmentSprites.Clear();
        var node = RecoverySession.Content.nodes.Single(n => n.id == RecoverySession.CurrentNode.id);
        var asset = Resources.Load<TextAsset>(node.environment); if (asset == null) throw new ArgumentException("Missing B environment.");
        var layout = JsonUtility.FromJson<DeliveryEnvironmentDefinition>(asset.text); layout.Validate(node.environment); environmentDefinitions.Add(layout);
        foreach (var item in layout.placements) if (!environmentSprites.ContainsKey(item.resource)) environmentSprites.Add(item.resource, LoadSprite(item.resource));
        recoveryRoom = node.id;
    }
    private void RecoveryButton(string label, string id, Action action, VisualElement parent = null)
    {
        var button = new Button { text = label, name = id };
        BindRecoveryButton(button, action);
        (parent ?? recoveryMenu).Add(button);
    }

    private void BindRecoveryButton(Button button, Action action)
    {
        button.AddToClassList("b-choice");
        button.clicked += () =>
        {
            ClearWarehouseInput();
            recoveryOwner.RequireCurrentSource();
            action();
            if (!disposed) Render();
        };
    }
    private void RecoveryLabel(string label, VisualElement parent = null)
    {
        var text = new Label(label) { pickingMode = PickingMode.Ignore };
        text.AddToClassList("b-copy");
        (parent ?? recoveryMenu).Add(text);
    }
    private VisualElement RecoveryChoiceRow()
    {
        var row = new VisualElement();
        row.AddToClassList("ux29-recovery-cards");
        recoveryMenu.Add(row);
        return row;
    }

    private static void AdvanceRecoveryRoom(RecoveryProductSession session, RecoveryToken token)
    {
        if (session.Advance(token) && session.State == RecoveryState.Fighting) session.TryStart(session.Token);
    }
    private void RenderRecoveryProduct()
    {
        if (RecoverySession == null || recoveryPanel == null) return;
        var s = RecoverySession; var c = s.Content; bool blocked = RecoveryProductBlocked;
        bool fighting = s.State == RecoveryState.Fighting && s.Battle != null && !blocked;
        string state = blocked ? recoveryText.pending : recoveryText.states[(int)s.State];
        objective.text = recoveryText.title + " · " + c.nodes.Single(n => n.id == s.CurrentNode.id).title;
        message.text = blocked ? recoveryOwner.Error : recoveryOwner.Durable ? recoveryText.paid : state;
        status.text = string.Format(recoveryText.entry, s.Health, s.EffectiveStats.maximumHealth);
        phaseLabel.style.display = fighting ? DisplayStyle.None : DisplayStyle.Flex; phaseLabel.text = state;
        recoveryState.text = state + "\n" + (s.StoredAttack == null ? recoveryText.noStored : recoveryText.stored) + "\n" +
            string.Format(recoveryText.temporary, string.IsNullOrEmpty(s.SelectedBuffId) ? recoveryText.noBuff : c.buffs.Single(b => b.id == s.SelectedBuffId).title);
        var plannedRoute = s.PlannedRoute;
        var visitedNodes = s.VisitedNodes;
        foreach (var node in c.nodes)
        {
            var cell = recoveryCells[node.id];
            bool excluded = plannedRoute.Count > 0 && !plannedRoute.Contains(node.id);
            cell.text = excluded ? "X" : "";
            cell.EnableInClassList("b-map-excluded", excluded);
            cell.EnableInClassList("b-map-visited", visitedNodes.Contains(node.id));
            cell.EnableInClassList("b-map-current", node.id == s.CurrentNode.id);
        }
        controls.style.display = fighting ? DisplayStyle.Flex : DisplayStyle.None;
        root.Q<Button>("deliveryRestart").style.display = DisplayStyle.None;
        root.Q<Button>("deliveryExit").text = recoveryText.exit; root.Q<Button>("deliveryExit").SetEnabled(!blocked);
        continueButton.style.display = DisplayStyle.None;
        SetApprovedScreenVisibility(recoveryMenu,!fighting||blocked,s.CurrentNode.id+"/"+s.State+"/"+blocked+"/"+recoveryOwner.Durable);
        string choiceState=s.CurrentNode.id+"/"+s.State;
        if(approvedChoiceState!=choiceState){approvedChoiceState=choiceState;approvedChoice=null;}
        string key = s.CurrentNode.id + "/" + s.State + "/" + blocked + "/" + recoveryOwner.Durable + "/" +
            (s.State == RecoveryState.ChoosingRoute ? "" : approvedChoice);
        if (recoveryMenuKey != key)
        {
            recoveryMenuKey = key; recoveryMenu.Clear();
            var token = s.Token;
            if (blocked) { RecoveryLabel(recoveryOwner.Error); RecoveryButton(recoveryText.retry, "bProductRetry", () => recoveryOwner.Retry()); }
            else if (s.State == RecoveryState.ChoosingBuff)
            {
                RecoveryLabel(approvedText.buffTitle);
                var cards=RecoveryChoiceRow();
                foreach (var id in s.OfferedBuffs) { var selected = id; RecoveryButton(c.buffs.Single(b => b.id == id).title, "bProductBuff-" + id, () => {approvedChoice=selected;recoveryMenuKey=null;},cards); }
                RecoveryButton(recoveryText.noBuff, "bProductBuffNone", () => {approvedChoice="";recoveryMenuKey=null;});
                RecoveryButton(approvedText.confirmSelection,"bProductBuffConfirm",()=>{if(approvedChoice!=null)s.ChooseBuff(token,approvedChoice);});
            }
            else if (s.State == RecoveryState.ChoosingRoute)
            {
                BuildRecoveryRoute10(s, token);
            }
            else if (s.State == RecoveryState.Moving)
            {
                if(approvedSupplyNode==s.CurrentNode.id)BuildRecoverySupply10(approvedSupplyBefore,approvedSupplyAfter,true);
                RecoveryButton(c.next, "bProductNext", () => AdvanceRecoveryRoom(s, token));
            }
            else if (s.State == RecoveryState.Supply)
            {
                int healed = Math.Min(s.EffectiveStats.maximumHealth, s.Health + (int)((long)s.EffectiveStats.maximumHealth * s.CurrentNode.healBasisPoints / 10000));
                BuildRecoverySupply10(s.Health,healed,false);
                RecoveryButton(c.supplyUse, "bProductSupply", () => { if (token.Equals(s.Token)) ResolveApprovedSupply(true); });
                recoveryMenu.Q<Button>("bProductSupply").SetEnabled(healed > s.Health);
                RecoveryButton(c.supplySkip, "bProductSkip", () => { if (token.Equals(s.Token)) ResolveApprovedSupply(false); });
            }
            else if (s.State == RecoveryState.Eligible) RecoveryButton(recoveryText.confirm, "bProductConfirm", () => recoveryOwner.Confirm());
            else if (s.State == RecoveryState.Failed || s.State == RecoveryState.Abandoned)
            { RecoveryLabel(recoveryText.failed); RecoveryButton(recoveryText.restart, "bProductRestart", RestartRecoveryProduct); RecoveryButton(recoveryText.exit, "bProductReturn", Close); }
        }
        foreach (var button in recoveryMenu.Query<Button>().ToList())
            if (button.name == "bProductBuffConfirm" || button.name == "bProductRouteConfirm")button.SetEnabled(approvedChoice!=null);
    }
    private void RenderRecoveryReceipt()
    {
        if (recoveryReceiptView != null || !recoveryOwner.Durable ||
            RecoveryProductReceipt is not { outcome: DeliveryGrowthV2RunState.Completed } receipt ||
            receipt.runId != RecoverySession.StartInfo.runId) return;

        recoveryReceiptView = new DeliveryReceipt04(true, recoveryText.completed, recoveryText.title,
            recoveryText.paid, approvedText.receiptTitle) { name = "deliveryRecoveryReceipt", userData = receipt.runId };
        foreach (var change in receipt.materials)
            AddReward(change.itemId, change.delta);
        foreach (var item in receipt.equipment)
            AddReward(item.definitionId, 1);
        recoveryReceiptView.ActionButton("bProductReturn", recoveryText.exit, "ux29-inventory-button-upgrade",
            "route-repeat", Close, "int076-receipt-icon-route-truck");
        foreach (var element in root.Children()) element.style.visibility = Visibility.Hidden;
        root.Add(recoveryReceiptView);
        recoveryReceiptView.Q<Button>("bProductReturn").Focus();

        void AddReward(string id, long quantity)
        {
            var item = recoveryText.items.Single(entry => entry.id == id);
            var art = approvedText.receiptArts.FirstOrDefault(entry => entry.id == item.icon)?.asset ?? "icon-info";
            recoveryReceiptView.Reward("deliveryRecoveryReward-" + item.displayId, art, item.name, quantity);
        }
    }
    private void RestartRecoveryProduct()
    {
        if (RecoveryProductBlocked) return; ClearWarehouseInput(); RecoverySession = recoveryOwner.Restart(); recoveryRoom = null; recoveryMenuKey = null; approvedSupplyNode = null; Render();
    }
    private bool TryLeaveRecoveryProduct() => recoveryOwner == null || recoveryOwner.Leave();
    private void DisposeRecoveryProduct()
    { if (RecoverySession != null && recoveryOwner != null && ReferenceEquals(recoveryOwner.Session, RecoverySession) && !recoveryOwner.Blocked) recoveryOwner.Leave(); }
}





