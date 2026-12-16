using JetBrains.Annotations;
using System.Diagnostics;
using System.Reflection.Metadata.Ecma335;
using UnityEngine;

public class ItemRequirements
{
    public SingleItem item;
    public int amount;

    public ItemRequirements(SingleItem item, int amount)
    {
        this.item = item;
        this.amount = amount;
    }
}

public class SingleRitual
{
    public NameOfRitual type;
    public RitualTypeSmallCreature smallCreature;
    public RitualTypeSins sins;
    public RitualTypeCurse curse;
    public string name;
    public int book;
    public string description;
    public int bloodRequirements;
    public ItemRequirements[] itemRequirements;
    public int sprite;

    public SingleRitual(NameOfRitual type, string name, int book, string description, int bloodRequirements, ItemRequirements[] itemRequirements, int sprite)
    {
        this.type = type;
        this.name = name;
        this.book = book;
        this.description = description;
        this.bloodRequirements = bloodRequirements;
        this.itemRequirements = itemRequirements;
        this.sprite = sprite;
    }

    public SingleRitual(NameOfRitual type, RitualTypeCurse curse, string name, int book, string description, int bloodRequirements, ItemRequirements[] itemRequirements, int sprite)
    {
        this.curse = curse;
        this.type = type;
        this.name = name;
        this.book = book;
        this.description = description;
        this.bloodRequirements = bloodRequirements;
        this.itemRequirements = itemRequirements;
        this.sprite = sprite;
    }
    public SingleRitual(NameOfRitual type, RitualTypeSins sins, string name, int book, string description, int bloodRequirements, ItemRequirements[] itemRequirements, int sprite)
    {
        this.sins = sins;
        this.type = type;
        this.name = name;
        this.book = book;
        this.description = description;
        this.bloodRequirements = bloodRequirements;
        this.itemRequirements = itemRequirements;
        this.sprite = sprite;
    }
    public SingleRitual(NameOfRitual type, RitualTypeSmallCreature smallCreature, string name, int book, string description, int bloodRequirements, ItemRequirements[] itemRequirements, int sprite)
    {
        this.smallCreature = smallCreature;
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
    #region Book 1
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
    RitualOfMinorDarkness,
    #endregion

    #region Book 2
    RitualOfMediumBinding,
    RitualOfMajorHealing,
    RitualOfMajorProtection,
    RitualOfCurselifting,
    RitualOfCurse,
    RitualOfSins,
    RitualOfSight,
    RitualOfDarkness,
    RitualOfAlcoholism,
    RitualOfAntilycanthropy,
    SealTheForces,
    OpenTheGates
    #endregion
}

public enum RitualTypeSmallCreature
{
    None,
    Cat,
    SmallDog,
    Rabbit,
    Hamster,
    Squirrel,
    SmallFish,
    Tortoise,
    DepressedBird
}

public enum RitualTypeSins
{
    Pride,
    Greed,
    Lust,
    Envy,
    Gluttony,
    Wrath,
    Sloth
}

public enum RitualTypeCurse
{
    Exhaustion,
    NightTerror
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

    public static SingleRitual[] book3 = null;
    public static SingleRitual[] book4 = null;
    public static SingleRitual[] book5 = null;

    public static SingleRitual ReturnRitualByName(NameOfRitual name)
    {
        foreach (SingleRitual ritual in book1)
        {
            if (ritual.type == name) return ritual;
        }
        foreach (SingleRitual ritual in book2)
        {
            if (ritual.type == name) return ritual;
        }
        foreach (SingleRitual ritual in book3)
        {
            if (ritual.type == name) return ritual;
        }
        foreach (SingleRitual ritual in book4)
        {
            if (ritual.type == name) return ritual;
        }
        foreach (SingleRitual ritual in book5)
        {
            if (ritual.type == name) return ritual;
        }
        return null;
    }

