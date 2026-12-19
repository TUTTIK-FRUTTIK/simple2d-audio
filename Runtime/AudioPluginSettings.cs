using UnityEngine;

/// <summary>
/// Project-wide configuration for the audio plugin. Lives in the package's
/// Resources folder so the runtime can load it without a scene reference.
/// Edit it via Tools > Audio > Settings or Project Settings > Audio Plugin.
/// </summary>
[CreateAssetMenu(fileName = "AudioPluginSettings", menuName = "Chainsaw Lab/Audio Plugin Settings")]
public class AudioPluginSettings : ScriptableObject
{
    public const string ResourcePath = "AudioPluginSettings";

    public const int DefaultVoiceCount = 5;
    public const int MinVoiceCount = 1;
    public const int MaxVoiceCount = 64;

    [Tooltip("Library that stores the clips found in the source folders.")]
    public AudioLibrary library;

    [Tooltip("Folders scanned for AudioClips, including all of their subfolders.")]
    public string[] sourceFolders = { "Assets/Audio/SFX" };

    [Tooltip("Maximum number of sounds playing at once. When all are busy, the oldest one is reused.")]
    public int voiceCount = DefaultVoiceCount;

    public int EffectiveVoiceCount => Mathf.Clamp(voiceCount, MinVoiceCount, MaxVoiceCount);

    /// <summary>Returns the settings asset, or null if it has not been created yet.</summary>
    public static AudioPluginSettings Load()
    {
        return Resources.Load<AudioPluginSettings>(ResourcePath);
    }

    private void OnValidate()
    {
        voiceCount = Mathf.Clamp(voiceCount, MinVoiceCount, MaxVoiceCount);
    }
}
