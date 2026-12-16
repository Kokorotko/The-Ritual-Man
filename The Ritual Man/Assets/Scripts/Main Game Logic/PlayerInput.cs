using UnityEditor.EditorTools;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerInput : MonoBehaviour
{
    [SerializeField] GamePlayLogic gamePlayLogic;
    [SerializeField] UIManager UIManager;
    [SerializeField] BookManager bookManager;
    [SerializeField] private GameObject BloodEffectCanvas;

    public InputActionReference sacrifice;
    public InputActionReference enter;

    public void OnEnable()
    {
        sacrifice.action.started += Sacrificed;
        enter.action.started += PlayerSkippedTypeWriter;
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

    public void PlayerSkippedTypeWriter(InputAction.CallbackContext context)
    {
        Debug.Log("TextSkipped");
        gamePlayLogic.SkipText();
    }

    public void Enter(InputAction.CallbackContext context)
    {
        Debug.Log("Enter");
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
