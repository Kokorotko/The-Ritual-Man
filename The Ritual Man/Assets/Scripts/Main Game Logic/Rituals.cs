using System.Diagnostics;
using System.Reflection.Metadata.Ecma335;
using UnityEngine;

public class SingleRitual
{
    public NameOfRitual type;
    public string name;
    public int book;
    public string description;
    public int bloodRequirements;
    public SingleItem[] itemRequirements;
    public int sprite;

    public SingleRitual(NameOfRitual type, string name, int book, string description, int bloodRequirements, SingleItem[] itemRequirements, int sprite)
    {
        this.type = type;
        this.name = name;
        this.book = book;
        this.description = description;
        this.bloodRequirements = bloodRequirements;
        this.itemRequirements = itemRequirements;
        this.sprite = sprite;
    }
}

public enum NameOfRitual
{
    TheSummoningOfSmallCreature,
    TheConversionOfBindingRune,
    TheRitualOfMorningCoffee,
    TheRitualOfMinorVitality,
    RitualOfSpring,
    RitualOfMinorHealing,
    RitualOfAlignment,
    ConversionOfMind,
    DetectionOfMinorPoison,
    DetectionOfCurse,
    RitualOfCleansing,
    RitualOfItchingCurse,
    RitualOfYoungPresence,
    RitualOfMinorProtection,
    RitualOfMinorDarkness
}

public class Rituals : MonoBehaviour
{
     public SingleRitual[] ReturnBook(int book)
    {
        switch (book)
        {
            case 1: return book1;
            case 2: return book2;
            case 3: return book3;
            case 4: return book4;
            case 5: return book5;
            default: return null;
        }
    }

    public static SingleRitual[] book2 = null;
    public static SingleRitual[] book3 = null;
    public static SingleRitual[] book4 = null;
    public static SingleRitual[] book5 = null;

    public static SingleRitual[] book1 = new SingleRitual[]
    {
    new SingleRitual(
        type: NameOfRitual.TheSummoningOfSmallCreature,
        name: "The Summoning of Small Creature",
        book: 1,
        description: "TODO",
        bloodRequirements: 1,
        itemRequirements: new SingleItem[] { },
        sprite: 000
    ),
    new SingleRitual(
        type: NameOfRitual.TheConversionOfBindingRune,
        name: "The Conversion of Binding Rune",
        book: 1,
        description: "TODO",
        bloodRequirements: 1,
        itemRequirements: new SingleItem[] { },
        sprite: 000
    ),
    new SingleRitual(
        type: NameOfRitual.TheRitualOfMorningCoffee,
        name: "The Ritual of Morning Coffee",
        book: 1,
        description: "TODO",
        bloodRequirements: 1,
        itemRequirements: new SingleItem[] { },
        sprite: 000
    ),
    new SingleRitual(
        type: NameOfRitual.TheRitualOfMinorVitality,
        name: "The Ritual of Minor Vitality",
        book: 1,
        description: "TODO",
        bloodRequirements: 1,
        itemRequirements: new SingleItem[] { },
        sprite: 000
    ),
    new SingleRitual(
        type: NameOfRitual.RitualOfSpring,
        name: "Ritual of Spring",
        book: 1,
        description: "TODO",
        bloodRequirements: 1,
        itemRequirements: new SingleItem[] { },
        sprite: 000
    ),
    new SingleRitual(
        type: NameOfRitual.RitualOfMinorHealing,
        name: "Ritual of Minor Healing",
        book: 1,
        description: "TODO",
        bloodRequirements: 1,
        itemRequirements: new SingleItem[] { },
        sprite: 000
    ),
    new SingleRitual(
        type: NameOfRitual.RitualOfAlignment,
        name: "Ritual of Alignment",
        book: 1,
        description: "TODO",
        bloodRequirements: 1,
        itemRequirements: new SingleItem[] { },
        sprite: 000
    ),
    new SingleRitual(
        type: NameOfRitual.ConversionOfMind,
        name: "Conversion of Mind",
        book: 1,
        description: "TODO",
        bloodRequirements: 1,
        itemRequirements: new SingleItem[] { },
        sprite: 000
    ),
    new SingleRitual(
        type: NameOfRitual.DetectionOfMinorPoison,
        name: "Detection of Minor Poison",
        book: 1,
        description: "TODO",
        bloodRequirements: 1,
        itemRequirements: new SingleItem[] { },
        sprite: 000
    ),
    new SingleRitual(
        type: NameOfRitual.DetectionOfCurse,
        name: "Detection of Curse",
        book: 1,
        description: "TODO",
        bloodRequirements: 1,
        itemRequirements: new SingleItem[] { },
        sprite: 000
    ),
    new SingleRitual(
        type: NameOfRitual.RitualOfCleansing,
        name: "Ritual of Cleansing",
        book: 1,
        description: "TODO",
        bloodRequirements: 1,
        itemRequirements: new SingleItem[] { },
        sprite: 000
    ),
    new SingleRitual(
        type: NameOfRitual.RitualOfItchingCurse,
        name: "Ritual of Itching Curse",
        book: 1,
        description: "TODO",
        bloodRequirements: 1,
        itemRequirements: new SingleItem[] { },
        sprite: 000
    ),
    new SingleRitual(
        type: NameOfRitual.RitualOfYoungPresence,
        name: "Ritual of Young Presence",
        book: 1,
        description: "TODO",
        bloodRequirements: 1,
        itemRequirements: new SingleItem[] { },
        sprite: 000
    ),
    new SingleRitual(
        type: NameOfRitual.RitualOfMinorProtection,
        name: "Ritual of Minor Protection",
        book: 1,
        description: "TODO",
        bloodRequirements: 1,
        itemRequirements: new SingleItem[] { },
        sprite: 000
    ),
    new SingleRitual(
        type: NameOfRitual.RitualOfMinorDarkness,
        name: "Ritual of Minor Darkness",
        book: 1,
        description: "TODO",
        bloodRequirements: 1,
        itemRequirements: new SingleItem[] { },
        sprite: 000
    ),
    };
}
