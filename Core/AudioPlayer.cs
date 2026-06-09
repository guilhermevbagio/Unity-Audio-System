using System.Collections.Generic;
using UnityEngine;

public class AudioPlayer : MonoBehaviour
{
    private Dictionary<string, AudioSource> audioSources = new Dictionary<string, AudioSource>();
    private List<AudioEntry> runtimeAudioEntries = new List<AudioEntry>();
    private Dictionary<string, AudioEntry> runtimeAudioEntryMap = new Dictionary<string, AudioEntry>();

    private Dictionary<string, List<AudioClip>> clipVariants = new Dictionary<string, List<AudioClip>>();

    public void RefreshAudioSources(List<AudioEntry> flatAudioEntries)
    {
        foreach (var audioSource in audioSources.Values)
        {
            if (audioSource != null)
            {
                Destroy(audioSource);
            }
        }
        audioSources.Clear();
        runtimeAudioEntries.Clear();
        runtimeAudioEntryMap.Clear();
        clipVariants.Clear();

        runtimeAudioEntries.AddRange(flatAudioEntries);

        foreach (var entry in flatAudioEntries)
        {
            if (entry.audioClipVariants == null || entry.audioClipVariants.Count == 0)
            {
                Debug.LogWarning($"AudioEntry '{entry.clipName}' has no audio clip variants assigned.");
                continue;
            }

            AudioSource audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.spatialBlend = 0f;
            audioSource.volume = entry.volume;
            audioSource.playOnAwake = false;

            audioSources[entry.clipName] = audioSource;
            runtimeAudioEntryMap[entry.clipName] = entry;
            clipVariants[entry.clipName] = entry.audioClipVariants;
        }
    }

    public void Play(string clipName)
    {
        if (!audioSources.TryGetValue(clipName, out AudioSource audioSource) ||
            !clipVariants.TryGetValue(clipName, out List<AudioClip> variants))
        {
            Debug.LogWarning($"Audio clip '{clipName}' not found in runtime audio list.");
            return;
        }

        if (audioSource == null)
        {
            Debug.LogWarning($"AudioSource for '{clipName}' is null.");
            return;
        }

        if (variants == null || variants.Count == 0)
        {
            Debug.LogWarning($"No variants available to play for '{clipName}'.");
            return;
        }

        int randomIndex = Random.Range(0, variants.Count);
        AudioClip randomClip = variants[randomIndex];

        if (randomClip == null)
        {
            Debug.LogWarning($"Selected variant clip at index {randomIndex} for '{clipName}' is null.");
            return;
        }

        float originalPitch = audioSource.pitch;

        if (runtimeAudioEntryMap.TryGetValue(clipName, out AudioEntry audioEntry))
        {
            float randomizePitch = Mathf.Max(0f, audioEntry.randomizePitch);
            if (randomizePitch > 0f)
            {
                audioSource.pitch = Random.Range(1f - randomizePitch, 1f + randomizePitch);
            }
        }

        audioSource.PlayOneShot(randomClip, audioSource.volume);
        audioSource.pitch = originalPitch;
    }

    public void Stop(string clipName)
    {
        if (!audioSources.TryGetValue(clipName, out AudioSource audioSource))
        {
            Debug.LogWarning($"Audio clip '{clipName}' not found in runtime audio list.");
            return;
        }

        if (audioSource != null)
        {
            audioSource.Stop();
        }
    }

    public void StopAll()
    {
        foreach (var audioSource in audioSources.Values)
        {
            if (audioSource != null)
            {
                audioSource.Stop();
            }
        }
    }

    public void SetVolume(string clipName, float volume)
    {
        if (!audioSources.TryGetValue(clipName, out AudioSource audioSource))
        {
            Debug.LogWarning($"Audio clip '{clipName}' not found in runtime audio list.");
            return;
        }

        if (audioSource != null)
        {
            audioSource.volume = Mathf.Clamp01(volume);
        }
    }

    public AudioSource GetAudioSource(string clipName)
    {
        audioSources.TryGetValue(clipName, out AudioSource audioSource);
        return audioSource;
    }
}