    public static SingleRitual[] book1 = new SingleRitual[]
    {
    new SingleRitual(
        type: NameOfRitual.TheSummoningOfSmallCreature,
        name: "The Summoning of Small Creature",
        book: 1,
        description: "Bring forth a creature of a size no more than a feline. Mind that carelessness in one's choice of runic symbols may end in failure or an unsatisfactory result.",
        bloodRequirements: 500,
        itemRequirements: new ItemRequirements[] { new ItemRequirements(Items.Get(3), 1) },
        sprite: 017
    ),
    new SingleRitual(
        type: NameOfRitual.TheConversionOfBindingRune,
        name: "The Conversion of Binding Rune",
        book: 1,
        description: "Carve a stone with the chosen dagger. Bring drops of your own blood to the point of boiling and immediately pour over the prepared stone.",
        bloodRequirements: 250,
        itemRequirements: new ItemRequirements[] { new ItemRequirements(Items.Get(2), 1) },
        sprite: 010
    ),
    new SingleRitual(
        type: NameOfRitual.TheRitualOfMorningCoffee,
        name: "The Ritual of Morning Coffee",
        book: 1,
        description: "Place victims blood into the cup, say \"Pro coffeo matutino moriamur.\"",
        bloodRequirements: 200,
        itemRequirements: new ItemRequirements[] { },
        sprite: 021
    ),
    new SingleRitual(
        type: NameOfRitual.TheRitualOfMinorVitality,
        name: "The Ritual of Minor Vitality",
        book: 1,
        description: "Surround the blessed stone in your own blood and mutter these words to the fallen: Tibi donum offero pro potestate. They shall offer a portion of their power for this sacrifice if all is done well. One will find their strength and speed heightened for a time.",
        bloodRequirements: 800,
        itemRequirements: new ItemRequirements[] { new ItemRequirements(Items.Get(3), 1) },
        sprite: 006
    ),
    new SingleRitual(
        type: NameOfRitual.RitualOfSpring,
        name: "Ritual of Spring",
        book: 1,
        description: "Drip blood, drawn by the chosen dagger, upon the soil or seed while chanting these words: Adveniat ver mature. A flower shall bloom shortly.",
        bloodRequirements: 250,
        itemRequirements: new ItemRequirements[] { },
        sprite: 016
    ),
    new SingleRitual(
        type: NameOfRitual.RitualOfMinorHealing,
        name: "Ritual of Minor Healing",
        book: 1,
        description: "Cut yourself with the chosen dagger and pour blood over the ritualistic stone while watching the intended target for this ritual. Mutter these words without a pause: Carnem cutemque refice. Target shall find their minor wounds mending before your eyes.",
        bloodRequirements: 700,
        itemRequirements: new ItemRequirements[] { new ItemRequirements(Items.Get(3), 1) },
        sprite: 022
    ),
    new SingleRitual(
        type: NameOfRitual.RitualOfAlignment,
        name: "Ritual of Alignment",
        book: 1,
        description: "Be sure to prepare a nearby suitable light source before starting this ritual. Fill a cauldron with water and drip blood drawn by the chosen dagger into it. Mix slowly while muttering the words: Me ipsum videre volo. The light shall allow you to gaze upon your inner self, but do not look for too long.",
        bloodRequirements: 200,
        itemRequirements: new ItemRequirements[] { },
        sprite: 018
    ),
    new SingleRitual(
        type: NameOfRitual.ConversionOfMind,
        name: "Conversion of Mind",
        book: 1,
        description: "To convince another of your truth requires a sufficient sacrifice in blood and the weakness of their psyche. Know that your truth may still be exposed to be naught but lies.",
        bloodRequirements: 1500,
        itemRequirements: new ItemRequirements[] { new ItemRequirements(Items.Get(3), 1) },
        sprite: 025
    ),
    new SingleRitual(
        type: NameOfRitual.DetectionOfMinorPoison,
        name: "Detection of Minor Poison",
        book: 1,
        description: "If you wish to determine the poisonous nature of an object or liquid without the need of a willing volunteer, draw the following symbol in blood from your chosen dagger and place the item of inquiry in the center. Mutter the words Revela mihi ratum venenosum and await a response.",
        bloodRequirements: 500,
        itemRequirements: new ItemRequirements[] { },
        sprite: 027
    ),
    new SingleRitual(
        type: NameOfRitual.DetectionOfCurse,
        name: "Detection of Curse",
        book: 1,
        description: "Determining the presence of a curse is a simple matter, as long as a sufficient blood price is paid. Draw the following symbol in blood from your chosen dagger and place the item of inquiry, wrapped in white cloth, in the center. Speak the words Revela mihi daemones intus clearly and in confidence. Be sure that no mistake is in your symbol, lest you wish for a swift end to your life.",
        bloodRequirements: 600,
        itemRequirements: new ItemRequirements[] { },
        sprite: 008
    ),
    new SingleRitual(
        type: NameOfRitual.RitualOfCleansing,
        name: "Ritual of Cleansing",
        book: 1,
        description: "Were you to be presented with poison, whether hidden inside or revealing itself, place the well of venom in the center of the blood-soaked symbol drawn by the chosen dagger and watch it be burned away... Have no fear, for only the venom shall be taken.",
        bloodRequirements: 700,
        itemRequirements: new ItemRequirements[] { new ItemRequirements(Items.Get(1), 1) },
        sprite: 028
    ),
    new SingleRitual(
        type: NameOfRitual.RitualOfItchingCurse,
        name: "Ritual of Itching Curse",
        book: 1,
        description: "If one wishes to prankst another, place the victim's hair in the following symbol and chant the words: Vermis sub cute at least three times. Laughing maniacally during this ritual helps its effect.",
        bloodRequirements: 400,
        itemRequirements: new ItemRequirements[] { },
        sprite: 029
    ),
    new SingleRitual(
        type: NameOfRitual.RitualOfYoungPresence,
        name: "Ritual of Young Presence",
        book: 1,
        description: "To borrow the youth from those departed, merely drench the blessed stone in your own blood, gaze upon the target whose youth is to be restored and say the words Iterum iuvenescas... Do beware, for such only lasts a day.",
        bloodRequirements: 600,
        itemRequirements: new ItemRequirements[] { new ItemRequirements(Items.Get(3), 1) },
        sprite: 030
    ),
    new SingleRitual(
        type: NameOfRitual.RitualOfMinorProtection,
        name: "Ritual of Minor Protection",
        book: 1,
        description: "Pay a price in blood and wield the shield of the Gods for a day... Speak clearly the words Protege eos ab iniuria and touch the one who shall be bestowed this protection.",
        bloodRequirements: 700,
        itemRequirements: new ItemRequirements[] { new ItemRequirements(Items.Get(1), 2)},
        sprite: 026
    ),
    new SingleRitual(
        type: NameOfRitual.RitualOfMinorDarkness,
        name: "Ritual of Minor Darkness",
        book: 1,
        description: "Place the hair of the victim betwixt the two blessed stones. Soak both stones equally in blood from your chosen dagger and watch carefully. If the hair withers away, the victim's vision shall become clouded as per your wishes.",
        bloodRequirements: 700,
        itemRequirements: new ItemRequirements[] { new ItemRequirements(Items.Get(3), 2) },
        sprite: 031
    ),
    };

