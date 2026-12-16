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
    NameOfRitual[] expectedAltRitual;
    int reward;
    int bonusReward;
    string textQuestCompleted;
    string textQuestSpecial;
    string textQuestFailed;
    string textQuestRejected;
    int alignmentBonus;
    int alignmentSpecialBonus;

    public SingleQuest(string questName, int questAct, string questDescription, NameOfRitual[] expectedRitual, NameOfRitual[] expectedAltRitual, int reward, int bonusReward, string textQuestCompleted, string textQuestSpecial, string textQuestFailed, string textQuestRejected, int alignmentBonus, int alignmentSpecialBonus)
    {
        this.questName = questName;
        this.questAct = questAct;
        this.questDescription = questDescription;
        this.expectedRitual = expectedRitual;
        this.expectedAltRitual = expectedAltRitual;
        this.reward = reward;
        this.bonusReward = bonusReward;
        this.textQuestCompleted = textQuestCompleted;
        this.textQuestSpecial = textQuestSpecial;
        this.textQuestFailed = textQuestFailed;
        this.textQuestRejected = textQuestRejected;
        this.alignmentBonus = alignmentBonus;
        this.alignmentSpecialBonus = alignmentSpecialBonus;
    }

    public string ReturnQuestName() {  return questName; }
    public string ReturnQuestDescription() { return questDescription; }
    public int ReturnQuestAct() { return questAct; }
    public NameOfRitual[] ReturnNameOfRitual() { return expectedRitual; }
    public int ReturnReward() { return reward; }
    public int ReturnBonusReward() { return bonusReward; }
    public string ReturnTextQuestCompleted() { return textQuestCompleted; }
    public string ReturnTextQuestSpecial() { return textQuestSpecial; }
    public int ReturnAlignmentBonus() { return alignmentBonus; }

};


