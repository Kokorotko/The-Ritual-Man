using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    [SerializeField] GamePlayLogic gamePlayLogic;
    [SerializeField] UIManager UIManager;
    [SerializeField] GameManager gameManager;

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
        UIManager.ShowBook(1);
    }
    public void Book02Clicked()
    {
        UIManager.ShowBook(2);
    }
    public void Book03Clicked()
    {
        UIManager.ShowBook(3);
    }
    public void Book04Clicked()
    {
        UIManager.ShowBook(4);
    }
    public void Book05Clicked()
    {
        UIManager.ShowBook(5);
    }
    #endregion
}
