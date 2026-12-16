using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerInput : MonoBehaviour
{
    [SerializeField] GamePlayLogic gamePlayLogic;
    [SerializeField] UIManager UIManager;
    [SerializeField] BookManager bookManager;
    [SerializeField] private GameObject BloodEffectCanvas;
    [SerializeField] SoundEffectMananger soundEffectMananger;

    public InputActionReference sacrifice;
    public InputActionReference enter;
    public InputActionReference endingSkip;

    public void OnEnable()
    {

        if (sacrifice! != null) sacrifice.action.started += Sacrificed;
        if (enter! != null) enter.action.started += PlayerSkippedTypeWriter;
        if (endingSkip! != null) endingSkip.action.started += SkipEnding;
    }

    public void OnDisable()
    {
        if (sacrifice != null) sacrifice.action.started -= Sacrificed;
        if (enter != null) enter.action.started -= PlayerSkippedTypeWriter;
        if (endingSkip != null) endingSkip.action.started -= SkipEnding;
    }

    public void Sacrificed(InputAction.CallbackContext context)
    {
        Debug.Log("Sacrifice");
        if (gamePlayLogic.Sacrifice()) StartCoroutine(BloodSplatter());
    }

    IEnumerator BloodSplatter()
    {
        soundEffectMananger.PlaySoundEffect(SoundEffectMananger.SoundEffect.Sacrifice, true);
        BloodEffectCanvas.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        BloodEffectCanvas.SetActive(false);
    }

    private void SkipEnding(InputAction.CallbackContext context)
    {
        EndingLogic ending = FindAnyObjectByType<EndingLogic>();
        if (ending != null) ending.SkipEnding();
    }

    public void PlayerSkippedTypeWriter(InputAction.CallbackContext context)
    {
        Debug.Log("TextSkipped");
        gamePlayLogic.SkipText();
    }

    public void Enter(InputAction.CallbackContext context)
    {
        Debug.Log("Enter");
    }

    void CountPotion()
    {
        PlayerPrefs.SetInt("PotionsUsed", PlayerPrefs.GetInt("PotionsUsed", 0) + 1);
    }

    public void DrinkLesserPotionButton()
    {
        CountPotion();
        soundEffectMananger.PlaySoundEffect(SoundEffectMananger.SoundEffect.PotionUse, true);
        gamePlayLogic.CurrentHealthValue += 20;
        PlayerPrefs.SetInt("Small health potion", PlayerPrefs.GetInt("Small health potion", 1) - 1);
        UIManager.PotionsUpdate();
    }
    public void DrinkMediumPotionButton()
    {
        CountPotion();
        soundEffectMananger.PlaySoundEffect(SoundEffectMananger.SoundEffect.PotionUse, true);
        gamePlayLogic.CurrentHealthValue += 40;
        PlayerPrefs.SetInt("Medium health potion", PlayerPrefs.GetInt("Medium health potion", 1) - 1);
        UIManager.PotionsUpdate();
    }

    public void DrinkHolyWaterButton()
    {
        CountPotion();
        soundEffectMananger.PlaySoundEffect(SoundEffectMananger.SoundEffect.PotionUse, true);
        gamePlayLogic.CurrentHealthValue += 100;
        gamePlayLogic.Aligment += 5;
        PlayerPrefs.SetInt("Holy Water", PlayerPrefs.GetInt("Holy Water", 1) - 1);
        UIManager.PotionsUpdate();
    }

    #region Books
    public void Book01Clicked()
    {
        soundEffectMananger.PlaySoundEffect(SoundEffectMananger.SoundEffect.BookOpen, true);
        bookManager.AddRitual(Rituals.book1);
        UIManager.ShowBook();
    }
    public void Book02Clicked()
    {
        soundEffectMananger.PlaySoundEffect(SoundEffectMananger.SoundEffect.BookOpen, true);
        bookManager.AddRitual(Rituals.book2);
        UIManager.ShowBook();
    }
    public void Book03Clicked()
    {
        soundEffectMananger.PlaySoundEffect(SoundEffectMananger.SoundEffect.BookOpen, true);
        bookManager.AddRitual(Rituals.book3);
        UIManager.ShowBook();
    }
    public void Book04Clicked()
    {
        soundEffectMananger.PlaySoundEffect(SoundEffectMananger.SoundEffect.BookOpen, true);
        bookManager.AddRitual(Rituals.book4);
        UIManager.ShowBook();
    }
    public void Book05Clicked()
    {
        soundEffectMananger.PlaySoundEffect(SoundEffectMananger.SoundEffect.BookOpen, true);
        bookManager.AddRitual(Rituals.book5);
        UIManager.ShowBook();
    }
    #endregion
}
