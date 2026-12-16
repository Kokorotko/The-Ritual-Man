using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.UIElements;
using static Unity.Collections.Unicode;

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
    int healthBonus;
    int goldEarned;
    int bloodShed;
    bool ritualManResponded;
    int aligment;
    bool gameOver = false;
    bool madeRitualForHuman = false;
    NameOfRitual lastMadeRitual;
    RitualTypeCurse lastMadeCurse;
    RitualTypeSins lastMadeSins;
    RitualTypeSmallCreature lastMadeSmallCreature;
    bool questActive = true;
    int act = 0;
    int questsDone = 0;
    public int bloodRitualBonus = 0;
    public const int dayLimit = 30;

    int sacrificeDamage = 10;
    float sacrificeMultiplier = 1;

    public UIManager UIManager;
    public SoundEffectMananger soundEffectMananger;
    public Quests quests;
    private SingleQuest currentQuest;
    private Coroutine questRoutine; // handle to the running quest/tutorial/refuse coroutine
    [SerializeField] GameObject declineButton;
    [SerializeField] GameObject endDayButton;
    [SerializeField] GameObject respondeButton;
    Coroutine typeWriter;

    public int Gold
    {
        get { return gold; }
        set
        {
            if (value < 0) value = 0;
            gold = value;
            UIManager.UpdateGoldValue(gold);
        }
    }

    public int Aligment
    {
        get { return aligment; }
        set { aligment = value; }
    }

    public int MaxBloodValue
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

    public int CurrentHealthValue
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
        respondeButton.SetActive(false);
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
        SingleQuest temp = quests.ReturnQuest(act, questsDone);
        if (temp == null)
        {
            EndDay();
            return;
        }
        questActive = true;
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
        CurrentHealthValue = PlayerPrefs.GetInt("CurrentHealthValue", MaxHealthValue) + healthBonus;

        bool routineStarted = false;
        if (!PlayerPrefs.HasKey("SavedGame"))
        {
            Debug.Log("Tutorial Time");
            questRoutine = StartCoroutine(Tutorial());
            routineStarted = true;
        }
        else if (act == 3 && !PlayerPrefs.HasKey("Tutorial02"))
        {
            PlayerPrefs.SetInt("Tutorial02", 1);
            questRoutine = StartCoroutine(Tutorial02());
            routineStarted = true;
        }
        questActive = routineStarted;
        UIManager.UpdateInventoryUI();
    }
    public bool Sacrifice()
    {
        if (stopSacrifice || gameOver) return false;
        int healthToSacrifice = sacrificeDamage;
        int blood = (int)(healthToSacrifice * 10 * sacrificeMultiplier);
        CurrentBloodValue += blood;
        bloodShed += blood;
        CurrentHealthValue -= healthToSacrifice;
        return true;
    }

    public void PayRitualCost(NameOfRitual ritualName)
    {
        SingleRitual ritual = Rituals.ReturnRitualByName(ritualName);
        CurrentBloodValue -= Mathf.Max(0, ritual.bloodRequirements - bloodRitualBonus);
        if (ritual.itemRequirements != null)
        {
            foreach (ItemRequirements requirement in ritual.itemRequirements)
            {
                InventoryManager.RemoveItemFromInventory(requirement);
            }
        }
        UIManager.UpdateInventoryUI();
    }

    public void MadeRitual(NameOfRitual ritualName)
    {
        soundEffectMananger.PlaySoundEffect(SoundEffectMananger.SoundEffect.MadeRitual, true);
        PayRitualCost(ritualName);
        switch (ritualName)
        {
            case NameOfRitual.TheConversionOfBindingRune:
                {
                    PlayerPrefs.SetInt("Small binding rune", PlayerPrefs.GetInt("Small binding rune", 0) + 1);
                    return;
                }
            case NameOfRitual.RitualOfMediumBinding:
                {
                    PlayerPrefs.SetInt("Medium binding rune", PlayerPrefs.GetInt("Medium binding rune", 0) + 1);
                    return;
                }
            case NameOfRitual.OpenTheGates:
                {
                    PlayerPrefs.SetInt("FinalRitual", 1);
                    EndDay();
                    return;
                }
            case NameOfRitual.SealTheForces:
                {
                    PlayerPrefs.SetInt("FinalRitual", 2);
                    EndDay();
                    return;
                }
        } 
       lastMadeRitual = ritualName;
        madeRitualForHuman = true;
    }

    public void MadeRitual(RitualTypeSmallCreature smallCreature)
    {
        soundEffectMananger.PlaySoundEffect(SoundEffectMananger.SoundEffect.MadeRitual, true);
        PayRitualCost(NameOfRitual.TheSummoningOfSmallCreature);
        lastMadeRitual = NameOfRitual.TheSummoningOfSmallCreature;
        lastMadeSmallCreature = smallCreature;
        madeRitualForHuman = true;
    }

    IEnumerator Tutorial()
    {
        declineButton.SetActive(false);
        yield return RunQuest(quests.ReturnQuest(0));
    }

    IEnumerator Tutorial02()
    {
        yield return RunQuest(quests.ReturnQuest(1));
    }

    void AddGold(int amount)
    {
        Gold += amount;
        goldEarned += Mathf.Max(0, amount);
    }

    void EndDay()
    {
        if (endDay) return;
        endDay = true;
        stopSacrifice = true;
        StopQuest();

        CurrentDay++;
        PlayerPrefs.SetInt("Day", CurrentDay);
        PlayerPrefs.SetInt("Gold", Gold);
        PlayerPrefs.SetInt("GoldTotal", PlayerPrefs.GetInt("GoldTotal", 0) + goldEarned);
        PlayerPrefs.SetInt("BloodShed", PlayerPrefs.GetInt("BloodShed", 0) + bloodShed);
        PlayerPrefs.SetInt("MaxBloodValue", MaxBloodValue);
        PlayerPrefs.SetInt("CurrentBloodValue", CurrentBloodValue);
        PlayerPrefs.SetInt("Aligment", Aligment);
        PlayerPrefs.SetInt("Act", act);
        CurrentHealthValue += MaxHealthValue/2; //heal 50hp every night
        PlayerPrefs.SetInt("CurrentHealthValue", CurrentHealthValue);
        PlayerPrefs.SetInt("SavedGame", 1);
        PlayerPrefs.Save();
        SceneManager.LoadScene(PlayerPrefs.HasKey("FinalRitual") || CurrentDay > dayLimit ? "Ending" : "Shop");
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
        if (PlayerPrefs.HasKey("Candelabra")) healthBonus += 10;
        if (PlayerPrefs.HasKey("Tainted Ring"))
        {
            healthBonus += 5;
            MaxHealthValue += 10;
        }
        if (PlayerPrefs.HasKey("Crystal Ball")) healthBonus += 10;
        if (PlayerPrefs.HasKey("Encouraging Blood"))
        {
            healthBonus += 5;
            MaxHealthValue += 10;
        }
        if (PlayerPrefs.HasKey("Strange stone tablet")) MaxHealthValue += 15;
        if (PlayerPrefs.HasKey("Nightmare Catcher")) healthBonus += 15;
        if (PlayerPrefs.HasKey("Liquid Heart")) MaxHealthValue += 50;
        if (PlayerPrefs.HasKey("Strange stone sphere")) MaxHealthValue += 25;
        if (PlayerPrefs.HasKey("Ritual Quill")) bloodRitualBonus += 150;
        if (PlayerPrefs.HasKey("Mask of Contempt")) MaxHealthValue += 25;
        if (PlayerPrefs.HasKey("Eye of Interites"))
        {
            MaxHealthValue += 15;
            healthBonus += 10;
            bloodRitualBonus += 150; 
        }
        if (PlayerPrefs.HasKey("Animal Skull"))
        {
            MaxHealthValue -= 10;
            healthBonus += 15;
        }
        if (PlayerPrefs.HasKey("Fanged Skull"))
        {
            MaxHealthValue -= 20;
            healthBonus += 20;
        }
        if (PlayerPrefs.HasKey("Tainted Chalice"))
        {
            MaxHealthValue += 15;
            healthBonus += 5;
        }
    }

    public void RitualManButton()
    {
        respondeButton.SetActive(false);
        ritualManResponded = true;
    }

    private IEnumerator RitualMan()
    {
        for (int line = 0; line <= 17; line++)
        {
            ritualManResponded = false;
            yield return RitualManLine(line);
            yield return new WaitUntil(() => ritualManResponded);
        }
        PlayerPrefs.SetInt("RitualMan", 1);
    }

    private IEnumerator RitualManLine(int line)
    {
        switch (line)
        {
            case 0:
                {
                    yield return UIManager.TypeWriter("Hello, Ritual Man. I am going into battle and I want your strongest ritual.");
                    respondeButton.SetActive(true);
                    break;
                }
            case 1:
                {
                    yield return UIManager.TypeWriter("You: My rituals are too strong for you, traveler.");
                    respondeButton.SetActive(true);
                    break;
                }
            case 2:
                {
                    yield return UIManager.TypeWriter("Ritual Man, I tell you I am going into battle, and I want only your strongest rituals.");
                    respondeButton.SetActive(true);
                    break;
                }
            case 3:
                {
                    yield return UIManager.TypeWriter("You: My rituals would kill you, traveler. You cannot handle my rituals.");
                    respondeButton.SetActive(true);
                    break;
                }
            case 4:
                {
                    yield return UIManager.TypeWriter("Ritual Man, enough of these games. I'm going into battle and I need your strongest rituals.");
                    respondeButton.SetActive(true);
                    break;
                }
            case 5:
                {
                    yield return UIManager.TypeWriter("You: My strongest rituals would kill you, traveler. You can't handle my strongest rituals. You'd better go to a mage that performs weaker rituals.");
                    respondeButton.SetActive(true);
                    break;
                }
            case 6:
                {
                    yield return UIManager.TypeWriter("Ritual Man, I'm telling you right now; I'm going into battle and I need only your strongest rituals.");
                    respondeButton.SetActive(true);
                    break;
                }
            case 7:
                {
                    yield return UIManager.TypeWriter("You: You don't know what you ask, traveler. My strongest rituals will kill a dragon, let alone a man. You need a mage that performs weaker rituals, because my rituals are too strong.");
                    respondeButton.SetActive(true);
                    break;
                }
            case 8:
                {
                    yield return UIManager.TypeWriter("Ritual Man, I'm telling you I need your strongest rituals. I'm going into battle! I'm going to battle and I need your strongest rituals!");
                    respondeButton.SetActive(true);
                    break;
                }
            case 9:
                {
                    yield return UIManager.TypeWriter("You: You can't handle my strongest rituals! No one can! My strongest rituals aren't fit for a beast let alone a man.");
                    respondeButton.SetActive(true);
                    break;
                }
            case 10:
                {
                    yield return UIManager.TypeWriter("Ritual Man, what do I have to tell you to get you to perform your rituals? Why won't you trust me with your strongest rituals, Ritual Man? I need them if I'm to be successful in the battle!");
                    respondeButton.SetActive(true);
                    break;
                }
            case 11:
                {
                    yield return UIManager.TypeWriter("You: I can't perform my strongest rituals for you, because my strongest rituals are only for the strongest beings and you are of the weakest.");
                    respondeButton.SetActive(true);
                    break;
                }
            case 12:
                {
                    yield return UIManager.TypeWriter("Well then that's it, Ritual Man. I'll go elsewhere. I'll go elsewhere for the rituals.");
                    respondeButton.SetActive(true);
                    break;
                }
            case 13:
                {
                    yield return UIManager.TypeWriter("You: That's what you'd better do.");
                    respondeButton.SetActive(true);
                    break;
                }
            case 14:
                {
                    yield return UIManager.TypeWriter("I'll go elsewhere for the rituals and I'll never come back!");
                    respondeButton.SetActive(true);
                    break;
                }
            case 15:
                {
                    yield return UIManager.TypeWriter("You: Good. You're not welcome here! My rituals are only for the strongest and you clearly are not of the strongest, you're clearly of the weakest!");
                    respondeButton.SetActive(true);
                    break;
                }
            case 16:
                {
                    yield return UIManager.TypeWriter("You've had your say, Ritual Man, but I'll have mine... You're a rascal! You're a rascal with no respect for knights. No respect for anything... Except your rituals!");
                    respondeButton.SetActive(true);
                    break;
                }
            case 17:
                {
                    yield return UIManager.TypeWriter("You: Why respect knights... when my rituals can do anything that you can.");
                    respondeButton.SetActive(true);
                    break;
                }
        }
    }

    IEnumerator RunQuest(SingleQuest quest)
    {
        questActive = true;
        currentQuest = quest;
        UIManager.HumanWalk(true);
        yield return new WaitForSeconds(1.0f);
        if (act >= 2 && !PlayerPrefs.HasKey("RitualMan") && Random.Range(0,25) == 0) //Random chance to find this mf
        {
            yield return RitualMan();
        }

        yield return UIManager.TypeWriter(quest.ReturnQuestDescription());
        if (act != 0) declineButton.SetActive(true); //tutorial
        bool special = false;
        bool finished = false;
        while (!finished)
        {
            madeRitualForHuman = false;
            yield return new WaitUntil(() => madeRitualForHuman);

            if (System.Array.IndexOf(quest.ReturnNameOfRitual(), lastMadeRitual) >= 0)
            {
                switch(lastMadeRitual)
                {
                    case NameOfRitual.TheSummoningOfSmallCreature:
                        {
                            if (lastMadeSmallCreature == RitualTypeSmallCreature.DepressedBird) //secret
                            {
                                special = true;
                            }
                            break;
                        }
                }
                finished = true;
            }
            else
            {
                //reakce na spatny ritual
                yield return UIManager.TypeWriter(quest.ReturnQuestFailed());
            }
        }
        if (act == 0) act++; //GetOutOfTutorial
        declineButton.SetActive(false); //tutorial
        if (special)
        {
            yield return UIManager.TypeWriter(quest.ReturnTextQuestSpecial());
            AddGold(quest.ReturnReward() + quest.ReturnBonusReward());
            Aligment += quest.ReturnAlignmentBonus() + quest.ReturnAlignmentSpecialBonus();
        }
        else
        {
            yield return UIManager.TypeWriter(quest.ReturnTextQuestCompleted());
            AddGold(quest.ReturnReward());
            Aligment += quest.ReturnAlignmentBonus();
        }        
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