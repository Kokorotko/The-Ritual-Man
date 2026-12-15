using System;
using System.Collections;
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
    GameObject book03;
    GameObject book04;
    GameObject book05;

    [SerializeField] Button[] bookButton;
    [SerializeField] Animator animator;
    [SerializeField] SoundEffectMananger soundEffectMananger;
    GameObject menu;

    Slider healthSlider;

    TMP_Text cauldronValue;
    TMP_Text healthValue;    
    TMP_Text goldValue;
    TMP_Text dayValue;

    GameObject textBox;
    TMPro.TMP_Text textBoxText;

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
        textBox = canvasUpper.transform.Find("TextBox").gameObject;
        if (textBox == null)
        {
            Debug.LogError("Textbox could not be found in the scene.");
            return;
        }
        textBoxText = textBox.GetComponent<TMP_Text>();
        if (textBoxText == null)
        {
            Debug.LogError("Text could not be found in the TextBox.");
            return;
        }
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

        textBox.SetActive(false);
        BookSetup();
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

    public void HumanWalk(bool isWalkingIn)
    {
        if (isWalkingIn) StartCoroutine(HumanWalkIn());
        else StartCoroutine(HumanWalkOut());
    }

    IEnumerator  HumanWalkIn()
    {
        animator.SetTrigger("HumanWalkIn");
        soundEffectMananger.WalkSoundEffect(true);
        yield return new WaitForSeconds(1f);
        soundEffectMananger.WalkSoundEffect(false);
    }

    IEnumerator HumanWalkOut()
    {
        animator.SetTrigger("HumanWalkOut");
        soundEffectMananger.WalkSoundEffect(true);
        yield return new WaitForSeconds(1f);
        soundEffectMananger.WalkSoundEffect(false);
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
      switch(numberOfBook)
      {
        case 1:
            book01.SetActive(true);
            break;
        case 2:
            book02.SetActive(true);
            break;
        case 3:
            book03.SetActive(true);
            break;
        case 4:
            book04.SetActive(true);
            break;
        case 5:
            book05.SetActive(true);
            break;
        default:
            Debug.LogError("Invalid book number: " + numberOfBook);
            break;
        }
    }

    public void CloseAllBooks()
    {
        book01.SetActive(false);
        book02.SetActive(false);
        book03.SetActive(false);
        book04.SetActive(false);
        book05.SetActive(false);
    }

    public void BookSetup()
    {
        foreach(var temp in bookButton) //reset
        {
            temp.enabled = false;
        }
        if (PlayerPrefs.HasKey("Book1")) bookButton[0].enabled = true;
        if (PlayerPrefs.HasKey("Book2")) bookButton[1].enabled = true;
        if (PlayerPrefs.HasKey("Book3")) bookButton[2].enabled = true;
        if (PlayerPrefs.HasKey("Book4")) bookButton[3].enabled = true;
        if (PlayerPrefs.HasKey("Book5")) bookButton[4].enabled = true;
    }

    public void GameOver()
    {
        //
    }

    public void Book01Clicked()
    {
        ShowBook(1);
    }

    public void Book02Clicked()
    {
        ShowBook(2);
    }

    public void Book03Clicked()
    {
        throw new NotImplementedException();
    }

    public void Book04Clicked()
    {
        throw new NotImplementedException();
    }
    public void Book05Clicked()
    {
        throw new NotImplementedException();
    }

    public void TextBoxSay()
    {

    }
}