    public static SingleRitual[] book2 = new SingleRitual[]
    {

    new SingleRitual(
        type: NameOfRitual.RitualOfMediumBinding,
        name: "Ritual of Medium Binding",
        book: 2,
        description: "Bathe the stone in your blood, then begin carving the runes upon it. Make no mistakes lest you wish it all to go to waste.",
        bloodRequirements: 400,
        itemRequirements: new ItemRequirements[] { new ItemRequirements(Items.Get(2), 1) },
        sprite: 010
    ),
    new SingleRitual(
        type: NameOfRitual.RitualOfMajorHealing,
        name: "Ritual of Major Healing",
        book: 2,
        description: "Draw the following symbol, place the binding rune in the center and place the living creature upon it. Slit the creature's belly so that its blood covers the rune in its entirety. Chant the words Cura vulnera multa et ossa, while facing the target. Watch as their wounds mend themselves before your eyes.",
        bloodRequirements: 2000,
        itemRequirements: new ItemRequirements[] { new ItemRequirements(Items.Get(42), 1), new ItemRequirements(Items.Get(7), 1) },
        sprite: 017
    ),

    new SingleRitual(
        type: NameOfRitual.RitualOfMajorProtection,
        name: "Ritual of Major Protection",
        book: 2,
        description: "Form the symbol in your blood, then trace it with the diamond dust and then may the target of this ritual chant the words Esto mihi scutum contra lucem. No harm shall come to them until the next sunrise.",
        bloodRequirements: 2000,
        itemRequirements: new ItemRequirements[] { new ItemRequirements(Items.Get(8), 1) },
        sprite: 017
    ),

    new SingleRitual(
        type: NameOfRitual.RitualOfCurselifting,
        name: "Ritual of Curselifting",
        book: 2,
        description: "Place the runestone atop the cursed object and repeat the phrase Liberetur dolor intra inclusus three times. A cloud of dark smoke should escape the object if it has been performed correctly.",
        bloodRequirements: 2500,
        itemRequirements: new ItemRequirements[] { new ItemRequirements(Items.Get(42), 1), new ItemRequirements(Items.Get(15), 1) },
        sprite: 017
    ),

    new SingleRitual(
        type: NameOfRitual.RitualOfCurse,
        name: "Ritual of Curses",
        book: 2,
        description: "Place a piece of hair of your victim and surround it by your blood, drawing the shape of the symbol. Only then may you place the runestone atop the hair to hold it in place. Speak clearly the phrase Auxilium peto, followed by what you wish for your victim to endure. Ask in moderation, lest you will be the new victim.",
        bloodRequirements: 2800,
        itemRequirements: new ItemRequirements[] { new ItemRequirements(Items.Get(42), 1), new ItemRequirements(Items.Get(16), 1) },
        sprite: 017
    ),

    new SingleRitual(
        type: NameOfRitual.RitualOfSins,
        name: "Ritual of Sins",
        book: 2,
        description: "The virtues of man cannot exist without our sins. Place their mark in the centre of blood and chant Peccatum mihi dux erit. You will not face divine judgement, but your soul shall be damned.",
        bloodRequirements: 3000,
        itemRequirements: new ItemRequirements[] { new ItemRequirements(Items.Get(6), 1) },
        sprite: 017
    ),

    new SingleRitual(
        type: NameOfRitual.RitualOfSight,
        name: "Ritual of Sight",
        book: 2,
        description: "One may gaze into the near future if they borrow the sight of a lost eye. Place the eye atop the stone, carve the ground around in the shape of the symbol before pouring the blood from the top onto the eyeball. The one who wishes for sight must then consume the eye.",
        bloodRequirements: 2600,
        itemRequirements: new ItemRequirements[] { new ItemRequirements(Items.Get(42), 1), new ItemRequirements(Items.Get(5), 1) },
        sprite: 017
    ),

    new SingleRitual(
        type: NameOfRitual.RitualOfDarkness,
        name: "Ritual of Darkness",
        book: 2,
        description: "To take the sight of another for a day, you must place an object of their possession within the circle and trace the symbol with the runestone while chanting Te Conspexi after every 30 degrees have been passed.",
        bloodRequirements: 2600,
        itemRequirements: new ItemRequirements[] { new ItemRequirements(Items.Get(42), 1) },
        sprite: 017
    ),

    new SingleRitual(
        type: NameOfRitual.RitualOfAlcoholism,
        name: "Ritual of Alcoholism",
        book: 2,
        description: "... Seriously? Okay. To brew beer from nothingness, to be given the numbing nectar, you must pour your blood into a mug and say Inebriemur. Enjoy, I guess.",
        bloodRequirements: 2000,
        itemRequirements: new ItemRequirements[] { new ItemRequirements(Items.Get(3), 1) },
        sprite: 017
    ),

    new SingleRitual(
        type: NameOfRitual.RitualOfAntilycanthropy,
        name: "Ritual of Antilycanthropy",
        book: 2,
        description: "Were you or another to be cursed with lycanthropy, place a bar of silver and surround it in blood. Speak clearly the words Lupi non sunt familia mea. Wash yourself thoroughly and do not consume meat for a day",
        bloodRequirements: 2800,
        itemRequirements: new ItemRequirements[] { new ItemRequirements(Items.Get(11), 1) },
        sprite: 017
    ),

    new SingleRitual(
        type: NameOfRitual.SealTheForces,
        name: "Chains of Xalthernym, Seal the Forces Beyond",
        book: 2,
        description: "If demonic forces threaten your world and you wish to stop them, follow these instructions carefully. Extinguish all light and place the lantern containing an Eternal Flame in the center of your room. Draw this symbol around it, do not miss a spot. Place the prophet's eye so that it's watching the flame. Pour all of the demonic blood you have into the flame and pray it burns away, rather than extinguishing the only light left... Good luck.",
        bloodRequirements: 5000,
        itemRequirements: new ItemRequirements[] { new ItemRequirements(Items.Get(13), 1), new ItemRequirements(Items.Get(37), 1), new ItemRequirements(Items.Get(43), 1) },
        sprite: 017
    ),

    new SingleRitual(
        type: NameOfRitual.OpenTheGates,
        name: "Call upon the Demons, Open the Gates",
        book: 2,
        description: "If you believe yourself worthy of a demon's ally and wish to attain this alliance, follow these instructions carefully. Extinguish all light, place the accursed star directly above the center of your room. Draw this symbol below it. Place the prophet's eye in the middle so that it is gazing upon the star. Pour all the demonic blood you have on the prophet's eye, to remind him of the inevitable fate awaiting us all.",
        bloodRequirements: 5000,
        itemRequirements: new ItemRequirements[] { new ItemRequirements(Items.Get(13), 1), new ItemRequirements(Items.Get(37), 1), new ItemRequirements(Items.Get(44), 1) },
        sprite: 017
    ),
    };
}
