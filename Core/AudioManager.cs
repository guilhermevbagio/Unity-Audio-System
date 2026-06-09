using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField]
    private List<AudioPalette> audioPalettes = new List<AudioPalette>();

    private AudioPlayer audioPlayer;

    private void Awake()
    {
        GameObject newObj = new GameObject("AudioPlayerObject");

        audioPlayer = newObj.AddComponent<AudioPlayer>();
        newObj.AddComponent<Persist>();

        RefreshAudioSources();
    }

    public void AddPalette(AudioPalette palette)
    {
        if (palette != null && !audioPalettes.Contains(palette))
        {
            audioPalettes.Add(palette);
            RefreshAudioSources();
        }
    }

    public void RemovePalette(AudioPalette palette)
    {
        if (audioPalettes.Remove(palette))
        {
            RefreshAudioSources();
        }
    }

    public void ClearPalettes()
    {
        audioPalettes.Clear();
        RefreshAudioSources();
    }

    private void RefreshAudioSources()
    {
        List<AudioEntry> flatAudioList = new List<AudioEntry>();

        foreach (var palette in audioPalettes)
        {
            if (palette != null)
            {
                flatAudioList.AddRange(palette.AudioEntries);
            }
        }

        audioPlayer.RefreshAudioSources(flatAudioList);
    }

    public void Play(string clipName)
    {
        if (audioPlayer != null)
        {
            audioPlayer.Play(clipName);
        }
        else
        {
            Debug.LogError("AudioPlayer not initialized.");
        }
    }

    public void Stop(string clipName)
    {
        if (audioPlayer != null)
        {
            audioPlayer.Stop(clipName);
        }
    }

    public void StopAll()
    {
        if (audioPlayer != null)
        {
            audioPlayer.StopAll();
        }
    }

    public void SetVolume(string clipName, float volume)
    {
        if (audioPlayer != null)
        {
            audioPlayer.SetVolume(clipName, volume);
        }
    }

    public AudioSource GetAudioSource(string clipName)
    {
        if (audioPlayer != null)
        {
            return audioPlayer.GetAudioSource(clipName);
        }
        return null;
    }
}
