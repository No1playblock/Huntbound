using System.Collections.Generic;

// INT-093 opt-in presentation. The medium is stationary in world space and uses the model clock.
public sealed partial class DeliveryView
{
    private readonly Dictionary<string, DeliveryHeightFogSettings> heightFogSettings = new();
    private DeliveryHeightFogRenderer heightFog;

    private void RenderHeightFog(DeliveryEnvironmentDefinition definition)
    {
        string resource = definition?.heightFogResource;
        if (string.IsNullOrWhiteSpace(resource))
        {
            if (heightFog != null && heightFog.enabled)
            {
                heightFog.Configure(null, null, null);
                heightFog.enabled = false;
            }
            return;
        }
        var settings = GetHeightFogSettings(resource);
        if (heightFog == null) heightFog = ViewCamera.gameObject.AddComponent<DeliveryHeightFogRenderer>();
        heightFog.enabled = true;
        UnityEngine.Texture2D distance = null;
        preparedRoomFog.TryGetValue(definition, out distance);
        heightFog.Configure(settings, world, config.walkFootprint, distance);
        if (SupportsRoomPreparation && distance == null && config.walkFootprint != null)
        {
            var retained = heightFog.RetainFloorDistance();
            if (retained != null)
            {
                preparedRoomFog.Add(definition, retained);
                generatedWarningAssets.Add(retained);
            }
        }
        heightFog.FrameTime = (float)Run.Time;
    }
    private DeliveryHeightFogSettings GetHeightFogSettings(string resource)
    {
        if (!heightFogSettings.TryGetValue(resource, out var settings))
        {
            settings = DeliveryHeightFogSettings.Load(resource);
            heightFogSettings.Add(resource, settings);
        }
        return settings;
    }
}
