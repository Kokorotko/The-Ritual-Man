using UnityEngine;
using UnityEngine.Audio;

public class SoundEffectMananger : MonoBehaviour
{
    [SerializeField] private AudioClip[] soundEffects;
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource walk;
    [SerializeField] private AudioSource typeWriter;

    private bool quitting;
    void OnApplicationQuit() => quitting = true;

    public enum SoundEffect
    {
        ButtonClick,
        Sacrifice,
        BookOpen,
        BookClose,
        BookPageTurn,
        BuyItem,
        PotionUse,
        MadeRitual
    };

    public void PlaySoundEffect(SoundEffect soundEffect, bool isSFX, float volume = 1f)
    {
        if (quitting) return; // Prevent playing sounds when quitting the application
        AudioClip clip = soundEffects[(int)soundEffect];
        (isSFX ? sfxSource : musicSource).PlayOneShot(clip, volume);
    }

    public void WalkSoundEffect(bool turnOn, float volume = 1f)
    {
        walk.enabled = turnOn;
        walk.volume = volume;
    }

    public void ChangeMusicVolume(float volume)
    {
        float dB = Mathf.Log10(Mathf.Clamp(volume * volume, 0.0001f, 1f)) * 20f;
        mixer.SetFloat("Music", dB);
    }
    public void ChangeSFXVolume(float volume)
    {
        float dB = Mathf.Log10(Mathf.Clamp(volume * volume, 0.0001f, 1f)) * 20f;
        mixer.SetFloat("SFX", dB);
    }

    public void TextWritingSFX(bool turnOn, float volume = 1f)
    {
        typeWriter.enabled = turnOn;
        typeWriter.volume = volume;
    }
}