using System;
using Delivery.RecoveryExpedition.Product;
using UnityEngine.UIElements;

public sealed partial class DeliveryView
{
    static partial void OpenRecoveryProductHost(UIDocument owner, Action closed, ref DeliveryView result)
        => result = OpenMode(owner, closed, null, recoveryProduct: true);
    private static bool RecoveryProductOwnsEntry => RecoveryProductSettlement.HasActiveRun;
}
