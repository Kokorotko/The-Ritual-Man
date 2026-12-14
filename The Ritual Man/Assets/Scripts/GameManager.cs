using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject MainMenu_Canvas;
    [SerializeField] private GameObject Options_Canvas;
    [SerializeField] private GameObject Credits_Canvas;

    private static bool GameStarted;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetupGame();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetupGame()
    {
        GameStarted = false;
        MainMenu_Canvas.SetActive(true);
        Options_Canvas.SetActive(false);
        Credits_Canvas.SetActive(false);
    }

    public void StartGame()
    {
        GameStarted = true;
    }

    public void ShowOptions()
    {
        MainMenu_Canvas.SetActive(false);
        Options_Canvas.SetActive(true);
    }

    public void HideOptions()
    {
        MainMenu_Canvas.SetActive(true);
        Options_Canvas.SetActive(false);
    }

    public void ShowCredits()
    {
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
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #elif UNITY_WEBGL 
        Application.OpenURL(Application.absoluteURL);
        #else
        Application.Quit();
        #endif
    }
}
