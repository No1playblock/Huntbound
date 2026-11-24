using UnityEngine;
using UnityEngine.UIElements;
using System;
using System.Collections.Generic;

[DisallowMultipleComponent]
[RequireComponent(typeof(UIDocument))]
public sealed class HuntHubMusic : MonoBehaviour
{
    [SerializeField] private AudioClip hubClip;
    [SerializeField, Range(0f, 1f)] private float hubVolume = 0.8f;

    private UIDocument hubDocument;
    private AudioSource music;
    private bool hubWasVisible;
    private readonly HashSet<int> combatOwners = new();
    public AudioSource Source => music;
    public int CombatSuspensionCount => combatOwners.Count;

    public IDisposable AcquireCombatSuspension(UnityEngine.Object owner)
    {
        if (owner == null) throw new ArgumentNullException(nameof(owner));
        int id = owner.GetInstanceID();
        combatOwners.Add(id);
        hubWasVisible = false;
        if (music != null) music.Stop();
        return new CombatSuspension(this, id);
    }

    private sealed class CombatSuspension : IDisposable
    {
        private HuntHubMusic host;
        private readonly int id;
        public CombatSuspension(HuntHubMusic host, int id) { this.host = host; this.id = id; }
        public void Dispose() { if (host != null) host.combatOwners.Remove(id); host = null; }
    }

    private void Awake()
    {
        if (hubClip == null)
        {
            Debug.LogWarning("Assign a hub music clip to HuntHubMusic on the Hunt scene object.", this);
            enabled = false;
            return;
        }

        hubDocument = GetComponent<UIDocument>();
        music = gameObject.AddComponent<AudioSource>();
        music.playOnAwake = false;
        music.spatialBlend = 0f;
        music.loop = true;
        music.clip = hubClip;
        music.volume = hubVolume;
    }

    private void LateUpdate()
    {
        // DeliveryView hides the hub document during a run. Hub menus only change its contents.
        var hubRoot = hubDocument.rootVisualElement;
        bool hubVisible = combatOwners.Count == 0 && hubDocument.isActiveAndEnabled && hubRoot != null && hubRoot.style.display.value != DisplayStyle.None;
        if (hubVisible == hubWasVisible) return;

        hubWasVisible = hubVisible;
        if (hubVisible)
            music.Play();
        else
            music.Stop();
    }

    private void OnDisable()
    {
        hubWasVisible = false;
        if (music != null) music.Stop();
    }
}
