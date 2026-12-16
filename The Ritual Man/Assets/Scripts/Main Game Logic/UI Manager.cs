using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.UIElements;
using static SoundEffectMananger;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject FadeEffect;
    [SerializeField] private FadeEffect fadeEffect;
    [SerializeField] GameObject canvasUpper;
   [SerializeField] GameObject canvas;
   [SerializeField] GameObject playerHealth;
    [SerializeField] GameObject book;
    [SerializeField] GameObject BloodEffectCanvas;    

    [SerializeField]  GameObject[] potions; 

   [SerializeField] GameObject[] books;
    [SerializeField] Animator animator;
    [SerializeField] SoundEffectMananger soundEffectMananger;
    [SerializeField] GameObject textBox;
    [SerializeField] TMP_Text textBoxText;
    [SerializeField] GameObject optionsMenu;

    [SerializeField] UnityEngine.UI.Slider healthSlider;

    [SerializeField] TMP_Text cauldronValue;
    [SerializeField] TMP_Text healthValue;
    [SerializeField] TMP_Text goldValue;
    [SerializeField] TMP_Text dayValue;
    [SerializeField] TMP_Text inventoryText;
    [SerializeField] TMP_Text inventoryPassive;

    GameObject audioSource;
    AudioSource audioClick;
    AudioSource audioOpenBook;
    AudioSource audioCustomerCame;
    AudioSource audioCloseBook;
    AudioSource audioSelfSacrifice;
    AudioSource audioGold;
    bool stopTypeWriter = false;

    string typeWriterText;


    private void Awake()
    {
        FadeEffect.SetActive(true);
        foreach (UnityEngine.UI.Button button in FindObjectsByType<UnityEngine.UI.Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            Canvas buttonCanvas = button.GetComponentInParent<Canvas>(true);
            if (buttonCanvas != null && buttonCanvas.GetComponent<GraphicRaycaster>() == null)
            {
                buttonCanvas.gameObject.AddComponent<GraphicRaycaster>();
            }
        }
    }
    void Start()
    {
        textBox.SetActive(false);
        BloodEffectCanvas.SetActive(false);
        BookSetup();
        PotionsUpdate();
        fadeEffect.FadeOut(1f);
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

    public void ShowBook()
    {
        book.SetActive(true);
    }

    public void CloseBook()
    {
        book.SetActive(false);
    }

    public void BookSetup()
    {
        foreach(var temp in books) //reset
        {
            temp.SetActive(false);
        }
        books[0].SetActive(true);
        if (PlayerPrefs.HasKey("Of Beginnings and Ends")) books[1].SetActive(true); //book 2
        if (PlayerPrefs.HasKey("Book3")) books[2].SetActive(true);
        if (PlayerPrefs.HasKey("Book4")) books[3].SetActive(true);
        if (PlayerPrefs.HasKey("Book5")) books[4].SetActive(true);
    }

    public void UpdateInventoryUI()
    {
        inventoryText.text = InventoryManager.ReadInventory();
        inventoryPassive.text = InventoryManager.ReadInventoryPassiveItems();
    }

    public void GameOver()
    {
        StartCoroutine(HeadingToGameOver());
    }

    private IEnumerator HeadingToGameOver()
    {
        fadeEffect.FadeIn(1f);
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene("Game Over");
    }

    public IEnumerator TypeWriter(string text)
    {
        typeWriterText = text;
        stopTypeWriter = false;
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
    }

    public void TurnOffTextBox()
    {
        textBoxText.text = "";
        textBox.SetActive(false);
    }

    public void PotionsUpdate()
    {
        //holyWater
        int temp = PlayerPrefs.GetInt("Holy Water", 0);
        if (temp > 0)
        {
            potions[2].SetActive(true);
            potions[2].GetComponentInChildren<TMP_Text>().text = temp.ToString();
        }
        else
        {
            potions[2].SetActive(false);
        }

        //small
        temp = PlayerPrefs.GetInt("Small health potion", 0);
        if (temp > 0)
        {
            potions[0].SetActive(true);
            potions[0].GetComponentInChildren<TMP_Text>().text = temp.ToString();
        }
        else
        {
            potions[0].SetActive(false);
        }

        //medium
        temp = PlayerPrefs.GetInt("Medium health potion", 0);
        if (temp > 0)
        {
            potions[1].SetActive(true);
            potions[1].GetComponentInChildren<TMP_Text>().text = temp.ToString();
        }
        else
        {
            potions[1].SetActive(false);
        }
    }
}
