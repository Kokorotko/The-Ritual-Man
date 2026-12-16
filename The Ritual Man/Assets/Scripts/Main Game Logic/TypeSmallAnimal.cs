using TMPro;
using UnityEngine;
using UnityEngine.AdaptivePerformance.Provider;
using UnityEngine.UI;

public class TypeSmallAnimal : MonoBehaviour
{
    [SerializeField] Button[] choices;
    [SerializeField] GamePlayLogic logic;

    private void OnEnable()
    {
        choices[0].GetComponentInChildren<TMP_Text>().text = "Spawn a cat";
        choices[0].onClick.AddListener(() => ButtonClickedOther());
        choices[1].GetComponentInChildren<TMP_Text>().text = "Spawn a small dog";
        choices[1].onClick.AddListener(() => ButtonClickedOther());
        choices[2].GetComponentInChildren<TMP_Text>().text = "Spawn a rabbit";
        choices[2].onClick.AddListener(() => ButtonClickedOther());
        choices[3].GetComponentInChildren<TMP_Text>().text = "Spawn a hamster";
        choices[3].onClick.AddListener(() => ButtonClickedOther());
        choices[4].GetComponentInChildren<TMP_Text>().text = "Spawn a squirrel";
        choices[4].onClick.AddListener(() => ButtonClickedOther());
        choices[5].GetComponentInChildren<TMP_Text>().text = "Spawn a small fish";
        choices[5].onClick.AddListener(() => ButtonClickedOther());
        choices[6].GetComponentInChildren<TMP_Text>().text = "Spawn a tortoise";
        choices[6].onClick.AddListener(() => ButtonClickedOther());
        choices[7].GetComponentInChildren<TMP_Text>().text = "Spawn a depressed bird";
        choices[7].onClick.AddListener(() => ButtonClickedDepressedBird());
    }

    public void ButtonClickedDepressedBird()
    {
        logic.MadeRitual(RitualTypeSmallCreature.DepressedBird);
        this.gameObject.SetActive(false);
    }

    public void ButtonClickedOther()
    {
        logic.MadeRitual(RitualTypeSmallCreature.Cat);
        this.gameObject.SetActive(false);
    }
}