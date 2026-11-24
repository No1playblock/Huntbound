using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public sealed class DeliveryMailboxAudioSettings
{
    public int schemaVersion;
    public string absorbSuccessResource, resendLaunchResource;
    public float absorbVolume, resendVolume;
    public static DeliveryMailboxAudioSettings Load()
    {
        var text = Resources.Load<TextAsset>("Delivery/Audio/MailboxCues");
        if (text == null) throw new ArgumentException("Missing Delivery/Audio/MailboxCues.");
        var value = JsonUtility.FromJson<DeliveryMailboxAudioSettings>(text.text);
        if (value == null || value.schemaVersion != 1 || string.IsNullOrWhiteSpace(value.absorbSuccessResource) ||
            string.IsNullOrWhiteSpace(value.resendLaunchResource) || !float.IsFinite(value.absorbVolume) ||
            !float.IsFinite(value.resendVolume) || value.absorbVolume < 0 || value.absorbVolume > 1 ||
            value.resendVolume < 0 || value.resendVolume > 1)
            throw new ArgumentException("Invalid mailbox audio settings.");
        return value;
    }
}

// Sound presentation only: absorption uses the existing new-success presentation branch;
// resend uses its committed model launch event. Never input or animation completion.
public sealed partial class DeliveryView
{
    private DeliveryMailboxAudioSettings mailboxAudioSettings;
    private AudioClip mailboxAbsorbClip, mailboxResendClip;
    private AudioSource mailboxAbsorbAudio, mailboxResendAudio;
    private DeliveryRun mailboxAudioRun;
    private int mailboxAudioGeneration;
    private long mailboxLastResendLaunch;
    private readonly HashSet<(int owner, long instance)> mailboxAbsorbEvents = new();
    public int MailboxAbsorbSoundPlays { get; private set; }
    public int MailboxResendSoundPlays { get; private set; }
    // This is a PlayOneShot submission event, not proof of physical-device audibility.
    public event Action<string, int, long> MailboxSoundPresented;

    private void BuildMailboxAudio()
    {
        mailboxAudioSettings = DeliveryMailboxAudioSettings.Load();
        mailboxAbsorbClip = Resources.Load<AudioClip>(mailboxAudioSettings.absorbSuccessResource);
        mailboxResendClip = Resources.Load<AudioClip>(mailboxAudioSettings.resendLaunchResource);
        if (mailboxAbsorbClip == null || mailboxResendClip == null)
            throw new ArgumentException("Missing configured mailbox success/launch AudioClip.");
        mailboxAbsorbAudio = MailboxSource(); mailboxResendAudio = MailboxSource();
        SyncMailboxAudio();
    }

    private AudioSource MailboxSource()
    {
        var value = gameObject.AddComponent<AudioSource>(); value.playOnAwake = false;
        value.spatialBlend = 0; value.dopplerLevel = 0; value.loop = false; value.pitch = 1;
        return value;
    }

    private void SyncMailboxAudio()
    {
        if (mailboxAudioSettings == null) return;
        if (disposed || Run == null || Run.State == DeliveryState.Closed || Run.State == DeliveryState.Delivered || Run.State == DeliveryState.Failed)
        { DetachMailboxAudio(); return; }
        if (ReferenceEquals(mailboxAudioRun, Run) && mailboxAudioGeneration == Run.Generation) return;
        DetachMailboxAudio(); mailboxAudioRun = Run; mailboxAudioGeneration = Run.Generation;
        mailboxAudioRun.AttackLaunched += OnMailboxResendLaunched;
        // A stored attack already present on bind/load must never replay a capture sound.
        if (Run.StoredAttack is DeliveryStoredAttack existing)
            mailboxAbsorbEvents.Add((existing.SourceOwnerId, existing.SourceInstanceId));
        // LastLaunch is deliberately not replayed on attachment or load.
    }

    private bool MailboxEventReady()
    {
        if (disposed || mailboxAudioRun == null || !ReferenceEquals(mailboxAudioRun, Run) ||
            Run.State != DeliveryState.Battle || Run.NavigationOnly) return false;
        if (mailboxAudioGeneration != Run.Generation)
        { ResetMailboxSoundState(); mailboxAudioGeneration = Run.Generation; }
        return true;
    }

    private void OnMailboxAbsorbed(DeliveryStoredAttack absorbed)
    {
        if (!MailboxEventReady() || !Run.Absorbing || absorbed == null || !ReferenceEquals(absorbed, Run.StoredAttack) || absorbed.SourceInstanceId <= 0 ||
            absorbed.SourceKind != "dash" && absorbed.SourceKind != "projectile" ||
            !mailboxAbsorbEvents.Add((absorbed.SourceOwnerId, absorbed.SourceInstanceId))) return;
        mailboxAbsorbAudio.PlayOneShot(mailboxAbsorbClip, mailboxAudioSettings.absorbVolume);
        MailboxAbsorbSoundPlays++;
        MailboxSoundPresented?.Invoke("absorb-success", mailboxAudioGeneration, absorbed.SourceInstanceId);
    }

    private void OnMailboxResendLaunched(DeliveryAttackLaunch launch)
    {
        if (!MailboxEventReady() || launch == null || !launch.IsResend || launch.Generation != Run.Generation ||
            launch.Id <= mailboxLastResendLaunch || launch.ResendKind != "dash" && launch.ResendKind != "projectile") return;
        mailboxLastResendLaunch = launch.Id;
        mailboxResendAudio.PlayOneShot(mailboxResendClip, mailboxAudioSettings.resendVolume);
        MailboxResendSoundPlays++;
        MailboxSoundPresented?.Invoke("resend-launch", mailboxAudioGeneration, launch.Id);
    }

    private void ResetMailboxSoundState()
    {
        mailboxAbsorbAudio?.Stop(); mailboxResendAudio?.Stop();
        mailboxAbsorbEvents.Clear(); mailboxLastResendLaunch = 0;
    }

    private void DetachMailboxAudio()
    {
        if (mailboxAudioRun != null)
        { mailboxAudioRun.AttackLaunched -= OnMailboxResendLaunched; }
        mailboxAudioRun = null; ResetMailboxSoundState();
    }

    private void DisposeMailboxAudio() => DetachMailboxAudio();
}
