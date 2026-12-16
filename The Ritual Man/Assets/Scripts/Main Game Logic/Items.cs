using UnityEngine;
using System.Collections.Generic;

public class SingleItem
{
    public int id;
    public int shopAct;
    public string name;
    public string description;
    public int price;
    public bool isComponent;
    public bool FinalRitualRequirement;

    public SingleItem(int id, int shopAct, string name, string description, int price, bool isComponent, bool FinalRitualRequirement)
    {
        this.id = id;
        this.shopAct = shopAct;
        this.name = name;
        this.description = description;
        this.price = price;
        this.isComponent = isComponent;
        this.FinalRitualRequirement = FinalRitualRequirement;
    }
}

public static class Items
{
    public static void DeleteAllItemsDebug()
    {
        foreach(SingleItem item in allItems)
        {
            PlayerPrefs.DeleteKey(item.name);
        }
    }

    public static readonly SingleItem[] allItems =
    {
            new SingleItem(
                id: 1,
                shopAct: 1,
                name: "Candle",
                description: "A small but useful candle",
                price: 10,
                isComponent: true,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 2,
                shopAct: 1,
                name: "Small dark stone",
                description: "A dark stone akin to a pebble",
                price: 20,
                isComponent: true,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 3,
                shopAct: 1,
                name: "Small binding rune",
                description: "A rune carved into a small stone",
                price: 0,
                isComponent: true,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 4,
                shopAct: 1,
                name: "Small health potion",
                description: "A potion restoring about 200 ml of blood",
                price: 20,
                isComponent: true,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 5,
                shopAct: 3,
                name: "Eyeball",
                description: "An eyeball, one could swear it's still looking",
                price: 100,
                isComponent: true,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 6,
                shopAct: 3,
                name: "Mark of the Sins",
                description: "A Mark of the Seven Deadly Sins, highly dangerous.",
                price: 500,
                isComponent: true,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 7,
                shopAct: 3,
                name: "Rat",
                description: "A trapped rat, squirming with life",
                price: 50,
                isComponent: true,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 8,
                shopAct: 3,
                name: "Pinch of Diamond Dust",
                description: "A tiny bit of a diamond, ground into a fine dust",
                price: 250,
                isComponent: true,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 9,
                shopAct: 3,
                name: "Emerald",
                description: "A green gemstone",
                price: 300,
                isComponent: true,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 10,
                shopAct: 3,
                name: "Candle-fitted Skull",
                description: "A skull changed into a candle holder along with its candle",
                price: 100,
                isComponent: true,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 11,
                shopAct: 3,
                name: "Silver Ingot",
                description: "A bar of silver",
                price: 200,
                isComponent: true,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 12,
                shopAct: 3,
                name: "Pot of Royal Honey",
                description: "A highly delicious and addicting pot of honey",
                price: 250,
                isComponent: true,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 13,
                shopAct: 3,
                name: "Drop of Demonic Blood",
                description: "A drop of blood from those not of this world",
                price: 2500,
                isComponent: true,
                FinalRitualRequirement: true
                ),

            new SingleItem(
                id: 14,
                shopAct: 3,
                name: "Bloodthirsty Maggot",
                description: "A mutated maggot, thirsting for blood",
                price: 300,
                isComponent: true,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 15,
                shopAct: 3,
                name: "Gold Ingot",
                description: "A bar of gold",
                price: 350,
                isComponent: true,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 16,
                shopAct: 3,
                name: "Dark Steel Ingot",
                description: "A bar of dark steel",
                price: 500,
                isComponent: true,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 17,
                shopAct: 1,
                name: "Small Cauldron",
                description: "A cauldron capable of holding up to 2000ml of blood",
                price: 200,
                isComponent: false,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 18,
                shopAct: 1,
                name: "Curved Dagger",
                description: "A curved chosen dagger, giving you more blood per blood.",
                price: 150,
                isComponent: false,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 19,
                shopAct: 2,
                name: "Medium Cauldron",
                description: "A cauldron capable of holding up to 3000ml of blood",
                price: 400,
                isComponent: false,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 20,
                shopAct: 2,
                name: "Sacrificial Dagger",
                description: "A chosen dagger with an impractical design, giving their dark mages even more blood per blood.",
                price: 400,
                isComponent: false,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 21,
                shopAct: 3,
                name: "Large Cauldron",
                description: "A cauldron capable of holding up to 4000ml of blood",
                price: 800,
                isComponent: false,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 22,
                shopAct: 3,
                name: "Shell of the Twinsnail",
                description: "A weird shell of an even weirder creature",
                price: 1500,
                isComponent: false,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 23,
                shopAct: 4,
                name: "Ornate Cauldron",
                description: "A cauldron capable of holding up to 5000ml of blood",
                price: 2000,
                isComponent: false,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 24,
                shopAct: 3,
                name: "Bestowed Dagger",
                description: "A dagger bestowed with power not of human nature, giving the most buck for their blood.",
                price: 2000,
                isComponent: false,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 25,
                shopAct: 2,
                name: "Of Beginnings and Ends",
                description: "A book containing the most powerful rituals, capable of causing world-altering events",
                price: 2000,
                isComponent: false,
                FinalRitualRequirement: true
                ),

            new SingleItem(
                id: 26,
                shopAct: 2,
                name: "Medium health potion",
                description: "A potion restoring about 400 ml of blood",
                price: 150,
                isComponent: false,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 27,
                shopAct: 1,
                name: "Candelabra",
                description: "The candles on it make you feel surprisingly safe",
                price: 250,
                isComponent: false,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 28,
                shopAct: 1,
                name: "Tainted Ring",
                description: "It looks unappealing, but you feel ever so slightly stronger with it on",
                price: 400,
                isComponent: false,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 29,
                shopAct: 1,
                name: "Crystal Ball",
                description: "Unfortunately you're no mystic to use this",
                price: 500,
                isComponent: false,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 30,
                shopAct: 1,
                name: "Encouraging Blood",
                description: "This potion had a strange metal taste, but you cannot deny its effects",
                price: 500,
                isComponent: false,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 31,
                shopAct: 1,
                name: "Strange stone tablet",
                description: "It contains ancient power, though much of it has left",
                price: 600,
                isComponent: false,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 32,
                shopAct: 2,
                name: "Nightmare Catcher",
                description: "You feel you can sleep easier with this around",
                price: 800,
                isComponent: false,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 33,
                shopAct: 2,
                name: "Liquid Heart",
                description: "This potion isn't fully liquid, but it's best not to question it",
                price: 1000,
                isComponent: false,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 34,
                shopAct: 2,
                name: "Strange stone sphere",
                description: "A man of myths has to push a similar but larger sphere uphill for eternity",
                price: 800,
                isComponent: false,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 35,
                shopAct: 3,
                name: "Ritual Quill",
                description: "You use it to draw symbols more precisely without wasting blood",
                price: 1200,
                isComponent: false,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 36,
                shopAct: 3,
                name: "Mask of Contempt",
                description: "You'll look suspicious and people will avoid you, but its worth the power",
                price: 1000,
                isComponent: false,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 37,
                shopAct: 4,
                name: "Eye of Interites",
                description: "The prophet's eye... It still watches",
                price: 2000,
                isComponent: false,
                FinalRitualRequirement: true
                ),

            new SingleItem(
                id: 38,
                shopAct: 2,
                name: "Animal Skull",
                description: "It's very likely cursed",
                price: 750,
                isComponent: false,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 39,
                shopAct: 3,
                name: "Fanged Skull",
                description: "Is it a vampire skull? Can't say for sure",
                price: 1500,
                isComponent: false,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 40,
                shopAct: 2,
                name: "Tainted Chalice",
                description: "Do not drink from this... Seriously",
                price: 1250,
                isComponent: false,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 41,
                shopAct: 3,
                name: "Holy Water",
                description: "It burns you every time, but you feel more human afterwards",
                price: 2000,
                isComponent: false,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 42,
                shopAct: 3,
                name: "Medium binding rune",
                description: "A strong rune, carved into stone",
                price: 0,
                isComponent: true,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 43,
                shopAct: 4,
                name: "Lantern with the Eternal Flame",
                description: "A holy lantern, containing a piece of the Eternal Flame within. It burns with resolve",
                price: 4000,
                isComponent: true,
                FinalRitualRequirement: true
                ),

            new SingleItem(
                id: 44,
                shopAct: 4,
                name: "Accursed Star",
                description: "A star shaped out of dark steel containing many sacrificed souls. Its gaze is piercing",
                price: 4000,
                isComponent: true,
                FinalRitualRequirement: true
                ),

            new SingleItem(
                id: 45,
                shopAct: 3,
                name: "Thorn Ring",
                description: "A ring with a very questionable design",
                price: 1000,
                isComponent: false,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 46,
                shopAct: 4,
                name: "Thorn Crown",
                description: "It holds no holy power at all",
                price: 2000,
                isComponent: true,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 47,
                shopAct: 4,
                name: "Phoenix Feather",
                description: "The immortal bird's feather attached to a necklace",
                price: 2500,
                isComponent: false,
                FinalRitualRequirement: false
                ),

            new SingleItem(
                id: 48,
                shopAct: 4,
                name: "Dragon Orb",
                description: "Merely being in its proximity strengthens you",
                price: 3000,
                isComponent: false,
                FinalRitualRequirement: false
                )
        };

    static readonly Dictionary<int, SingleItem> lookup = BuildLookup();

    static Dictionary<int, SingleItem> BuildLookup()
    {
        var dict = new Dictionary<int, SingleItem>();
        foreach (var item in allItems) dict[item.id] = item;
        return dict;
    }

    public static SingleItem Get(int id) => lookup[id];
}
