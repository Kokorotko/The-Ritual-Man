using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class GamePlayLogic : MonoBehaviour
{

    #region State Variables
    const int QuestsPerDay = 5;

    int gold;
    int maxBloodValue = 1000; //standard no upgrade
    bool endDay = false;
    int currentBloodValue;
    int currentDay;
    int currentHealthValue = 100;
    int maxHealthValue = 100;
    bool stopSacrifice = false;
    int healingValueAtNight;
    int aligment;
    bool gameOver = false;
    bool madeRitualForHuman = false;
    NameOfRitual lastMadeRitual;
    bool questActive = true;
    int act = 0;
    int questsDone = 0;
    public int bloodRitualBonus = 0;

    int sacrificeDamage = 10;
    float sacrificeMultiplier = 1;
    bool specialSacrificeAvailable;

    public UIManager UIManager;
    public SoundEffectMananger soundEffectMananger;
    public Quests quests;
    private SingleQuest currentQuest;
    private Coroutine questRoutine; // handle to the running quest/tutorial/refuse coroutine
    [SerializeField] GameObject declineButton;
    [SerializeField] GameObject endDayButton;
    Coroutine typeWriter;

    int Gold
    {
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

    int MaxBloodValue
    {
        get { return maxBloodValue; }
        set
        {
            if (value < 0) return;
            maxBloodValue = value;
            UIManager.UpdateBloodValue(CurrentBloodValue, maxBloodValue);
        }
    }

    public int CurrentBloodValue
    {
        get { return currentBloodValue; }
        set
        {
            if (value < 0) value = 0;
            if (value > MaxBloodValue) value = MaxBloodValue;
            currentBloodValue = value;
            UIManager.UpdateBloodValue(currentBloodValue, MaxBloodValue);
        }
    }

    int CurrentDay
    {
        get { return currentDay; }
        set
        {
            currentDay = value;
            UIManager.UpdateDay(currentDay);
        }
    }

    int CurrentHealthValue
    {
        get { return currentHealthValue; }
        set
        {
            value = Mathf.Clamp(value, 0, MaxHealthValue);
            currentHealthValue = value;
            UIManager.UpdateHealth(currentHealthValue, MaxHealthValue);

            if (value == 0 && !gameOver)
            {
                gameOver = true;
                UIManager.GameOver();
            }
        }
    }

    public bool StopSacrifice
    {
        get { return stopSacrifice; }
        set { stopSacrifice = value; }
    }

    int MaxHealthValue
    {
        get { return maxHealthValue; }
        set
        {
            Debug.Log("MaxHP: " + value);
            maxHealthValue = value;
            UIManager.UpdateHealth(CurrentHealthValue, maxHealthValue);
        }
    }

    int HealingValueAtNight
    {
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
        declineButton.SetActive(false);
        GameObject audioObject = GameObject.Find("AudioManager");
        if (audioObject != null) audioObject.TryGetComponent(out soundEffectMananger);
        if (soundEffectMananger == null)
        {
            Debug.LogError("SFX Manager could not be found in the scene.");
        }
        LoadSavedGame();
    }

    private void Update()
    {
        if (endDay || gameOver || questActive) return;
        Debug.Log("Quests Done: " + questsDone);
        if (questsDone >= QuestsPerDay)
        {
            EndDay();
            return;
        }
        questActive = true;
        SingleQuest temp = quests.ReturnQuest(act, questsDone);
        if (temp == null) return;
        questRoutine = StartCoroutine(RunQuest(temp));
    }

    void StopQuest()
    {
        if (questRoutine != null) StopCoroutine(questRoutine);
        questRoutine = null;
    }

    public void PlayerEndDay()
    {
        endDayButton.SetActive(false);
        if (endDay) return;
        if (gameOver) return;
        EndDay();
    }

    public void RefuseQuest()
    {
        if (endDay || gameOver) return;

        StopQuest();
        declineButton.SetActive(false);
        questsDone++;
        questRoutine = StartCoroutine(RefuseRoutine());
    }

    IEnumerator RefuseRoutine()
    {
        yield return UIManager.TypeWriter("Awww man");
        UIManager.HumanWalk(false);
        yield return new WaitForSeconds(1.0f);
        UIManager.TurnOffTextBox();
        questActive = false;
    }

    public void CompleteQuestCheat()
    {
        if (currentQuest != null)
        {
            var rituals = currentQuest.ReturnNameOfRitual();
            if (rituals != null && rituals.Length > 0) lastMadeRitual = rituals[0];
        }
        madeRitualForHuman = true;
    }

    /// <summary>
    /// Loads saved state from PlayerPrefs. If there is no saved game, starts the tutorial.
    /// </summary>
    void LoadSavedGame()
    {
        //if no predmet or bonus HP
        maxHealthValue = 100;
        UIManager.BookSetup();
        act = PlayerPrefs.GetInt("Act", 0);
        quests.QuestSetUp(act);
        Aligment = PlayerPrefs.GetInt("Aligment", 0);
        MaxBloodValue = PlayerPrefs.GetInt("MaxBloodValue", 1000);
        CurrentBloodValue = PlayerPrefs.GetInt("CurrentBloodValue", 0);
        Gold = PlayerPrefs.GetInt("Gold", 50);
        CurrentDay = PlayerPrefs.GetInt("Day", 1);
        LoadItems(); // sets MaxHealthValue
        CurrentHealthValue = PlayerPrefs.GetInt("CurrentHealthValue", MaxHealthValue);

        if (!PlayerPrefs.HasKey("SavedGame"))
        {
            Debug.Log("Tutorial Time");
            questRoutine = StartCoroutine(Tutorial());
        }
        else
        {
            questActive = false;
        }
        UIManager.UpdateInventoryUI();
    }
    public void Sacrifice()
    {
        if (stopSacrifice || gameOver) return;
        int healthToSacrifice = sacrificeDamage;
        CurrentBloodValue += (int)(healthToSacrifice * 10 * sacrificeMultiplier);
        CurrentHealthValue -= healthToSacrifice;
    }

    public void MadeRitual(NameOfRitual ritualName)
    {
        CurrentBloodValue -= Rituals.ReturnRitualByName(ritualName).bloodRequirements - bloodRitualBonus;        
        UIManager.UpdateInventoryUI();
        if (ritualName == NameOfRitual.TheConversionOfBindingRune) //Not quest ritual
        {
            return;
        }
        lastMadeRitual = ritualName;
        madeRitualForHuman = true;
    }

    IEnumerator Tutorial()
    {
        declineButton.SetActive(false);
        yield return RunQuest(quests.ReturnQuest(0));
    }

    void EndDay()
    {
        endDay = true;
        stopSacrifice = true;
        StopQuest();

        CurrentDay++;
        PlayerPrefs.SetInt("Day", CurrentDay);
        PlayerPrefs.SetInt("Gold", Gold);
        PlayerPrefs.SetInt("MaxBloodValue", MaxBloodValue);
        PlayerPrefs.SetInt("CurrentBloodValue", CurrentBloodValue);
        PlayerPrefs.SetInt("Aligment", Aligment);
        PlayerPrefs.SetInt("Act", act);
        PlayerPrefs.SetInt("CurrentHealthValue", CurrentHealthValue);
        CurrentHealthValue += MaxHealthValue/2; //heal 50hp every night
        PlayerPrefs.SetInt("SavedGame", 1);
        PlayerPrefs.Save();
        SceneManager.LoadScene("Shop");
    }

    void LoadItems()
    {
        if (PlayerPrefs.HasKey("Small Cauldron")) MaxBloodValue = 2000;
        if (PlayerPrefs.HasKey("Medium Cauldron")) MaxBloodValue = 3000;
        if (PlayerPrefs.HasKey("Large Cauldron")) MaxBloodValue = 4000;
        if (PlayerPrefs.HasKey("Ornate Cauldron")) MaxBloodValue = 5000;
        if (PlayerPrefs.HasKey("Curved Dagger")) sacrificeMultiplier = 1.5f;
        if (PlayerPrefs.HasKey("Sacrificial Dagger")) sacrificeMultiplier = 2f;
        if (PlayerPrefs.HasKey("Bestowed Dagger")) sacrificeMultiplier = 2.5f;
        if (PlayerPrefs.HasKey("Candelabra")) CurrentHealthValue += 10;
        if (PlayerPrefs.HasKey("Tainted Ring"))
        {
            CurrentHealthValue += 5;
            MaxHealthValue += 10;
        }
        if (PlayerPrefs.HasKey("Crystal Ball")) CurrentHealthValue += 10;
        if (PlayerPrefs.HasKey("Encouraging Blood"))
        {
            CurrentHealthValue += 5;
            MaxHealthValue += 10;
        }
        if (PlayerPrefs.HasKey("Strange stone tablet")) MaxHealthValue += 15;
        if (PlayerPrefs.HasKey("Nightmare Catcher")) CurrentHealthValue += 15;
        if (PlayerPrefs.HasKey("Liquid Heart")) MaxHealthValue += 50;
        if (PlayerPrefs.HasKey("Strange stone sphere")) MaxHealthValue += 25;
        if (PlayerPrefs.HasKey("Ritual Quill")) bloodRitualBonus += 150;
        if (PlayerPrefs.HasKey("Mask of Contempt")) MaxHealthValue += 25;
        if (PlayerPrefs.HasKey("Eye of Interites"))
        {
            MaxHealthValue += 15;
            CurrentHealthValue += 10;
            bloodRitualBonus += 150; 
        }
        if (PlayerPrefs.HasKey("Animal Skull"))
        {
            MaxHealthValue -= 10;
            CurrentHealthValue += 15;
        }
        if (PlayerPrefs.HasKey("Fanged Skull"))
        {
            MaxHealthValue -= 20;
            CurrentHealthValue += 20;
        }
        if (PlayerPrefs.HasKey("Tainted Chalice"))
        {
            MaxHealthValue += 15;
            CurrentHealthValue += 5;
        }
        if (PlayerPrefs.HasKey("Holy Water"))
        {
            MaxHealthValue += 40;
            Aligment += 5;
        }
    }

    IEnumerator RunQuest(SingleQuest quest)
    {
        questActive = true;
        currentQuest = quest;

        UIManager.HumanWalk(true);
        yield return new WaitForSeconds(1.0f);

        yield return UIManager.TypeWriter(quest.ReturnQuestDescription());
        if (act != 0) declineButton.SetActive(true); //tutorial
        while (true)
        {
            madeRitualForHuman = false;
            yield return new WaitUntil(() => madeRitualForHuman);

            if (System.Array.IndexOf(quest.ReturnNameOfRitual(), lastMadeRitual) >= 0)
                break;

            //reakce na spatny ritual
            yield return UIManager.TypeWriter("That is not what I asked for.");
        }
        if (act == 0) act++;
        declineButton.SetActive(false); //tutorial
        yield return UIManager.TypeWriter(quest.ReturnTextQuestCompleted());
        Gold += quest.ReturnReward();
        Aligment += quest.ReturnAlignmentBonus();

        UIManager.HumanWalk(false);
        yield return new WaitForSeconds(1.0f);
        questsDone++;
        questActive = false;
    }

    public void SkipText()
    {
        UIManager.TypeWriterSkip();
    }

}