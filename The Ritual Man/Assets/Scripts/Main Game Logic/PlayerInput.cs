using System.Collections;
using UnityEditor.EditorTools;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerInput : MonoBehaviour
{
    [SerializeField] GamePlayLogic gamePlayLogic;
    [SerializeField] UIManager UIManager;
    [SerializeField] BookManager bookManager;
    [SerializeField] private GameObject BloodEffectCanvas;

    public InputActionReference sacrifice;
    public InputActionReference enter;
    public InputActionReference endingSkip;

    public void OnEnable()
    {

        if (sacrifice! != null) sacrifice.action.started += Sacrificed;
        if (enter! != null) enter.action.started += PlayerSkippedTypeWriter;
        if (endingSkip! != null) endingSkip.action.started += SkipEnding;
    }

    public void Sacrificed(InputAction.CallbackContext context)
    {
        Debug.Log("Sacrifice");
        gamePlayLogic.Sacrifice();
        StartCoroutine(BloodSplatter());
    }

    IEnumerator BloodSplatter()
    {
        BloodEffectCanvas.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        BloodEffectCanvas.SetActive(false);
    }

    private void SkipEnding(InputAction.CallbackContext context)
    {
        FindAnyObjectByType<EndingLogic>().SkipEnding();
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

    public void DrinkLesserPotionButton()
    {
        gamePlayLogic.CurrentHealthValue += 20;
        PlayerPrefs.SetInt("Small health potion", PlayerPrefs.GetInt("Small health potion", 1) - 1);
        UIManager.PotionsUpdate();
    }
    public void DrinkMediumPotionButton()
    {
        gamePlayLogic.CurrentHealthValue += 40;
        PlayerPrefs.SetInt("Medium health potion", PlayerPrefs.GetInt("Medium health potion", 1) - 1);
        UIManager.PotionsUpdate();
    }

    public void DrinkHolyWaterButton()
    {
        gamePlayLogic.CurrentHealthValue += 100;
        gamePlayLogic.Aligment += 5;
        PlayerPrefs.SetInt("Holy Water", PlayerPrefs.GetInt("Holy Water", 1) - 1);
        UIManager.PotionsUpdate();
    }

    #region Books
    public void Book01Clicked()
    {
        bookManager.AddRitual(Rituals.book1);
        UIManager.ShowBook();
    }
    public void Book02Clicked()
    {
        bookManager.AddRitual(Rituals.book2);
        UIManager.ShowBook();
    }
    public void Book03Clicked()
    {
        bookManager.AddRitual(Rituals.book3);
        UIManager.ShowBook();
    }
    public void Book04Clicked()
    {
        bookManager.AddRitual(Rituals.book4);
        UIManager.ShowBook();
    }
    public void Book05Clicked()
    {
        bookManager.AddRitual(Rituals.book5);
        UIManager.ShowBook();
    }
    #endregion
}
