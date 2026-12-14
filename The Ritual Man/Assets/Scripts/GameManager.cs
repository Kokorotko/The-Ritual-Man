using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject MainMenu_Canvas;
    [SerializeField] private GameObject Options_Canvas;
    [SerializeField] private GameObject Credits_Canvas;
    [SerializeField] private GameObject ContinueGame_Button;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Toggle toggleVsync;
    private GameObject AudioManager;
    SoundEffectMananger soundEffectManager;

    private static bool GameStarted;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AudioManager = GameObject.Find("AudioManager");
        if (AudioManager == null)
        {
            Debug.LogError("AudioManager not found in the scene.");
            return;
        }
        soundEffectManager = AudioManager.GetComponent<SoundEffectMananger>();
        if (soundEffectManager == null)
        {
            Debug.LogError("SoundEffectMananger component not found on AudioManager.");
            return;
        }
        LoadMixers();
        SetupGame();
    }

    public void SetupGame()
    {
        GameStarted = false;
        MainMenu_Canvas.SetActive(true);
        Options_Canvas.SetActive(false);
        Credits_Canvas.SetActive(false);
        FindSavedGame();
        if (!PlayerPrefs.HasKey("Vsync"))
        {
            PlayerPrefs.SetInt("Vsync", 1); //standard            
        }
        int temp = PlayerPrefs.GetInt("Vsync");
        toggleVsync.isOn = temp > 0;
        PlayerPrefs.Save();
    }

    private void FindSavedGame()
    {
        if (!PlayerPrefs.HasKey("SavedGame"))
        {
            ContinueGame_Button.SetActive(false);
        }
    }

    public void ContinueGame()
    {
        soundEffectManager.PlaySoundEffect(SoundEffectMananger.SoundEffect.ButtonClick, true);
    }

    public void NewGame()
    {
        soundEffectManager.PlaySoundEffect(SoundEffectMananger.SoundEffect.ButtonClick, true);
        PlayerPrefs.SetInt("SavedGame", 1);
        PlayerPrefs.Save();
    }

    public void ShowOptions()
    {
        soundEffectManager.PlaySoundEffect(SoundEffectMananger.SoundEffect.ButtonClick, true);
        MainMenu_Canvas.SetActive(false);
        Options_Canvas.SetActive(true);
    }

    public void HideOptions()
    {
        soundEffectManager.PlaySoundEffect(SoundEffectMananger.SoundEffect.ButtonClick, true);
        MainMenu_Canvas.SetActive(true);
        Options_Canvas.SetActive(false);
    }

    public void ShowCredits()
    {
        soundEffectManager.PlaySoundEffect(SoundEffectMananger.SoundEffect.ButtonClick, true);
        MainMenu_Canvas.SetActive(false);
        Credits_Canvas.SetActive(true);
    }

    public void HideCredits()
    {
        MainMenu_Canvas.SetActive(true);
        Credits_Canvas.SetActive(false);
    }

    public void ExitGame()
    {
        soundEffectManager.PlaySoundEffect(SoundEffectMananger.SoundEffect.ButtonClick, true);
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #elif UNITY_WEBGL 
        Application.OpenURL(Application.absoluteURL);
        #else
        Application.Quit();
        #endif
    }

    public void ResetProgress()
    {
        soundEffectManager.PlaySoundEffect(SoundEffectMananger.SoundEffect.ButtonClick, true);
        PlayerPrefs.DeleteAll();
        ContinueGame_Button.SetActive(false);
        SetUpSettings();
    }

    public void Vsync()
    {
        soundEffectManager.PlaySoundEffect(SoundEffectMananger.SoundEffect.ButtonClick, true);
        if (toggleVsync.isOn)
        {
            toggleVsync.SetIsOnWithoutNotify(true);
            QualitySettings.vSyncCount = 1;
            PlayerPrefs.SetInt("Vsync", 1);
        }
        else
        {
            QualitySettings.vSyncCount = 0;
            PlayerPrefs.SetInt("Vsync", 0);
        }
        PlayerPrefs.Save();
    }

    public void ChangeVolumeMusic()
    {
        PlayerPrefs.SetFloat("MusicMixer", musicSlider.value);
        PlayerPrefs.Save();
        soundEffectManager.ChangeMusicVolume(musicSlider.value);
    }

    public void ChangeVolumeSFX()
    {
        PlayerPrefs.SetFloat("SFXMixer", sfxSlider.value);
        PlayerPrefs.Save();
        soundEffectManager.ChangeSFXVolume(sfxSlider.value);
    }

    private void LoadMixers()
    {
        if (PlayerPrefs.HasKey("MusicMixer"))
        {
            float temp = PlayerPrefs.GetFloat("MusicMixer");
            musicSlider.value = temp;
            soundEffectManager.ChangeMusicVolume(temp);
        }
        else
        {
            PlayerPrefs.SetFloat("MusicMixer", 0.5f);
            musicSlider.value = 0.5f;
            soundEffectManager.ChangeMusicVolume(0.5f);
        }
        if (PlayerPrefs.HasKey("SFXMixer"))
        {
            float temp = PlayerPrefs.GetFloat("SFXMixer");
            sfxSlider.value = temp;
            soundEffectManager.ChangeSFXVolume(temp);
        }
        else
        {
            PlayerPrefs.SetFloat("SFXMixer", 0.5f);
            sfxSlider.value = 0.5f;
            soundEffectManager.ChangeSFXVolume(0.5f);
        }
    }

    private void SetUpSettings()
    {
        int temp = 0;
        if (toggleVsync.isOn) temp++;
        PlayerPrefs.SetInt("Vsync", temp);
        PlayerPrefs.SetFloat("MusicMixer", musicSlider.value);
        PlayerPrefs.SetFloat("SFXMixer", sfxSlider.value);
        PlayerPrefs.Save();
    }
}
