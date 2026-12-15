using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using Unity.VisualScripting;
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
    List<SingleQuest> allQuestPool = new List<SingleQuest>();
    SingleQuest tutorial;
    SingleQuest[] act1Quests;
    SingleQuest[] act2Quests;
    SingleQuest[] act3Quests;
    SingleQuest[] act4Quests;
    SingleQuest[] act5Quests;
    List<int> todaysQuestsIndexes;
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

    public void QuestSetUp(int act)
    {
        if (act >= 0) allQuestPool.AddRange(act1Quests); //always add this
        if (act >= 2) allQuestPool.AddRange(act2Quests);
        if (act >= 3) allQuestPool.AddRange(act3Quests);
        if (act >= 4) allQuestPool.AddRange(act4Quests);
        if (act >= 5) allQuestPool.AddRange(act5Quests);
        todaysQuestsIndexes = PickRandomIndexes(allQuestPool.Count, 5);
    }

    List<int> PickRandomIndexes(int poolSize, int count)
    {
        var indexes = new List<int>(poolSize);
        for (int i = 0; i < poolSize; i++) indexes.Add(i);

        // Fisher-Yates shuffle
        for (int i = indexes.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);   // max exclusive, so j can be i
            (indexes[i], indexes[j]) = (indexes[j], indexes[i]);
        }

        return indexes.GetRange(0, Mathf.Min(count, poolSize));  // no duplicates, safe if the pool is small
    }

    public SingleQuest ReturnQuest(int act, int questNumberOfTheDay)
    {
        if (act == 0) return tutorial; //tutorial
        return allQuestPool[todaysQuestsIndexes[questNumberOfTheDay]];
    }

    public SingleQuest ReturnQuest(int special) //Special quests
    {
         return tutorial; //tutorial
    }
}
