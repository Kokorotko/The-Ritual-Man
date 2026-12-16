using UnityEngine;
using System.Collections.Generic;

public class SingleItem
{
    public int id;
    public int shopAct;
    public string name;
    public string description;
    public int price;

    public SingleItem(int id, int shopAct, string name, string description, int price)
    {
        this.id = id;
        this.shopAct = shopAct;
        this.name = name;
        this.description = description;
        this.price = price;
    }
}

public static class Items
{
    public static readonly SingleItem[] allItems =
    {
            new SingleItem(
                id: 1,
                shopAct: 1,
                name: "Candle",
                description: "A small but useful candle",
                price: 10
                ),

            new SingleItem(
                id: 2,
                shopAct: 1,
                name: "Small dark stone",
                description: "A dark stone akin to a pebble",
                price: 20
                ),

            new SingleItem(
                id: 3,
                shopAct: 1,
                name: "Small binding rune",
                description: "A rune carved into a small stone",
                price: 0
                ),

            new SingleItem(
                id: 4,
                shopAct: 1,
                name: "Small health potion",
                description: "A potion restoring about 200 ml of blood",
                price: 50
                ),

            new SingleItem(
                id: 5,
                shopAct: 2,
                name: "Eyeball",
                description: "An eyeball, one could swear it's still looking",
                price: 100
                ),

            new SingleItem(
                id: 6,
                shopAct: 2,
                name: "Mark of the Sins",
                description: "A Mark of the Seven Deadly Sins, highly dangerous.",
                price: 500
                ),

            new SingleItem(
                id: 7,
                shopAct: 2,
                name: "Rat",
                description: "A trapped rat, squirming with life",
                price: 50
                ),

            new SingleItem(
                id: 8,
                shopAct: 2,
                name: "Pinch of Diamond Dust",
                description: "A tiny bit of a diamond, ground into a fine dust",
                price: 250
                ),

            new SingleItem(
                id: 9,
                shopAct: 2,
                name: "Emerald",
                description: "A green gemstone",
                price: 300
                ),

            new SingleItem(
                id: 10,
                shopAct: 2,
                name: "Candle-fitted Skull",
                description: "A skull changed into a candle holder along with its candle",
                price: 100
                ),

            new SingleItem(
                id: 11,
                shopAct: 2,
                name: "Silver Ingot",
                description: "A bar of silver",
                price: 200
                ),

            new SingleItem(
                id: 12,
                shopAct: 2,
                name: "Pot of Royal Honey",
                description: "A highly delicious and addicting pot of honey",
                price: 250
                ),

            new SingleItem(
                id: 13,
                shopAct: 3,
                name: "Drop of Demonic Blood",
                description: "A drop of blood from those not of this world",
                price: 2500
                ),

            new SingleItem(
                id: 14,
                shopAct: 3,
                name: "Bloodthirsty Maggot",
                description: "A mutated maggot, thirsting for blood",
                price: 300
                ),

            new SingleItem(
                id: 15,
                shopAct: 3,
                name: "Gold Ingot",
                description: "A bar of gold",
                price: 350
                ),

            new SingleItem(
                id: 16,
                shopAct: 4,
                name: "¨Dark Steel Ingot",
                description: "A bar of dark steel",
                price: 500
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
