using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TypeSmallAnimal : MonoBehaviour
{
    [SerializeField] Button[] choices;
    [SerializeField] GamePlayLogic logic;

    static readonly string[] labels =
    {
        "Spawn a cat",
        "Spawn a small dog",
        "Spawn a rabbit",
        "Spawn a hamster",
        "Spawn a squirrel",
        "Spawn a small fish",
        "Spawn a tortoise",
        "Spawn a depressed bird"
    };

    static readonly RitualTypeSmallCreature[] creatures =
    {
        RitualTypeSmallCreature.Cat,
        RitualTypeSmallCreature.SmallDog,
        RitualTypeSmallCreature.Rabbit,
        RitualTypeSmallCreature.Hamster,
        RitualTypeSmallCreature.Squirrel,
        RitualTypeSmallCreature.SmallFish,
        RitualTypeSmallCreature.Tortoise,
        RitualTypeSmallCreature.DepressedBird
    };

    private void OnEnable()
    {
        logic.StopSacrifice = true;
        for (int i = 0; i < choices.Length && i < creatures.Length; i++)
        {
            RitualTypeSmallCreature creature = creatures[i];
            choices[i].GetComponentInChildren<TMP_Text>().text = labels[i];
            choices[i].onClick.RemoveAllListeners();
            choices[i].onClick.AddListener(() => Choose(creature));
        }
    }

    private void OnDisable()
    {
        logic.StopSacrifice = false;
    }

    void Choose(RitualTypeSmallCreature creature)
    {
        logic.MadeRitual(creature);
        this.gameObject.SetActive(false);
    }
}
