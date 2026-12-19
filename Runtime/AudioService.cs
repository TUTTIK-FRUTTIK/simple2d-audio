using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Global, static access point for the AudioClips of the AudioLibrary referenced by
/// AudioPluginSettings. Safe to call from anywhere, any scene.
/// </summary>
public static class AudioService
{
    private static AudioLibrary library;
    private static Dictionary<AudioId, AudioClip> enumCache;

    private static Dictionary<AudioSource, float> audioSources;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        // Statics survive play sessions when domain reload is disabled.
        library = null;
        enumCache = null;
        audioSources = null;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void Initialize()
    {
        AudioPluginSettings settings = AudioPluginSettings.Load();
        if (settings == null)
            Debug.LogError("[AudioService] AudioPluginSettings not found. Open Tools > Audio > Settings to create it.");

        library = settings != null ? settings.library : null;
        if (library == null)
            Debug.LogError("[AudioService] No AudioLibrary assigned. Open Tools > Audio > Settings to create one.");

        int audioSourcesCount = settings != null ? settings.EffectiveVoiceCount : AudioPluginSettings.DefaultVoiceCount;

        audioSources = new Dictionary<AudioSource, float>(audioSourcesCount);

        GameObject audioObject = new GameObject("AudioObject");
        Object.DontDestroyOnLoad(audioObject);

        for (int i = 0; i < audioSourcesCount; i++)
        {
            AudioSource source = audioObject.AddComponent<AudioSource>();
            audioSources[source] = 0f;
            source.playOnAwake = false;
            source.loop = false;
            source.outputAudioMixerGroup = library != null ? library.mixerGroup : null;
        }
    }

    public static AudioSource Play(AudioId id, float volume = 1f, float pitch = 1f)
    {
        if (audioSources == null) return null;

        AudioClip clip = GetClip(id);
        if (clip == null) return null;

        AudioSource source = GetNextAudioSource();
        source.clip = clip;
        source.volume = volume;
        source.pitch = pitch;
        source.Play();
        audioSources[source] = Time.time;
        return source;
    }

    /// <summary>Returns the clip for an id, or null (logs a warning).</summary>
    public static AudioClip GetClip(AudioId id)
    {
        if (TryGetClip(id, out var clip)) return clip;
        Debug.LogWarning($"[AudioService] No AudioClip for AudioId.{id}");
        return null;
    }

    /// <summary>Non-logging lookup.</summary>
    public static bool TryGetClip(AudioId id, out AudioClip clip)
    {
        clip = null;
        if (library == null) return false;

        EnsureCache();
        return enumCache.TryGetValue(id, out clip) && clip != null;
    }

    private static AudioSource GetNextAudioSource()
    {
        foreach (var audioSource in audioSources.Keys)
        {
            if (!audioSource.isPlaying) return audioSource;
        }

        AudioSource olderSource = null;
        float olderPlayTime = float.MaxValue;

        foreach (var audioSource in audioSources)
        {
            if (audioSource.Value < olderPlayTime)
            {
                olderSource = audioSource.Key;
                olderPlayTime = audioSource.Value;
            }
        }

        return olderSource;
    }

    private static void EnsureCache()
    {
        if (enumCache != null) return;

        enumCache = new Dictionary<AudioId, AudioClip>();
        AudioClip[] clips = library.clips;
        string[] ids = library.ids;

        if (clips == null || ids == null) return;

        int count = Mathf.Min(clips.Length, ids.Length);
        for (int i = 0; i < count; i++)
        {
            if (clips[i] == null) continue;
            if (!System.Enum.TryParse(ids[i], out AudioId id)) continue;

            enumCache[id] = clips[i];
        }
    }
}
