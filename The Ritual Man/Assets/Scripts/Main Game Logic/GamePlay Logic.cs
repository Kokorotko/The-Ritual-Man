using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GamePlayLogic : MonoBehaviour
{    

    bool tutorial = false;

    #region State Variables
    int gold;
    int maxBloodValue = 1000; //standard no upgrade
    int currentBloodValue;
    int currentDay;
    int currentHealthValue;
    int maxHealthValue;
    int healingValueAtNight;
    bool gameOver = false;

    int sacrificeDamage;
    float sacrificeMultiplier;
    bool specialSacrificeAvailable;

    public UIManager UIManager;
    public SoundEffectMananger soundEffectMananger;

    int Gold { 
        get { return gold; } 
        set 
        {
            if (value < 0) value = 0;
            gold = value; 
            UIManager.UpdateGoldValue(gold); 
        }
    }

    int MaxBloodValue { 
        get { return maxBloodValue; } 
        set 
        {
            if (value < 0) return;
            maxBloodValue = value; 
            UIManager.UpdateBloodValue(CurrentBloodValue, maxBloodValue); 
        }
    }

    int CurrentBloodValue { 
        get { return currentBloodValue; } 
        set 
        {
            if (value < 0) value = 0;
            if (value > MaxBloodValue) value = MaxBloodValue;
            currentBloodValue = value; 
            UIManager.UpdateBloodValue(currentBloodValue, MaxBloodValue); 
        }
    }

    int CurrentDay { 
        get { return currentDay; } 
        set 
        { 
            currentDay = value; 
            UIManager.UpdateDay(currentDay); 
        }
    }

    int CurrentHealthValue { 
        get { return currentHealthValue; } 
        set 
        {
            if (value <= 0)
            {
                value = 0;
                UIManager.UpdateHealth(currentHealthValue, MaxHealthValue);
                gameOver = true;
                UIManager.GameOver();
            }
            if (value > MaxHealthValue) value = MaxHealthValue;
            currentHealthValue = value; 
            UIManager.UpdateHealth(currentHealthValue, MaxHealthValue); 
        }
    }

    int MaxHealthValue { 
        get { return maxHealthValue; } 
        set 
        { 
            maxHealthValue = value; 
            UIManager.UpdateHealth(CurrentHealthValue, maxHealthValue); 
        }
    }

    int HealingValueAtNight { 
        get { return healingValueAtNight; } 
        set 
        { 
            if (value < 0) value = 0;
            if (value > MaxHealthValue) value = MaxHealthValue;
            healingValueAtNight = value; 
        }
    }

    #endregion

    private void Start()
    {
        gameOver = false;
        soundEffectMananger = GameObject.Find("AudioManager").GetComponent<SoundEffectMananger>();
        if (soundEffectMananger == null)
        {
            Debug.LogError("SFX Manager could not be found in the scene.");
            return;
        }
        LoadSavedGame();
    }

    private void Update()
    {
        if (gameOver) return;
    }

    /// <summary>
    /// If theres no saved game, inicialize normal gaying
    /// </summary>
    void LoadSavedGame()
    {
        UIManager.BookSetup();
        UIManager.UpdateBloodValue(PlayerPrefs.GetInt("CurrentBloodValue", 0), PlayerPrefs.GetInt("MaxBloodValue", 1000));
        UIManager.UpdateGoldValue(PlayerPrefs.GetInt("Gold", 50));
        UIManager.UpdateHealth(PlayerPrefs.GetInt("CurrentHealth", MaxHealthValue), PlayerPrefs.GetInt("MaxHealth", MaxHealthValue));
        UIManager.UpdateDay(PlayerPrefs.GetInt("Day", 1));
        if (!PlayerPrefs.HasKey("SavedGame")) tutorial = true;
    }

    public void Sacrifice()
    {
       
        if (specialSacrificeAvailable) //Sacrifices most health possible without dying or to fill up the cauldron
        {
            int numberToSacrifice = (int)Mathf.Max((MaxBloodValue - currentBloodValue) * sacrificeMultiplier, MaxHealthValue - currentHealthValue - 1);
            currentBloodValue += (int)(numberToSacrifice * sacrificeMultiplier);
            currentHealthValue -= numberToSacrifice;
            return;
        }
        //Normal sacrifice
        currentBloodValue += (int)(sacrificeDamage * sacrificeMultiplier);
        currentHealthValue -= sacrificeDamage;
    }

    IEnumerator Tutorial()
    {
        UIManager.HumanWalk(true);
        yield return new WaitForSeconds(1f);

    }

}
