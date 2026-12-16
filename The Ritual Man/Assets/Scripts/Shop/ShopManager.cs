using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static UnityEditor.Progress;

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

    bool typeWriterWriting = false;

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

    public void SaveDayButton()
    {
        StartCoroutine(SaveDay());
    }

    IEnumerator SaveDay()
    {
        PlayerPrefs.SetInt("Day", DayValue++);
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
        PlayerPrefs.SetInt(item.name, PlayerPrefs.GetInt(item.name, 0) + 1);
        PlayerPrefs.Save();
        GoldValue -= item.price;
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
        if (DayValue == 1)
        {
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
        if (typeWriterWriting)
        {
            stopTypeWriter = true;
            yield return new WaitForSeconds(0.1f);
        }
        typeWriterWriting = true;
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
            yield return new WaitForSeconds(0.05f);
        }
        stopTypeWriter = false;
        soundEffectMananger.TextWritingSFX(false);
        typeWriterWriting=false;
    }

    public void TurnOffTextBox()
    {
        textBoxText.text = "";
        textBox.SetActive(false);
    }
}
