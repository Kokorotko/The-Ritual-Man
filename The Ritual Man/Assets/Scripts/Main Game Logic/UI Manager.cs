using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    GameObject gameView;
    GameObject shopView;
    GameObject canvasUpper;
    GameObject canvas;
    GameObject playerHealth;
    GameObject book01;
    GameObject book02;
    GameObject menu;

    Slider healthSlider;

    TMP_Text cauldronValue;
    TMP_Text healthValue;    
    TMP_Text goldValue;
    TMP_Text dayValue;


    GameObject audioSource;
    AudioSource audioClick;
    AudioSource audioOpenBook;
    AudioSource audioCustomerCame;
    AudioSource audioCloseBook;
    AudioSource audioSelfSacrifice;
    AudioSource audioGold;

    void Start()
    {
        canvas = GameObject.Find("Canvas");
        canvasUpper = GameObject.Find("Canvas (Upper)");
        menu = GameObject.Find("Menu");
        if (canvas == null)
        {
            Debug.LogError("Canvas could not be found in the scene.");
            return;
        }
        if (canvasUpper == null)
        {
            Debug.LogError("Canvas (Upper) could not be found in the scene.");
            return;
        }
        if (menu == null)
        {
            Debug.LogError("Menu could not be found in the scene.");
            return;
        }
        gameView = canvas.transform.Find("Game View").gameObject;
        if (gameView == null)
        {
            Debug.LogError("Game View could not be found in the scene.");
            return;
        }
        shopView = canvas.transform.Find("Shop View").gameObject;
        if (shopView == null)
        {
            Debug.LogError("Shop View could not be found in the scene.");
            return;
        }
        cauldronValue = canvasUpper.transform.Find("Blood Value").GetComponent<TMP_Text>();
        if (cauldronValue == null)
        {
            Debug.LogError("Cauldron value text could not be found in the scene.");
            return;
        }
        playerHealth = canvas.transform.Find("Health").GetComponent<GameObject>();
        if (playerHealth == null)
        {
            Debug.LogError("Player health object could not be found in the scene.");
            return;
        }
        healthSlider = playerHealth.transform.Find("HealthSlider").GetComponent<Slider>();
        if (healthSlider == null)
        {
            Debug.LogError("Health Slider could not be found in the scene.");
            return;
        }
        healthValue = playerHealth.transform.Find("HP").GetComponent<TMP_Text>();
        if (healthValue == null)
        {
            Debug.LogError("Health value text could not be found in the scene.");
            return;
        }
        goldValue = canvas.transform.Find("Gold").GetComponent<TMP_Text>();
        if (goldValue == null)
        {
            Debug.LogError("Gold value text could not be found in the scene.");
            return;
        }
        dayValue = canvas.transform.Find("Day").GetComponent<TMP_Text>();
        if (dayValue == null)
        {
            Debug.LogError("Day value text could not be found in the scene.");
            return;
        }

        #region AudioSources
        audioSource = GameObject.Find("AudioSources");
        audioClick = audioSource.transform.Find("AudioClick").GetComponent<AudioSource>();
        audioOpenBook = audioSource.transform.Find("AudioOpenBook").GetComponent<AudioSource>();
        audioGold = audioSource.transform.Find("AudioGold").GetComponent<AudioSource>();
        audioCloseBook = audioSource.transform.Find("AudioCloseBook").GetComponent<AudioSource>();
        audioCustomerCame = audioSource.transform.Find("AudioCustomerCame").GetComponent<AudioSource>();
        audioSelfSacrifice = audioSource.transform.Find("AudioSelfSacrifice").GetComponent<AudioSource>();  
        #endregion
    }

    public void UpdateGoldValue(int gold)
    {
        goldValue.text = "Gold: " + gold.ToString();
    }

    public void UpdateBloodValue(int currentBlood, int maxBlood)
    {
        cauldronValue.text = currentBlood.ToString() + "ml / " + maxBlood.ToString() + "ml";
    }

    public void UpdateHealth(int currentHealth, int maxHealth)
    {
        healthValue.text = currentHealth.ToString() + "/" + maxHealth.ToString();
        healthSlider.value = (float)currentHealth / maxHealth;
    }

    public void UpdateDay(int day)
    {
        dayValue.text = "Day: " + day.ToString();
    }

    public void ChangeBackground(bool changeToShop)
    {
        if (changeToShop) //Show shop
        {
            shopView.SetActive(true);
            gameView.SetActive(false);
        }
        else //Show game
        {
            gameView.SetActive(true);
            shopView.SetActive(false);
        }
    }

    public void ShowBook(int numberOfBook)
    {
        if (numberOfBook == 1)
        {
            book01.SetActive(true);
            book02.SetActive(false);
        }
        else if (numberOfBook == 2)
        {
            book01.SetActive(false);
            book02.SetActive(true);
        }
    }

    public void CloseAllBooks()
    {
        book01.SetActive(false);
        book02.SetActive(false);
    }

    public void GameOver()
    {
        //
    }
}
