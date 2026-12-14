using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    GamePlayLogic gamePlayLogic;
    UIManager UIManager;
    GameManager gameManager;
    private void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        gamePlayLogic = gameManager.GetComponent<GamePlayLogic>();
        UIManager = gameManager.GetComponent<UIManager>();
    }

    public void Sacrificed()
    {
        gamePlayLogic.Sacrifice();
    }

    public void ChangeToShop()
    {
        UIManager.ChangeBackground(true);
    }

    public void ChangeToGame()
    {
        UIManager.ChangeBackground(false);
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
