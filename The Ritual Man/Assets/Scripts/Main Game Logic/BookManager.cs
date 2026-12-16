using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BookManager : MonoBehaviour
{
    [SerializeField] Rituals rituals;
    SingleRitual[] allRitualsForBook;
    [SerializeField] Button nextButton;
    [SerializeField] Button prevButton;
    [SerializeField] Button leftButton;
    [SerializeField] Button rightButton;

    [SerializeField] GameObject buttonDecision;

    [SerializeField] Button leftRitualButton;
    [SerializeField] Button rightRitualButton;
    [SerializeField] GamePlayLogic logic;
    [SerializeField] SoundEffectMananger soundEffectMananger;
    [SerializeField] UIManager UImanager;
    TypeSmallAnimal smallCreaturePicker;

    //page right
    [SerializeField] Image imageRight;
    [SerializeField] TMP_Text ritualNameRight;
    [SerializeField] TMP_Text ingredientsRight;
    [SerializeField] TMP_Text costRight;
    [SerializeField] TMP_Text flavourTextRight;
    [SerializeField] TMP_Text pageRight;

    //page left
    [SerializeField] Image imageLeft;
    [SerializeField] TMP_Text ritualNameLeft;
    [SerializeField] TMP_Text ingredientsLeft;
    [SerializeField] TMP_Text costLeft;
    [SerializeField] TMP_Text flavourTextLeft;
    [SerializeField] TMP_Text pageLeft;

    int currentPage = 0;
    NameOfRitual decisionWaiting;

    int CurrentPage
    {
        get { return currentPage; }
        set
        {
            if (value < 0) value = 0;
            currentPage = value;
        }
    }

    // One "page" here is a spread of two rituals (left + right)
    int PageCount => allRitualsForBook == null ? 0 : (allRitualsForBook.Length + 1) / 2;

    public void AddRitual(SingleRitual[] allRitualsForBook)
    {
        this.allRitualsForBook = allRitualsForBook;
        UpdatePage(0);
    }

    public void RitualClickedLeft()
    {
        RitualClicked(CurrentPage * 2);
    }

    public void RitualClickedRight()
    {
        RitualClicked(CurrentPage * 2 + 1);
    }

    void RitualClicked(int index)
    {
        if (logic == null)
        {
            Debug.Log("GamePlayLogic not set in BookManager");
            return;
        }
        NameOfRitual ritual = allRitualsForBook[index].type;
        this.gameObject.SetActive(false);
        switch (ritual)
        {
            case NameOfRitual.RitualOfAlignment:
            case NameOfRitual.RitualOfMajorHealing:
            case NameOfRitual.RitualOfMinorHealing:
            case NameOfRitual.DetectionOfCurse:
            case NameOfRitual.DetectionOfMinorPoison:
                {
                    decisionWaiting = ritual;
                    buttonDecision.SetActive(true); //make decision
                    break;
                }
            case NameOfRitual.TheSummoningOfSmallCreature:
                {
                    if (smallCreaturePicker == null) smallCreaturePicker = FindAnyObjectByType<TypeSmallAnimal>(FindObjectsInactive.Include);
                    if (smallCreaturePicker != null) smallCreaturePicker.gameObject.SetActive(true);
                    else logic.MadeRitual(ritual);
                    break;
                }
            default:
                {
                    logic.MadeRitual(ritual);
                    break;
                }
        }         
    }

    void Say(string text)
    {
        UImanager.StartCoroutine(UImanager.TypeWriter(text));
    }

    public void DecisionClickHuman()
    {
        buttonDecision.SetActive(false);
        logic.MadeRitual(decisionWaiting);
    }

    public void DecisionClickSelf()
    {
        buttonDecision.SetActive(false);
        if (decisionWaiting == NameOfRitual.RitualOfAlcoholism) return;
        logic.PayRitualCost(decisionWaiting);
        switch (decisionWaiting)
        {
            case NameOfRitual.RitualOfAlignment:
            {
                    if (logic.Aligment > 20) Say("You see the candle light up the whole room with blue fire");
                    else if (logic.Aligment > 10) Say("You see the candle light up in a nice small blue fire ");
                    else if (logic.Aligment < -20) Say("You see the candle light up the whole room with red fire");
                    else if (logic.Aligment < -10) Say("You see the candle light up in a nice small red fire");
                    else Say("Nothing happened...");
                    break;
            }
            case NameOfRitual.RitualOfMajorHealing:
                {
                    logic.CurrentHealthValue += 40;
                    break;
                }
            case NameOfRitual.RitualOfMinorHealing:
                {
                    logic.CurrentHealthValue += 20;
                    break;
                }
            case NameOfRitual.DetectionOfCurse:
                {
                    if (PlayerPrefs.HasKey("Animal Skull") || PlayerPrefs.HasKey("Fanged Skull") || PlayerPrefs.HasKey("Thorn Ring") || PlayerPrefs.HasKey("Thorn Skull")) Say("You detect a curse on yourself. Must be out of your items.");
                    else Say("You dont detect any curses.");
                    break;
                }
            case NameOfRitual.DetectionOfMinorPoison:
                {
                    Say("You are not poisoned...yet.");
                    break;
                }
        }
        decisionWaiting = NameOfRitual.RitualOfAlcoholism; //sum bullshit
    }

    public void NextPage()
    {
        if (CurrentPage + 1 >= PageCount) return;
        soundEffectMananger.PlaySoundEffect(SoundEffectMananger.SoundEffect.BookPageTurn, true);
        UpdatePage(CurrentPage + 1);
    }

    public void PreviousPage()
    {
        if (CurrentPage <= 0) return;
        soundEffectMananger.PlaySoundEffect(SoundEffectMananger.SoundEffect.BookPageTurn, true);
        UpdatePage(CurrentPage - 1);
    }

    static Sprite LoadSprite(int id)
    {
        string path = "Ritual Symbols/abstract-" + id.ToString("000");   // "Ritual Symbols/abstract-001"
        Sprite s = Resources.Load<Sprite>(path);
        if (s == null) Debug.LogWarning("Sprite not found: " + path);
        return s;
    }

    public void UpdatePage(int page)
    {
        if (allRitualsForBook == null || allRitualsForBook.Length == 0) return;

        page = Mathf.Clamp(page, 0, PageCount - 1);
        CurrentPage = page;

        int leftIndex = page * 2;
        int rightIndex = leftIndex + 1;

        //left
        ShowRitual(allRitualsForBook[leftIndex], imageLeft, ritualNameLeft, ingredientsLeft,
                   costLeft, flavourTextLeft, pageLeft, leftRitualButton, leftIndex);

        //right (missing when the book has an odd number of rituals)
        bool hasRight = rightIndex < allRitualsForBook.Length && allRitualsForBook[rightIndex] != null;
        SetRightPageActive(hasRight);
        if (hasRight)
        {
            ShowRitual(allRitualsForBook[rightIndex], imageRight, ritualNameRight, ingredientsRight,
                       costRight, flavourTextRight, pageRight,rightRitualButton, rightIndex);
        }

        // Buttons always follow the current page, so they can't get out of sync.
        prevButton.gameObject.SetActive(page > 0);
        nextButton.gameObject.SetActive(page < PageCount - 1);
    }

    private void OnEnable()
    {
        logic.StopSacrifice = true;
        UpdatePage(0);
    }

    private void OnDisable()
    {
        logic.StopSacrifice = false;
    }

    void ShowRitual(SingleRitual ritual, Image image, TMP_Text nameText, TMP_Text ingredientsText,
                    TMP_Text costText, TMP_Text flavourText, TMP_Text pageText, Button ritualButton, int pageNumber)
    {
        Sprite sprite = LoadSprite(ritual.sprite);
        image.sprite = sprite;
        image.enabled = sprite != null;     // no white box when the sprite is missing
        ritualButton.enabled = true;

        nameText.text = ritual.name;

        var ingredients = new StringBuilder();
        bool hasAllRequiredItems = true;
        if (ritual.itemRequirements != null)
        {
            foreach (ItemRequirements itemreq in ritual.itemRequirements)
            {
                if (!InventoryManager.CheckIfItemInInventory(itemreq))
                {
                    hasAllRequiredItems = false;
                }
                ingredients.AppendLine($"{itemreq.amount}x {itemreq.item.name}");   // append, don't overwrite
            }
        }
        ingredientsText.text = "Ingredients: " + ingredients;
        if (!hasAllRequiredItems)
        {
            ingredientsText.color = Color.red;
            ritualButton.enabled = false;
        }
        else ingredientsText.color = Color.white;

        costText.text = "Blood: " + ritual.bloodRequirements.ToString() + " ml";
        if (logic.CurrentBloodValue < ritual.bloodRequirements - logic.bloodRitualBonus)
        {
            costText.color = Color.red;
            ritualButton.enabled = false;
        }
        else
        {
            costText.color = Color.white;
        }
        flavourText.text = ritual.description;
        pageText.text = (pageNumber+1).ToString();      // add +1 here for 1-based page numbers
    }

    void SetRightPageActive(bool active)
    {
        imageRight.gameObject.SetActive(active);
        ritualNameRight.gameObject.SetActive(active);
        ingredientsRight.gameObject.SetActive(active);
        costRight.gameObject.SetActive(active);
        flavourTextRight.gameObject.SetActive(active);
        pageRight.gameObject.SetActive(active);
    }
}