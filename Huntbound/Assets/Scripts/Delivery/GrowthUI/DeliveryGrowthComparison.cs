public sealed partial class DeliveryGrowthScreen
{
    public bool ShowReceiptEquipmentComparison(string instanceId)
    {
        if (disposed || State.Locked || State.ReadFailed ||
            !State.Snapshot.equipment.Exists(item => item.instanceId == instanceId)) return false;

        if (inventoryLayout != null)
            State.Context.inventoryPage = State.Snapshot.equipment.FindIndex(item => item.instanceId == instanceId) / inventoryLayout.visibleCells;
        State.Select(instanceId);
        if (State.Context.page != DeliveryGrowthUIPage.Inventory || State.Context.materials)
            State.Navigate(DeliveryGrowthUIPage.Inventory);
        return true;
    }

    DeliveryGrowthEquipment HandItem(string id) => State.Snapshot?.equipment.Find(item =>
        item.instanceId == id && item.slotId == State.Settings.slotId);

    int HandHpDamage(bool weaponEquipped) => combat.baseHpDamage +
        (weaponEquipped && State.Snapshot.handMaintenanceLevel > 0 ? State.Settings.firstMaintenanceHpBonus : 0);
}
