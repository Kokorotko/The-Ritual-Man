using NUnit.Framework;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;

public class SingleQuest
{
    string questName;
    int questAct;
    string questDescription;
    NameOfRitual[] expectedRitual;
    int reward;
    int bonusReward;
    string textQuestCompleted;
    string textQuestSpecial;
    int alingmentBonus;

    public SingleQuest(string questName, int questAct, string questDescription, NameOfRitual[] expectedRitual, int reward, int bonusReward, string textQuestCompleted, string textQuestSpecial, int alingmentBonus)
    {
        this.questName = questName;
        this.questAct = questAct;
        this.questDescription = questDescription;
        this.expectedRitual = expectedRitual;
        this.reward = reward;
        this.bonusReward = bonusReward;
        this.textQuestCompleted = textQuestCompleted;
        this.textQuestSpecial = textQuestSpecial;
        this.alingmentBonus = alingmentBonus;
    }

    public string ReturnQuestName() {  return questName; }
    public string ReturnQuestDescription() { return questDescription; }
    public int ReturnQuestAct() { return questAct; }
    public NameOfRitual[] ReturnNameOfRitual() { return expectedRitual; }
    public int ReturnReward() { return reward; }
    public int ReturnBonusReward() { return bonusReward; }
    public string ReturnTextQuestCompleted() { return textQuestCompleted; }
    public string ReturnTextQuestSpecial() { return textQuestSpecial; }
    public int ReturnAlingmentBonus() { return alingmentBonus; }

};


public class Quests : MonoBehaviour
{
    SingleQuest lastQuest;

    SingleQuest tutorial;
    SingleQuest[] act1Quests;
    SingleQuest[] act2Quests;
    SingleQuest[] act3Quests;
    SingleQuest[] act4Quests;
    SingleQuest[] act5Quests;
    private void Awake()
    {
        tutorial = new SingleQuest
            (
                questName: "Tutorial",
                questAct: 0,
                questDescription: "Hello kind sir, could I please get a cuppa coffee for my morning shift in the coal mines? You are the coffee guy right? I have never seen this rolling shed before. You must be new. If that's the case then welcome to Barmongan.",
                expectedRitual: new NameOfRitual[] { NameOfRitual.TheRitualOfMorningCoffee },
                reward: 25,
                bonusReward: 0,
                textQuestCompleted: "I like your funny words magic man. Thank you for the coffee. Oh, if you do these funny magic things you might want to go look at my man shopkeeper the Morgreemer, he sells weird...stuff. Could be worth your time...Yes his name is Morgreemer. We don't know his actuall name so one drunk man gave him Morgreemer. He uses it too, so i guess he's fine with it. Good luck wizard man.",
                textQuestSpecial: "",
                alingmentBonus: 1
            );

        act1Quests = new SingleQuest[]
        {
            new SingleQuest(
                questName: "Adventurer",
                questAct: 1,
                questDescription: "I've come across this strange sword from my recent trip to the dungeon, though everyone advises me to get it assessed in case it's cursed or something... Mind helping?",
                expectedRitual: new NameOfRitual[] { NameOfRitual.DetectionOfCurse },
                reward: 50,
                bonusReward: 0,
                textQuestCompleted: "Oh...cursed? That's...yeah I'm gonna go bring this baby to the local Paladin. Thank you, here's your reward.",
                textQuestSpecial: "",
                alingmentBonus: 1
                )
        };
     }

    public SingleQuest ReturnQuest(int act)
    {
        switch (act)
        {
            case 0:
                {
                    if (tutorial == null)
                    {
                        Debug.Log("Cannot Load Tutorial Quest");
                        return null;
                    }
                    lastQuest = tutorial;
                    return tutorial;
                }
            case 1:
                {
                    int size = act1Quests.Length;
                    int rng = 0;
                    do
                    {
                        rng = RandomNumberGenerator.GetInt32(0, size);
                    } while (act1Quests[rng] != lastQuest);
                    return act1Quests[rng];
                }
            case 2:
                {
                    int size = act2Quests.Length;
                    int rng = 0;
                    do
                    {
                        rng = RandomNumberGenerator.GetInt32(0, size);
                    } while (act2Quests[rng] != lastQuest);
                    return act2Quests[rng];
                }
            case 3:
                {
                    int size = act3Quests.Length;
                    int rng = 0;
                    do
                    {
                        rng = RandomNumberGenerator.GetInt32(0, size);
                    } while (act3Quests[rng] != lastQuest);
                    return act3Quests[rng];
                }
            case 4:
                {
                    int size = act4Quests.Length;
                    int rng = 0;
                    do
                    {
                        rng = RandomNumberGenerator.GetInt32(0, size);
                    } while (act4Quests[rng] != lastQuest);
                    return act4Quests[rng];
                }
            case 5:
                {
                    int size = act5Quests.Length;
                    int rng = 0;
                    do
                    {
                        rng = RandomNumberGenerator.GetInt32(0, size);
                    } while (act5Quests[rng] != lastQuest);
                    return act5Quests[rng];
                }
            default:
                {
                    Debug.LogError("This act hasnt been implemented yet: " + act);
                    return null;
                }
        }
    }
}
