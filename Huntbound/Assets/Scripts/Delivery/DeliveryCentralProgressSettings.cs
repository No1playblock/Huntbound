using System;
using System.IO;
using UnityEngine;

[Serializable]
public sealed class DeliveryCentralProgressSettings
{
    public int schemaVersion, mapVersion, encounterVersion;
    public string dataVersion, activityId, mapId, mapResource, encounterResource, completionId,
        prerequisiteActivityId, storageDirectory, storageVersion;

    public static DeliveryCentralProgressSettings Load()
    {
        var asset = Resources.Load<TextAsset>("Delivery/DeliveryCentralProgression");
        if (asset == null) throw new ArgumentException("Missing Delivery/DeliveryCentralProgression.");
        var value = Parse(asset.text);
        var map = DeliveryRegionDefinition.Load(value.mapResource);
        if (map.id != value.mapId || map.version != value.mapVersion)
            throw new ArgumentException("Central map does not match its progress contract.");
        DeliveryWarehouseSettings.Load(map, value.encounterResource);
        return value;
    }
    public static DeliveryCentralProgressSettings Parse(string json)
    {
        var value = JsonUtility.FromJson<DeliveryCentralProgressSettings>(json);
        if (value == null) throw new ArgumentException("Missing central progress settings.");
        value.Validate(); return value;
    }
    public void Validate()
    {
        if (schemaVersion != 1 || mapVersion <= 0 || encounterVersion <= 0 ||
            string.IsNullOrWhiteSpace(dataVersion) || string.IsNullOrWhiteSpace(activityId) ||
            string.IsNullOrWhiteSpace(mapId) || string.IsNullOrWhiteSpace(mapResource) ||
            string.IsNullOrWhiteSpace(encounterResource) || string.IsNullOrWhiteSpace(completionId) ||
            string.IsNullOrWhiteSpace(prerequisiteActivityId) || activityId == prerequisiteActivityId ||
            !Segment(storageDirectory) || !Segment(storageVersion) ||
            string.Equals(storageDirectory, "DeliveryProgress", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Invalid central progress identity/version/storage settings.");
    }
    private static bool Segment(string value) => !string.IsNullOrWhiteSpace(value) && value != "." && value != ".." &&
        value.IndexOfAny(Path.GetInvalidFileNameChars()) < 0 && value.IndexOf('/') < 0 && value.IndexOf('\\') < 0 &&
        value.Trim() == value && !value.EndsWith(".", StringComparison.Ordinal);
}
