using System;
using UnityEngine;

[Serializable]
public sealed class DeliveryCentralPresentation
{
    public string title, select, route, policy, locked, ready, readError, retry, close, start,
        registering, fighting, navigation, eligible, prepare, confirmTitle, confirmNote, confirm,
        cancel, saving, unknown, first, repeat, failed, abandoned, returnTitle, previous, interrupted,
        recover, noReward, quit, styleResource;
    public static DeliveryCentralPresentation Load()
    {
        var asset = Resources.Load<TextAsset>("Delivery/DeliveryCentralUI");
        if (asset == null) throw new ArgumentException("Missing Delivery/DeliveryCentralUI.");
        var value = JsonUtility.FromJson<DeliveryCentralPresentation>(asset.text);
        if (value == null) throw new ArgumentException("Invalid central presentation.");
        foreach (var field in typeof(DeliveryCentralPresentation).GetFields())
            if (string.IsNullOrWhiteSpace((string)field.GetValue(value))) throw new ArgumentException("Missing central text: " + field.Name);
        return value;
    }
    public string Result(DeliveryCentralProgressReceipt receipt) => receipt.outcome == DeliveryProgressRunState.Completed
        ? (receipt.firstCompletion ? first : repeat) : receipt.outcome == DeliveryProgressRunState.Failed ? failed : abandoned;
}
