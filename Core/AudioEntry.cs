using System;
using UnityEngine;
using System.Collections.Generic;


[Serializable]
public class AudioEntry
{
    public string clipName;
    [Range(0f, 2f)]
    public float volume = 1f;
    [Range(0f, 2f)]
    public float randomizePitch = 0f;
    public List<AudioClip> audioClipVariants;
}
