using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "AudioPalette", menuName = "Audio/Audio Palette")]
public class AudioPalette : ScriptableObject
{
    [SerializeField]
    private List<AudioEntry> audioEntries = new List<AudioEntry>();

    public List<AudioEntry> AudioEntries => audioEntries;
}