public class Quests : MonoBehaviour
{
    List<SingleQuest> allQuestPool = new List<SingleQuest>();
    SingleQuest tutorial;
    SingleQuest tutorial02;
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
                questDescription: "Hello kind mage, could I please get a cuppa coffee for my morning shift in the coal mines? You are the coffee guy right? I have never seen this rolling shed before. You must be new. If that's the case then welcome to Barmongan.",
                expectedRitual: new NameOfRitual[] { NameOfRitual.TheRitualOfMorningCoffee },
                expectedAltRitual: null,
                reward: 25,
                bonusReward: 0,
                textQuestCompleted: "I like your funny words magic man. Thank you for the coffee. Oh, if you do these funny magic things you might want to go look at my man shopkeeper the Morgreemer, he sells weird...stuff. Could be worth your time...Yes his name is Morgreemer. We don't know his actuall name so one drunk man gave him Morgreemer. He uses it too, so i guess he's fine with it. Good luck wizard man.",
                textQuestSpecial: "",
                textQuestFailed: "Is it really that hard to make some coffee, man?",
                textQuestRejected: "",
                alignmentBonus: 1,
                alignmentSpecialBonus: 0
            );

        tutorial02 = new SingleQuest
            (
                questName: "Tutorial02",
                questAct: 2,
                questDescription: "Hello again. I heard you bought a new book...Do not ask how I know. I have sources. Yeah Morgreemer told me. Lets test it then. Lets try...Instead of coffee, give me something stronger.",
                expectedRitual: new NameOfRitual[] { NameOfRitual.RitualOfAlcoholism },
                expectedAltRitual: null,
                reward: 25,
                bonusReward: 0,
                textQuestCompleted: "Is this whiskey? Thats what I am talking about. You are great I tell you that. *He takes a sip from his trusty Vault 13 canteen* Thank you kind mage. Maybe We will meet again.",
                textQuestSpecial: "",
                textQuestFailed: "No no no, give me something I can drink.",
                textQuestRejected: "",
                alignmentBonus: 1,
                alignmentSpecialBonus: 0
            );

        act1Quests = new SingleQuest[]
        {
            new SingleQuest
            (
                questName: "Coffee Enjoyer",
                questAct: 1,
                questDescription: "Hello again, may I have another shot of that delicious coffee?",
                expectedRitual: new NameOfRitual[] { NameOfRitual.TheRitualOfMorningCoffee },
                expectedAltRitual: null,
                reward: 25,
                bonusReward: 0,
                textQuestCompleted: "Never fails.",
                textQuestSpecial: "",
                textQuestFailed: "Come on, you did it once you can do it again.",
                textQuestRejected: "Fine then, keep your coffee.",
                alignmentBonus: 1,
                alignmentSpecialBonus: 0
            ),

        new SingleQuest(
                questName: "Dungeon Loot",
                questAct: 1,
                questDescription: "I've come across this strange sword from my recent trip to the dungeon, though everyone advises me to get it assessed in case it's cursed or something... Mind helping?",
                expectedRitual: new NameOfRitual[] { NameOfRitual.DetectionOfCurse },
                expectedAltRitual: null,
                reward: 50,
                bonusReward: 0,
                textQuestCompleted: "Oh...cursed? That's...yeah I'm gonna go bring this baby to the local Paladin. Thank you, here's your reward.",
                textQuestSpecial: "",
                textQuestFailed: "Uh... Well, that really didn't tell me much.",
                textQuestRejected: "",
                alignmentBonus: 1,
                alignmentSpecialBonus: 0
                ),

            new SingleQuest(
                questName: "Preparation",
                questAct: 1,
                questDescription: "G'day, been preparing to head towards some monster-hunting quest from the Guild, but you know as they say... Can never be too careful, so I'd like any help I could get.",
                expectedRitual: new NameOfRitual[] { NameOfRitual.TheRitualOfMinorVitality, NameOfRitual.RitualOfMinorProtection, NameOfRitual.RitualOfMajorProtection, NameOfRitual.RitualOfSight },
                expectedAltRitual: null,
                reward: 50,
                bonusReward: 0,
                textQuestCompleted: "Damn, I feel stronger already! 'precciate it, here's some coins.",
                textQuestSpecial:"",
                textQuestFailed: "I don't think that really helped me out, mate.",
                textQuestRejected: "",
                alignmentBonus: 1,
                alignmentSpecialBonus: 0
                ),

            new SingleQuest(
                questName: "Wounded",
                questAct: 1,
                questDescription: "Hey, magic guy, got myself some nasty cut from one of the bandits in the forest and it stings like hell... Do you have anything like healing potions or something?",
                expectedRitual: new NameOfRitual[] { NameOfRitual.RitualOfMinorHealing },
                expectedAltRitual: new NameOfRitual[] { NameOfRitual.RitualOfCleansing },
                reward: 50,
                bonusReward: 50,
                textQuestCompleted: "That didn't look as holy as when a priest does it, but it did its job. Thanks... Oh, almost forgot to pay you, here you go.",
                textQuestSpecial: "Oh, it was poisoned...? Damn, I'm not sure if a healing potion would even help against that. You seriously saved my life... Here, this is all I have on me right now.",
                textQuestFailed: "Oh... okay.",
                textQuestRejected: "",
                alignmentBonus: 1,
                alignmentSpecialBonus: 5
                ),

            new SingleQuest(
                questName: "Annoying Neighbour",
                questAct: 1,
                questDescription: "Greetings m'lord, I'm having a bit of a problem... My damn neighbour, Sam, keeps going on and on about how his harvests are always more plentiful and how his livestock does far better than mine. Can ye help poor ol' me get back at him? I even got this piece of his hair I found.",
                expectedRitual: new NameOfRitual[] { NameOfRitual.RitualOfItchingCurse, NameOfRitual.RitualOfMinorDarkness },
                expectedAltRitual: new NameOfRitual[] { NameOfRitual.RitualOfDarkness, NameOfRitual.RitualOfCurse, NameOfRitual.RitualOfSins },
                reward: 40,
                bonusReward: 10,
                textQuestCompleted: "You did what? ... Actually, yeah, that works pretty well. Thanks!",
                textQuestSpecial: "You did what? ... Yeah, that'll teach him a lesson!",
                textQuestFailed: "You did what? ... I don't think that'll really trouble him.",
                textQuestRejected: "",
                alignmentBonus: -1,
                alignmentSpecialBonus: -5
                ),

            new SingleQuest(
                questName: "An Old Man's Love",
                questAct: 1,
                questDescription: "M'lord... I fell in love with this beatiful young lady in the village, but what can a poor old man like me do?",
                expectedRitual: new NameOfRitual[] { NameOfRitual.RitualOfYoungPresence },
                expectedAltRitual: null,
                reward: 25,
                bonusReward: 0,
                textQuestCompleted: "I feel so... Young and energetic! Thank you, m'lord, thank you a thousand times!",
                textQuestSpecial: "",
                textQuestFailed: "I guess I shouldn't have been so optimistic...",
                textQuestRejected: "",
                alignmentBonus: 1,
                alignmentSpecialBonus: 0
                ),

            new SingleQuest(
                questName: "Reckless Shepherd",
                questAct: 1,
                questDescription: "M'lord, please, I need thy help quickly! My sheep have broken free from their enclosure and I'm not quick enough to catch all of them... Please, can you help me!?",
                expectedRitual: new NameOfRitual[] { NameOfRitual.TheSummoningOfSmallCreature, NameOfRitual.TheRitualOfMinorVitality },
                expectedAltRitual: null,
                reward: 35,
                bonusReward: 0,
                textQuestCompleted: "Oh splendid, this will do! Thank you, m'lord!",
                textQuestSpecial: null,
                textQuestFailed: "Oh come on, m'lord! How will that help me with catching the sheep??",
                textQuestRejected: "",
                alignmentBonus: 1,
                alignmentSpecialBonus: 0
                ),

            new SingleQuest(
                questName: "A Poisonous Plot",
                questAct: 1,
                questDescription: "Save me the formalities, I've come on important business. The other day my servants found my poor dog dead in the yard... My wife assures me it passed away from some unknown disease and that I should simply burn it and be done with it, but it was perfectly healthy for its age! This here is a piece of the meat we gave it last night and here is a piece of its fur... Could you tell me if I should be worried about some plague or something else?",
                expectedRitual: new NameOfRitual[] { NameOfRitual.DetectionOfMinorPoison },
                expectedAltRitual: new NameOfRitual[] { NameOfRitual.ConversionOfMind },
                reward: 100,
                bonusReward: 0,
                textQuestCompleted: "Poisoned?? Why would anyone poison my dog? ... Unless they were tasting it out first, hmm... Ah, here, your reward.",
                textQuestSpecial: "Hmm, I suppose you're right, there's nothing to worry about. I'll just tell my servants to burn its body. Ah, your reward... Here.",
                textQuestFailed: "Eugh, you're damn useless! I'm out of here!",
                textQuestRejected: "",
                alignmentBonus: 1,
                alignmentSpecialBonus: -1
                ),

            new SingleQuest(
                questName: "In a Hurry",
                questAct: 1,
                questDescription: "You, Mage! I need your help! I totally forgot about me and my wife's anniversary that's today. I need a gift and fast!",
                expectedRitual: new NameOfRitual[] { NameOfRitual.RitualOfSpring },
                expectedAltRitual: new NameOfRitual[] { NameOfRitual.TheSummoningOfSmallCreature },
                reward: 75,
                bonusReward: 25,
                textQuestCompleted: "A flower? Perfect, that'll do! Thank you, florist!",
                textQuestSpecial: "Oh what a cute animal! I'm sure she'll love it. Here, hopefully that will suffice... Oh I gotta run!",
                textQuestFailed: "How is that supposed to be a gift for her???",
                textQuestRejected: "",
                alignmentBonus: 1,
                alignmentSpecialBonus: 1
                ),

            new SingleQuest(
                questName: "Rats!",
                questAct: 1,
                questDescription: "Yes, hello, I heard you take care of people's problems... I got a small rat problem, so do your thing, thanks.",
                expectedRitual: new NameOfRitual[] { NameOfRitual.TheSummoningOfSmallCreature },
                expectedAltRitual: null,
                reward: 50,
                bonusReward: 0,
                textQuestCompleted: "Ah, right, a cat. Why didn't I think of that earlier? Well no matter, this is your payment, now goodbye.",
                textQuestSpecial: "",
                textQuestFailed: "I don't believe that will help me with the rats, I'm not paying you a single coin.",
                textQuestRejected: "",
                alignmentBonus: 1,
                alignmentSpecialBonus: 0
                ),

            new SingleQuest(
                questName: "Prey",
                questAct: 1,
                questDescription: "M-Mage! You have to help me! There's some really bad folk after me just because I missed a few payments. I'll give you all I have on me, so just do something, please!",
                expectedRitual: new NameOfRitual[] { NameOfRitual.TheRitualOfMinorVitality },
                expectedAltRitual: null,
                reward: 100,
                bonusReward: 0,
                textQuestCompleted: "I sure hope that will help me get away... Here, and please don't tell them I was here!",
                textQuestSpecial: null,
                textQuestFailed: "That doesn't help at all! Thanks for nothing, damn it!",
                textQuestRejected: "Oh come on!! Is no one willing to help me???",
                alignmentBonus: 5,
                alignmentSpecialBonus: 5
                ),

            new SingleQuest(
                questName: "Truly a Saint",
                questAct: 1,
                questDescription: "Oh, my saviour! It appears I am not long for this world for I have fallen ill to the plague, but I do not wish to die yet... Please, save my soul.",
                expectedRitual: new NameOfRitual[] { NameOfRitual.TheRitualOfMinorVitality },
                expectedAltRitual: new NameOfRitual[] { NameOfRitual.RitualOfCleansing, NameOfRitual.RitualOfMajorHealing },
                reward: 40,
                bonusReward: 35,
                textQuestCompleted: "I still feel ill, but it is much better now... Thank you, o saviour!",
                textQuestSpecial: "The plague... You've cured my plague! Thank you, o saviour!",
                textQuestFailed: "Alas... This shall be the end of me, goodbye.",
                textQuestRejected: "",
                alignmentBonus: 5,
                alignmentSpecialBonus: 5
                ),
        };

        act2Quests = new SingleQuest[]
        {
            new SingleQuest(
                questName: "A Comrade-in-Arms",
                questAct: 2,
                questDescription: "... Ah, I see. I was wondering who was this miracle man people have been talking about recently. For a moment I thought you were some wandering priest. I suppose since I've come all the way out here, I'll see what you're capable of... Show me where you stand in these lands.",
                expectedRitual: new NameOfRitual[] { NameOfRitual.RitualOfAlignment },
                expectedAltRitual: null,
                reward: 200,
                bonusReward: 0,
                textQuestCompleted: "Good, good... For a moment I thought you'd fail this. I'll be back in due time.",
                textQuestSpecial: "",
                textQuestFailed: "A disappointing mistake, think more carefully about my words.",
                textQuestRejected: "A disappointing outcome...",
                alignmentBonus: 0,
                alignmentSpecialBonus: 0
                ),

            new SingleQuest
            (
                questName: "Alcoholism Enjoyer",
                questAct: 2,
                questDescription: "Hello again, it is time for another shot of that whiskey of yours.",
                expectedRitual: new NameOfRitual[] { NameOfRitual.RitualOfAlcoholism },
                expectedAltRitual: null,
                reward: 100,
                bonusReward: 0,
                textQuestCompleted: "I love alcoholism :)",
                textQuestSpecial: "",
                textQuestFailed: "Come on, you did it once you can do it again.",
                textQuestRejected: "Fine then, keep your whiskey.",
                alignmentBonus: 1,
                alignmentSpecialBonus: 0
            ),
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
        switch (special)
        {
            case 0: return tutorial;
            case 1: return tutorial02;
            default: return ReturnQuest(1, 0);
        }
    }
}
