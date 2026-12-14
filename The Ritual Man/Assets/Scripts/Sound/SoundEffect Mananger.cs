using UnityEngine;
using UnityEngine.Audio;

public class SoundEffectMananger : MonoBehaviour
{
    [SerializeField] private AudioClip[] soundEffects;
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource walk;

    public enum SoundEffect
    {
        ButtonClick,
        Sacrifice,
        BookOpen,
        BookClose,
        BookPageTurn,
        ShopOpen,
        ShopClose,
    };
    void Awake()
    {
    }

    public void PlaySoundEffect(SoundEffect soundEffect, bool isSFX, float volume = 1f)
    {
        AudioClip clip = soundEffects[(int)soundEffect];
        (isSFX ? sfxSource : musicSource).PlayOneShot(clip, volume);
    }

    public void WalkSoundEffect(bool turnOn, float volume = 1f)
    {
        walk.enabled = turnOn;
    }

    public void ChangeMusicVolume(float volume)
    {
        float dB = Mathf.Log10(Mathf.Clamp(volume, 0.0001f, 1f)) * 20f;
        if (!mixer.SetFloat("Music", dB))
            Debug.LogError($"Exposed parameter 'Music' not found on the mixer.");
    }
    public void ChangeSFXVolume(float volume)
    {
        float dB = Mathf.Log10(Mathf.Clamp(volume, 0.0001f, 1f)) * 20f;
        if (!mixer.SetFloat("SFX", dB))
            Debug.LogError($"Exposed parameter 'SFX' not found on the mixer.");
    }
}