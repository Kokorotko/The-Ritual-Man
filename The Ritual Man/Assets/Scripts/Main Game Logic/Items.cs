using UnityEngine;

public class SingleItem
{
    int id;
    int shopAct;
    string name;
    string description;
    int price;

    public SingleItem(int id, int shopAct, string name, string description, int price)
    {
        this.id = id;
        this.shopAct = shopAct;
        this.name = name;
        this.description = description;
        this.price = price;
    }
}

public class Items : MonoBehaviour
{
    SingleItem[] allItems =
    {
            new SingleItem(
                id: 1,
                shopAct: 1,
                name: "Candle",
                description: "A small but usefull candle",
                price: 10
                ),
        };
}
