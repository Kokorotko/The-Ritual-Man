using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ShopManager : MonoBehaviour
{
    [SerializeField] GameObject textBox;
    [SerializeField] TMP_Text gold;
    [SerializeField] TMP_Text day;
    [SerializeField] TMP_Text textBoxText;
    [SerializeField] TMP_Text inventory;
    [SerializeField] TMP_Text inventoryPassive;
    [SerializeField] GameObject wares;
    [SerializeField] SoundEffectMananger soundEffectMananger;
    [SerializeField] FadeEffect fade;
    [SerializeField] GameObject emptyItemPrefab;

    List<SingleItem> items = new List<SingleItem>();    

    bool stopTypeWriter = false;
    string typeWriterText = "";

    int goldValue;
    int dayValue;

    int typeWriterId;
    bool leaving;

    public int GoldValue
    {
        get { return goldValue; }
        set
        {
            if (value < 0) goldValue = 0;
            else goldValue = value;
        }
    }

    public int DayValue
    {
        get { return dayValue; }
        set
        {
            if (value < 0) dayValue = 0;
            else dayValue = value;
        }
    }
    [SerializeField] Button returnButton;

    void Awake()
    {
        if (returnButton == null) return;
        Canvas returnCanvas = returnButton.GetComponent<Canvas>();
        if (returnCanvas != null && returnCanvas.GetComponent<GraphicRaycaster>() == null)
        {
            returnCanvas.gameObject.AddComponent<GraphicRaycaster>();
        }
    }

    public void SaveDayButton()
    {
        if (leaving) return;
        leaving = true;
        StartCoroutine(SaveDay());
    }

    IEnumerator SaveDay()
    {
        PlayerPrefs.SetInt("Day", DayValue);
        PlayerPrefs.SetInt("Gold", GoldValue);
        PlayerPrefs.Save();
        fade.FadeIn(1f);
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene("Main Game");
    }

    public void BuyButton(SingleItem item)
    {
        if (GoldValue < item.price) return;
        soundEffectMananger.PlaySoundEffect(SoundEffectMananger.SoundEffect.BuyItem, true);
        GoldValue -= item.price;
        PlayerPrefs.SetInt(item.name, PlayerPrefs.GetInt(item.name, 0) + 1);
        PlayerPrefs.SetInt("Gold", GoldValue);
        if (item.name == "Small Cauldron")
        {
            int temp = PlayerPrefs.GetInt("Act", 0);
            if (temp <= 1) PlayerPrefs.SetInt("Act", 2);
        }
        if (item.name == "Of Beginnings and Ends")
        {
            int temp = PlayerPrefs.GetInt("Act", 0);
            if (temp <= 2) PlayerPrefs.SetInt("Act", 3);
        }
        if (item.name == "Drop of Demonic Blood")
        {
            int temp = PlayerPrefs.GetInt("Act", 0);
            if (temp <= 3) PlayerPrefs.SetInt("Act", 4);
        }
        PlayerPrefs.Save();
        UpdateShopItems();
        UIUpdate();
        ShopKeeperTalk(true);
    }

    private void UpdateShopItems()
    {
        items.Clear();
        foreach (Transform child in wares.transform) Destroy(child.gameObject);

        int act = PlayerPrefs.GetInt("Act", 1);
        foreach (SingleItem item in Items.allItems)
        {
            if (item.shopAct > act) continue;
            if (item.price == 0) continue;
            if (!item.isComponent && CheckPassiveItemIfAlreadyOwned(item)) continue; // passive items: only once
            items.Add(item);
        }

        foreach (SingleItem item in items)
        {
            GameObject currentItem = Instantiate(emptyItemPrefab, wares.transform);
            currentItem.GetComponent<SingleShopItem>().SetUp(item, GoldValue);
        }
    }

    private bool CheckPassiveItemIfAlreadyOwned(SingleItem item)
    {
        return PlayerPrefs.HasKey(item.name);
    }

    private void Start()
    {
        fade.gameObject.SetActive(true);
        fade.FadeOut(1f);
        dayValue = PlayerPrefs.GetInt("Day", 0);
        goldValue = PlayerPrefs.GetInt("Gold", 0);
        UIUpdate();
        UpdateShopItems();
        ShopKeeperTalk(false);
    }

    private void UIUpdate()
    {
        day.text = "Day: " + DayValue.ToString();
        gold.text = "Gold:" + GoldValue.ToString();
        SingleItem[] allItems = Items.allItems;
        string inventoryText = "";
        string passiveInventoryText = "";
        foreach (SingleItem item in allItems)
        {
            int temp = PlayerPrefs.GetInt(item.name, 0);
            if (temp == 0) continue;
            if (item.isComponent)
            {
                inventoryText += item.name + " " + temp + "x" + Environment.NewLine;
            }
            else
            {
                passiveInventoryText += item.name + Environment.NewLine;
            }
        }
        inventory.text = inventoryText;
        inventoryPassive.text = passiveInventoryText;
    }

    private void ShopKeeperTalk(bool boughtItem)
    {
        if (boughtItem)
        {
            StartCoroutine(TypeWriter("Thank you for your purchase my mysterious friend."));
            return;
        }
        if (!PlayerPrefs.HasKey("ShopVisited"))
        {
            PlayerPrefs.SetInt("ShopVisited", 1);
            PlayerPrefs.Save();
            StartCoroutine(TypeWriter("Ahh welcome new face. My name is Morgreemer. Yes that is my actuall name. What brings you here? Choose what you want, no questions asked."));
            return;
        }
        StartCoroutine(TypeWriter("Welcome back."));
        return;
    }

    public void TypeWriterSkip()
    {
        stopTypeWriter = true;
        textBoxText.text = typeWriterText;
    }

    public IEnumerator TypeWriter(string text)
    {
        int id = ++typeWriterId;
        stopTypeWriter = false;
        typeWriterText = text;
        textBoxText.text = "";
        textBox.SetActive(true);
        soundEffectMananger.TextWritingSFX(true);
        foreach (char c in text)
        {
            if (stopTypeWriter || id != typeWriterId) break;
            textBoxText.text += c;
            yield return new WaitForSeconds(0.05f);
        }
        if (id != typeWriterId) yield break;
        stopTypeWriter = false;
        soundEffectMananger.TextWritingSFX(false);
    }

    public void TurnOffTextBox()
    {
        textBoxText.text = "";
        textBox.SetActive(false);
    }
}
