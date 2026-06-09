using UnityEngine;

public class PlaySoundByName : MonoBehaviour
{
    [SerializeField]
    private string clipName;
    private AudioManager audioManager;

    void Start()
    {
        audioManager = ServiceLocator.Get<AudioManager>();
    }

    public void Trigger()
    {
        if (audioManager == null)
        {
            Logger.LogWarning("AudioManager reference not set on " + gameObject.name);
            return;
        }

        audioManager.Play(clipName);
    }
}
