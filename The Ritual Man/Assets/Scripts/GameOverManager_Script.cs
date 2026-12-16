using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class GameOverManager_Script : MonoBehaviour
{
    [SerializeField] private GameObject FadeEffect;
    [SerializeField] private FadeEffect fadeEffect;
    [SerializeField] SoundEffectMananger soundEffectManager;

    private bool returning;

    private void Awake()
    {
        FadeEffect.SetActive(true);
    }
    void Start()
    {
        fadeEffect.FadeOut(1f);
    }

    public void ReturnToMainMenu()
    {
        if (returning) return;   // stops double-clicks starting it twice
        returning = true;
        StartCoroutine(ReturnFromGameOver());
    }

    private IEnumerator ReturnFromGameOver()
    {
        soundEffectManager.PlaySoundEffect(SoundEffectMananger.SoundEffect.ButtonClick, true);
        fadeEffect.FadeIn(1f);
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene("Main Menu");
    }
}
