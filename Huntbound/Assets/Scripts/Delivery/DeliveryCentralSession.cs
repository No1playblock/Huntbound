using System;
using UnityEngine;

// Registered Product central expeditions use their own ledger and base combat stats.
// The title owns pending/recovered records; an Eligible run is never replayed as a new battle.
public sealed class DeliveryCentralSession
{
    private readonly DeliveryCentralProgressSettings settings;
    public DeliveryCentralProgressBinding Binding { get; }
    public DeliveryCentralProgressSettings Settings => DeliveryCentralProgressSettings.Parse(JsonUtility.ToJson(settings));
    public bool Blocked => Binding.Blocked || Binding.Receipt != null;

    public DeliveryCentralSession(DeliveryCentralProgressBinding binding, DeliveryCentralProgressSettings settings)
    {
        Binding = binding ?? throw new ArgumentNullException(nameof(binding));
        this.settings = DeliveryCentralProgressSettings.Parse(JsonUtility.ToJson(settings ?? throw new ArgumentNullException(nameof(settings))));
        ValidateRegistration();
    }

    private void ValidateRegistration()
    {
        if (!Binding.Registered || Binding.Blocked || Binding.Receipt != null || Binding.EligibilityRequested || Binding.Pending.HasValue)
            throw new InvalidOperationException("Central battle requires confirmed fresh expedition registration.");
        var snapshot = Binding.Progress.Snapshot;
        var record = snapshot.runs.Find(run => run.runId == Binding.RunId.ToString("D"));
        if (snapshot.contractHash != DeliveryProgressStore.Hash(JsonUtility.ToJson(this.settings)) ||
            record == null || record.state != DeliveryProgressRunState.Exploring)
            throw new InvalidOperationException("Central battle does not match its saved registration contract.");
    }

    public void ValidateRoute(DeliveryEntryRoute route, DeliveryRegionDefinition map)
    {
        ValidateRegistration();
        if (route == null || map == null || route.id != settings.activityId ||
            route.regionResource != settings.mapResource || route.settingsResource != settings.encounterResource ||
            map.id != settings.mapId || map.version != settings.mapVersion || !map.IsLinear || route.showMinimap)
            throw new ArgumentException("Central route/map does not match its registered progress contract.");
    }

    public bool ReportEligibility(DeliveryRegionRun region)
    {
        if (region == null || !region.CompletionEligible || region.Health <= 0 || region.Status != DeliveryRegionStatus.Exploring)
            return false;
        return Binding.ReportEligibility();
    }

    public bool Complete(DeliveryRegionRun region)
    {
        if (Binding.Blocked || !ReportEligibility(region)) return false;
        return Binding.Settle(DeliveryProgressRunState.Completed) && Binding.Receipt?.outcome == DeliveryProgressRunState.Completed;
    }

    public bool PersistEnd(DeliveryRegionRun region)
    {
        // Closing is not a second retry/abandon path for an unknown write or pending delivery.
        if (region == null || Binding.Blocked) return false;
        if (Binding.Receipt != null) return true;
        if (Binding.EligibilityRequested || Binding.EligibilityReady || region.CompletionEligible) return false;
        return Binding.Settle(region.Status == DeliveryRegionStatus.Failed
            ? DeliveryProgressRunState.Failed : DeliveryProgressRunState.Abandoned);
    }

    public bool RetryProgress() => Binding.Retry();
}
