using System;
using UnityEngine;

public static class InventoryManager
{
   public static void AddItemToInventory(SingleItem item)
    {
        PlayerPrefs.SetInt(item.name, PlayerPrefs.GetInt(item.name, 0) + 1);
    }

    public static bool CheckIfItemInInventory(ItemRequirements item)
    {
        return PlayerPrefs.GetInt(item.item.name, 0) >= item.amount;
    }

    public static void RemoveItemFromInventory(ItemRequirements item)
    {
        int remaining = Mathf.Max(0, PlayerPrefs.GetInt(item.item.name, 0) - item.amount);
        if (remaining == 0) PlayerPrefs.DeleteKey(item.item.name);
        else PlayerPrefs.SetInt(item.item.name, remaining);
    }

    public static string ReadInventory()
    {
        SingleItem[] all = Items.allItems;
        string temp = "";
        foreach (SingleItem item in all)
        {
            if (!item.isComponent) continue;
            if (item.name == "Small health potion" || item.name == "Medium health potion" || item.name == "Holy Water") continue;
            int count = PlayerPrefs.GetInt(item.name, 0);
            if (count == 0) continue;
            temp += item.name + " " + count.ToString() + "x" + Environment.NewLine;
        }       
        return temp;
    }

    public static string ReadInventoryPassiveItems()
    {
        SingleItem[] all = Items.allItems;
        string temp = "";
        foreach (SingleItem item in all)
        {
            if (item.isComponent) continue;
            if (item.name == "Small health potion" || item.name == "Medium health potion" || item.name == "Holy Water") continue;
            int count = PlayerPrefs.GetInt(item.name, 0);
            if (count == 0) continue;
            temp += item.name + Environment.NewLine;
        }
        return temp;
    }
}
