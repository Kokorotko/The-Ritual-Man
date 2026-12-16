using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BookManager : MonoBehaviour
{
    [SerializeField] Rituals rituals;
    SingleRitual[] allRitualsForBook;
    [SerializeField] Button nextButton;
    [SerializeField] Button prevButton;
    [SerializeField] Button leftButton;
    [SerializeField] Button rightButton;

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

    int CurrentPage
    {
        get { return currentPage; }
        set
        {
            if (value < 0) value = 0;
            currentPage = value;
        }
    }

    // One "page" here is a spread of two rituals (left + right).
    int PageCount => allRitualsForBook == null ? 0 : (allRitualsForBook.Length + 1) / 2;

    public void AddRitual(SingleRitual[] allRitualsForBook)
    {
        this.allRitualsForBook = allRitualsForBook;
        UpdatePage(0);
    }

    public void NextPage()
    {
        if (CurrentPage + 1 >= PageCount) return;
        UpdatePage(CurrentPage + 1);
    }

    public void PreviousPage()
    {
        if (CurrentPage <= 0) return;
        UpdatePage(CurrentPage - 1);
    }

    static Sprite LoadSprite(int id)
    {
        string path = "Ritual Symbols/abstract-" + id.ToString("000");   // -> "Ritual Symbols/abstract-001"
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
                   costLeft, flavourTextLeft, pageLeft, leftIndex);

        //right (missing when the book has an odd number of rituals)
        bool hasRight = rightIndex < allRitualsForBook.Length && allRitualsForBook[rightIndex] != null;
        SetRightPageActive(hasRight);
        if (hasRight)
        {
            ShowRitual(allRitualsForBook[rightIndex], imageRight, ritualNameRight, ingredientsRight,
                       costRight, flavourTextRight, pageRight, rightIndex);
        }

        // Buttons always follow the current page, so they can't get out of sync.
        prevButton.gameObject.SetActive(page > 0);
        nextButton.gameObject.SetActive(page < PageCount - 1);
    }

    void ShowRitual(SingleRitual ritual, Image image, TMP_Text nameText, TMP_Text ingredientsText,
                    TMP_Text costText, TMP_Text flavourText, TMP_Text pageText, int pageNumber)
    {
        Sprite sprite = LoadSprite(ritual.sprite);
        image.sprite = sprite;
        image.enabled = sprite != null;     // no white box when the sprite is missing

        nameText.text = ritual.name;

        var ingredients = new StringBuilder();
        if (ritual.itemRequirements != null)
        {
            foreach (ItemRequirements itemreq in ritual.itemRequirements)
                ingredients.AppendLine($"{itemreq.amount}x {itemreq.item.name}");   // append, don't overwrite
        }
        ingredientsText.text = "Ingredients: " + ingredients;

        costText.text = "Blood: " + ritual.bloodRequirements.ToString() + " ml";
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