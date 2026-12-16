using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject MainMenu_Canvas;
    [SerializeField] private GameObject Options_Canvas;
    [SerializeField] private GameObject Credits_Canvas;
    [SerializeField] private GameObject ContinueGame_Button;
    [SerializeField] private GameObject FadeEffect;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Toggle toggleVsync;
    //[SerializeField] GameObject AudioManager;
    [SerializeField] private FadeEffect fadeEffect;
    [SerializeField] SoundEffectMananger soundEffectManager;

    private bool quitting;
    void OnApplicationQuit() => quitting = true;

    void Awake()
    {
        FadeEffect.SetActive(true);
    }

    void Start()
    {
        fadeEffect.FadeOut(1f);
        SetupGame();
        LoadMixers();
    }

    /// <summary>
    /// If theres no saved game, inicialize normal gaying
    /// </summary>
    void LoadSavedGame()
    {
        if (PlayerPrefs.HasKey("SavedGame")) //Continue Game
        {

        }
        else //New Game
        {

        }
    }

    public void SetupGame()
    {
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

    IEnumerator ContinueGame()
    {
        soundEffectManager.PlaySoundEffect(SoundEffectMananger.SoundEffect.ButtonClick, true);
        fadeEffect.FadeIn(1f);
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene("Main Game");
    }

    IEnumerator NewGame()
    {
        soundEffectManager.PlaySoundEffect(SoundEffectMananger.SoundEffect.ButtonClick, true);
        ResetProgressKeepSettings();
        fadeEffect.FadeIn(1f);
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene("Main Game");
    }

    public static void ResetProgressKeepSettings()
    {
        int vsync = PlayerPrefs.GetInt("Vsync", 1);
        float music = PlayerPrefs.GetFloat("MusicMixer", 0.5f);
        float sfx = PlayerPrefs.GetFloat("SFXMixer", 0.5f);
        PlayerPrefs.DeleteAll();
        PlayerPrefs.SetInt("Vsync", vsync);
        PlayerPrefs.SetFloat("MusicMixer", music);
        PlayerPrefs.SetFloat("SFXMixer", sfx);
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
        soundEffectManager.PlaySoundEffect(SoundEffectMananger.SoundEffect.ButtonClick, true);
        MainMenu_Canvas.SetActive(true);
        Credits_Canvas.SetActive(false);
    }

    IEnumerator ExitGame()
    {        
        soundEffectManager.PlaySoundEffect(SoundEffectMananger.SoundEffect.ButtonClick, true);
        fadeEffect.FadeIn(1f);
        yield return new WaitForSeconds(1f);
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #elif UNITY_WEBGL 
        Application.OpenURL(Application.absoluteURL);
        #else
        Application.Quit();
        #endif
    }

    public void ExitGameButton()
    {
        StartCoroutine(ExitGame());
    }

    public void ContinueGameButton()
    {
        StartCoroutine(ContinueGame());
    }

    public void NewGameButton()
    {
        StartCoroutine(NewGame());
    }

    public void ResetProgressButton()
    {
        StartCoroutine(ResetProgress());
    }

    IEnumerator ResetProgress()
    {
        soundEffectManager.PlaySoundEffect(SoundEffectMananger.SoundEffect.ButtonClick, true);
        fadeEffect.FadeIn(1f);
        yield return new WaitForSeconds(1f);
        fadeEffect.FadeOut(1f);
        yield return new WaitForSeconds(1f);        
        PlayerPrefs.DeleteAll();
        ContinueGame_Button.SetActive(false);
        SetUpSettings();
    }

    public void Vsync()
    {
        if (!Application.isPlaying) return;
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
        if (!Application.isPlaying) return;
        Debug.Log("Saving music: " + musicSlider.value);
        PlayerPrefs.SetFloat("MusicMixer", musicSlider.value);
        PlayerPrefs.Save();
        soundEffectManager.ChangeMusicVolume(musicSlider.value);
    }

    public void ChangeVolumeSFX()
    {
        if (!Application.isPlaying) return;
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
