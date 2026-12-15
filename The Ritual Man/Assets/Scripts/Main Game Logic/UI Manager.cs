using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static SoundEffectMananger;

public class UIManager : MonoBehaviour
{
   [SerializeField] GameObject canvasUpper;
   [SerializeField] GameObject canvas;
   [SerializeField] GameObject playerHealth;
    GameObject book01;
    GameObject book02;
    GameObject book03;
    GameObject book04;
    GameObject book05;

    [SerializeField] Button[] bookButton;
    [SerializeField] Animator animator;
    [SerializeField] SoundEffectMananger soundEffectMananger;
    [SerializeField] GameObject textBox;
    [SerializeField] TMP_Text textBoxText;
    [SerializeField] GameObject optionsMenu;

    [SerializeField] Slider healthSlider;

    [SerializeField] TMP_Text cauldronValue;
    [SerializeField] TMP_Text healthValue;
    [SerializeField] TMP_Text goldValue;
    [SerializeField] TMP_Text dayValue;

    GameObject audioSource;
    AudioSource audioClick;
    AudioSource audioOpenBook;
    AudioSource audioCustomerCame;
    AudioSource audioCloseBook;
    AudioSource audioSelfSacrifice;
    AudioSource audioGold;
    bool stopTypeWriter = false;

    string typeWriterText;

    void Start()
    {
        textBox.SetActive(false);
        BookSetup();
    }

    public void TypeWriterSkip()
    {
        stopTypeWriter = true;
        textBoxText.text = typeWriterText;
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
    public IEnumerator TypeWriter(string text)
    {
        typeWriterText = text;
        textBoxText.text = "";
        textBox.SetActive(true);        
        soundEffectMananger.TextWritingSFX(true);
        foreach (char c in text)
        {
            if (stopTypeWriter)
            {                
                break;
            }
            textBoxText.text += c;
            yield return new WaitForSeconds(0.07f);
        }
        stopTypeWriter = false;
        soundEffectMananger.TextWritingSFX(false);
        yield return new WaitForSeconds(1f);
    }

    public void TurnOffTextBox()
    {
        textBoxText.text = "";
        textBox.SetActive(false);
    }
}
