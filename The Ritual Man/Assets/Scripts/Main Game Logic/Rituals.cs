using UnityEngine;

public class SingleRitual
{
    NameOfRitual type;
    string name;
    int book;
    string description;
    int bloodRequirements;
    SingleItem[] itemRequirements;

    public SingleRitual(NameOfRitual type, string name, int book, string description, int bloodRequirements, SingleItem[] itemRequirements)
    {
        this.type = type;
        this.name = name;
        this.book = book;
        this.description = description;
        this.bloodRequirements = bloodRequirements;
        this.itemRequirements = itemRequirements;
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
    public static SingleRitual[] book1 = new SingleRitual[]
    {
    new SingleRitual(
        type: NameOfRitual.TheSummoningOfSmallCreature,
        name: "The Summoning of Small Creature",
        book: 1,
        description: "TODO",
        bloodRequirements: 1,
        itemRequirements: new SingleItem[] { }
    ),
    new SingleRitual(
        type: NameOfRitual.TheConversionOfBindingRune,
        name: "The Conversion of Binding Rune",
        book: 1,
        description: "TODO",
        bloodRequirements: 1,
        itemRequirements: new SingleItem[] { }
    ),
    new SingleRitual(
        type: NameOfRitual.TheRitualOfMorningCoffee,
        name: "The Ritual of Morning Coffee",
        book: 1,
        description: "TODO",
        bloodRequirements: 1,
        itemRequirements: new SingleItem[] { }
    ),
    new SingleRitual(
        type: NameOfRitual.TheRitualOfMinorVitality,
        name: "The Ritual of Minor Vitality",
        book: 1,
        description: "TODO",
        bloodRequirements: 1,
        itemRequirements: new SingleItem[] { }
    ),
    new SingleRitual(
        type: NameOfRitual.RitualOfSpring,
        name: "Ritual of Spring",
        book: 1,
        description: "TODO",
        bloodRequirements: 1,
        itemRequirements: new SingleItem[] { }
    ),
    new SingleRitual(
        type: NameOfRitual.RitualOfMinorHealing,
        name: "Ritual of Minor Healing",
        book: 1,
        description: "TODO",
        bloodRequirements: 1,
        itemRequirements: new SingleItem[] { }
    ),
    new SingleRitual(
        type: NameOfRitual.RitualOfAlignment,
        name: "Ritual of Alignment",
        book: 1,
        description: "TODO",
        bloodRequirements: 1,
        itemRequirements: new SingleItem[] { }
    ),
    new SingleRitual(
        type: NameOfRitual.ConversionOfMind,
        name: "Conversion of Mind",
        book: 1,
        description: "TODO",
        bloodRequirements: 1,
        itemRequirements: new SingleItem[] { }
    ),
    new SingleRitual(
        type: NameOfRitual.DetectionOfMinorPoison,
        name: "Detection of Minor Poison",
        book: 1,
        description: "TODO",
        bloodRequirements: 1,
        itemRequirements: new SingleItem[] { }
    ),
    new SingleRitual(
        type: NameOfRitual.DetectionOfCurse,
        name: "Detection of Curse",
        book: 1,
        description: "TODO",
        bloodRequirements: 1,
        itemRequirements: new SingleItem[] { }
    ),
    new SingleRitual(
        type: NameOfRitual.RitualOfCleansing,
        name: "Ritual of Cleansing",
        book: 1,
        description: "TODO",
        bloodRequirements: 1,
        itemRequirements: new SingleItem[] { }
    ),
    new SingleRitual(
        type: NameOfRitual.RitualOfItchingCurse,
        name: "Ritual of Itching Curse",
        book: 1,
        description: "TODO",
        bloodRequirements: 1,
        itemRequirements: new SingleItem[] { }
    ),
    new SingleRitual(
        type: NameOfRitual.RitualOfYoungPresence,
        name: "Ritual of Young Presence",
        book: 1,
        description: "TODO",
        bloodRequirements: 1,
        itemRequirements: new SingleItem[] { }
    ),
    new SingleRitual(
        type: NameOfRitual.RitualOfMinorProtection,
        name: "Ritual of Minor Protection",
        book: 1,
        description: "TODO",
        bloodRequirements: 1,
        itemRequirements: new SingleItem[] { }
    ),
    new SingleRitual(
        type: NameOfRitual.RitualOfMinorDarkness,
        name: "Ritual of Minor Darkness",
        book: 1,
        description: "TODO",
        bloodRequirements: 1,
        itemRequirements: new SingleItem[] { }
    ),
    };
}
