using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

[CreateAssetMenu(fileName = "AudioLibrary", menuName = "Chainsaw Lab/Audio Library")]
public class AudioLibrary : ScriptableObject
{
    [Tooltip("Mixer group every sound of this library is routed to.")]
    public AudioMixerGroup mixerGroup;

    [Header("Auto-filled. Do not edit manually.")]
    [Tooltip("Clips found in the source folders, sorted by path.")]
    public AudioClip[] clips;

    [Tooltip("Enum member name for each clip, index-aligned with clips.")]
    [HideInInspector] public string[] ids;

    private Dictionary<AudioId, AudioClip> lookup;

    /// <summary>Get a clip by its generated enum id. Returns null if not found.</summary>
    public AudioClip Get(AudioId id)
    {
        EnsureLookup();
        return lookup.TryGetValue(id, out var clip) ? clip : null;
    }

    /// <summary>Try-get variant.</summary>
    public bool TryGet(AudioId id, out AudioClip clip)
    {
        EnsureLookup();
        return lookup.TryGetValue(id, out clip);
    }

    private void EnsureLookup()
    {
        if (lookup != null) return;

        lookup = new Dictionary<AudioId, AudioClip>();
        int count = clips != null && ids != null ? Mathf.Min(clips.Length, ids.Length) : 0;

        for (int i = 0; i < count; i++)
        {
            if (clips[i] == null) continue;
            if (!System.Enum.TryParse(ids[i], out AudioId id)) continue;

            if (lookup.ContainsKey(id))
                Debug.LogWarning($"[AudioLibrary] Duplicate id '{ids[i]}' — using first one.");
            else
                lookup[id] = clips[i];
        }
    }

    private void OnValidate() => lookup = null;
}
