using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GamePlayLogic : MonoBehaviour
{    

    #region State Variables
    int gold;
    int maxBloodValue = 1000; //standard no upgrade
    int currentBloodValue;
    int currentDay;
    int currentHealthValue = 100;
    int maxHealthValue = 100;
    int healingValueAtNight;
    int aligment;
    bool gameOver = false;
    bool madeRitualForHuman = false;
    NameOfRitual lastMadeRitual;

    int sacrificeDamage = 10;
    float sacrificeMultiplier = 1;
    bool specialSacrificeAvailable;

    public UIManager UIManager;
    public SoundEffectMananger soundEffectMananger;
    public Quests quests;
    private SingleQuest currentQuest;

    int Gold { 
        get { return gold; } 
        set 
        {
            if (value < 0) value = 0;
            gold = value; 
            UIManager.UpdateGoldValue(gold); 
        }
    }

    int Aligment
    {
        get { return aligment; }
        set { aligment = value; }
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
            Debug.Log("Current HP: " + currentHealthValue);
        }
    }

    int MaxHealthValue { 
        get { return maxHealthValue; } 
        set 
        {
            Debug.Log("MaxHP: " + value);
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
        //if no predmet or bonus HP
        maxHealthValue = 100;
        UIManager.BookSetup();
        UIManager.UpdateBloodValue(PlayerPrefs.GetInt("CurrentBloodValue", 0), PlayerPrefs.GetInt("MaxBloodValue", 1000));
        UIManager.UpdateGoldValue(PlayerPrefs.GetInt("Gold", 50));
        UIManager.UpdateHealth(PlayerPrefs.GetInt("CurrentHealth", MaxHealthValue), PlayerPrefs.GetInt("MaxHealth", MaxHealthValue));
        UIManager.UpdateDay(PlayerPrefs.GetInt("Day", 1));
        Aligment = PlayerPrefs.GetInt("Aligment", 0);
        if (!PlayerPrefs.HasKey("SavedGame"))
        {
            Debug.Log("Tutorial Time");
            StartCoroutine(Tutorial());
        }
    }

    public void Sacrifice()
    {
        if (specialSacrificeAvailable) //Sacrifices most health possible without dying or to fill up the cauldron
        {
            int numberToSacrifice = (int)Mathf.Max((MaxBloodValue - currentBloodValue) * 10 * sacrificeMultiplier, MaxHealthValue - currentHealthValue - 1);
            CurrentBloodValue += (int)(numberToSacrifice * 10 * sacrificeMultiplier);
            CurrentHealthValue -= numberToSacrifice;
            return;
        }
        //Normal sacrifice
        CurrentBloodValue += (int)(sacrificeDamage * 10 * sacrificeMultiplier);
        CurrentHealthValue -= sacrificeDamage;
    }

    public void MadeRitual()
    {
        lastMadeRitual = NameOfRitual.RitualOfSpring;
        madeRitualForHuman = true;
    }

    IEnumerator Tutorial()
    {
        yield return RunQuest(quests.ReturnQuest(0));
    }

    IEnumerator RunQuest(SingleQuest quest)
    {
        currentQuest = quest;

        UIManager.HumanWalk(true);
        yield return new WaitForSeconds(1.0f); 

        yield return UIManager.TypeWriter(quest.ReturnQuestDescription());

        while (true)
        {
            madeRitualForHuman = false; 
            yield return new WaitUntil(() => madeRitualForHuman);

            if (System.Array.IndexOf(quest.ReturnNameOfRitual(), lastMadeRitual) >= 0)
                break;

            //reakce na spatny ritual
            UIManager.TypeWriter("That is not what I asked for.");
        }

        yield return UIManager.TypeWriter(quest.ReturnTextQuestCompleted());
        Gold += quest.ReturnReward();
        Aligment += quest.ReturnAlingmentBonus();

        UIManager.HumanWalk(false);
        yield return new WaitForSeconds(1.0f);
    }

}
