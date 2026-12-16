using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class EndingLogic : MonoBehaviour
{

    [SerializeField] TMP_Text mainText;
    [SerializeField] TMP_Text ending;
    [SerializeField] TMP_Text stats;
    [SerializeField] SoundEffectMananger soundEffectMananger;


    void Start()
    {
        mainText.text = "";
        ending.text = "";
        stats.text = "";
        StartCoroutine(EndingCutscene());
    }

    IEnumerator EndingCutscene()
    {
        int alignment = PlayerPrefs.GetInt("Aligment", 0); // 20+ good, -20 bad, other neutral
        int ritualDone = PlayerPrefs.GetInt("FinalRitual", 0); //0 == ran out of time, 1 == summoned, 2 == good
        int daysSpent = PlayerPrefs.GetInt("Day", 31) - 1;
        int goldTotal = PlayerPrefs.GetInt("GoldTotal", 0);
        int potionsUsed = PlayerPrefs.GetInt("PotionsUsed", 0);
        int bloodShed = PlayerPrefs.GetInt("BloodShed", 0);
        GameManager.ResetProgressKeepSettings();
        yield return new WaitForSeconds(1f);
        if (ritualDone == 0)
        {
            if (alignment > 20)
            {
                yield return TypeWriterEnding("You ran out of time. The demon has already arrived. You were the first on their list, since you posed a big threat to an evil presence like themselves. You did not survive. You did not even stand a chance. Of the small number of people who survived, you remained the hero, the first to try to defend the village. Your memory shall live on for generations.", mainText);
                yield return new WaitForSeconds(1f);
                yield return TypeWriterEnding("Bad Ending", ending);
                yield return new WaitForSeconds(1f);
            }
            else if (alignment < -20)
            {
                yield return TypeWriterEnding("You ran out of time. The demon has already arrived. You were the first on their list, but not for the reason you thought. You offered to join forces and destroy the village. You succeeded. And still, the demon killed you. You had no purpose for them. You died a long, painful death, alone.", mainText);
                yield return new WaitForSeconds(1f);
                yield return TypeWriterEnding("Alone Ending", ending);
                yield return new WaitForSeconds(1f);
            }
            else
            {
                yield return TypeWriterEnding("You ran out of time. The demon has already arrived. But you did not care, and neither did they. You moved to another village, continuing your journey and trying to make a living. Because that is all that really matters, doesn't it?", mainText);
                yield return new WaitForSeconds(1f);
                yield return TypeWriterEnding("Neutral Ending", ending);
                yield return new WaitForSeconds(1f);
            }
        }
        else if (ritualDone == 1)
        {
            if (alignment > 20)
            {
                yield return TypeWriterEnding("You summoned a demon with your own hands. The demon was confused. You were a good soul, a good person... They still killed you, because why wouldn't they? After your death, they massacred the village. Of the small number of people who survived, nobody knew where you went. But you weren't forgotten. You remained in memory for generations as the best dark ritual mage of your time.", mainText);
                yield return new WaitForSeconds(1f);
                yield return TypeWriterEnding("Evil Hero Ending", ending);
                yield return new WaitForSeconds(1f);
            }
            else if (alignment < -20)
            {
                yield return TypeWriterEnding("You summoned a demon with your own hands. The demon was happy. Pleased. You two went and massacred the village, then went for the entire kingdom. Legends say you became possessed by the demon, who granted you their powers. Nobody knows where you are now, but people are still scared of you, and will be for a long time.", mainText);
                yield return new WaitForSeconds(1f);
                yield return TypeWriterEnding("Demon Ending", ending);
                yield return new WaitForSeconds(1f);
            }
            else
            {
                yield return TypeWriterEnding("You summoned a demon with your own hands. The demon killed you and went on to slaughter the entire village. But the demon was inevitably defeated by the royal guard. You weren't remembered. Nobody knew you were the one who summoned them. You became a nobody very quickly.", mainText);
                yield return new WaitForSeconds(1f);
                yield return TypeWriterEnding("Forgotten Ending", ending);
                yield return new WaitForSeconds(1f);
            }
        }
        else if (ritualDone == 2)
        {
            if (alignment > 20)
            {
                yield return TypeWriterEnding("You performed a ritual to seal the demon. You became the hero of the village and of the entire kingdom. The king himself thanked you and offered you a job in the royal guard as their ritualist. You lived a pretty good and happy life. The kingdom is forever thankful for your services.", mainText);
                yield return new WaitForSeconds(1f);
                yield return TypeWriterEnding("Good Ending", ending);
                yield return new WaitForSeconds(1f);
            }
            else if (alignment < -20)
            {
                yield return TypeWriterEnding("You performed a ritual to seal the demon. But the people had turned against you out of fear. What if you could summon even Satan himself? They killed you out of spite. You were crucified and remained as a symbol of their strength...", mainText);
                yield return new WaitForSeconds(1f);
                yield return TypeWriterEnding("Fallen Angel Ending", ending);
                yield return new WaitForSeconds(1f);
            }
            else
            {
                yield return TypeWriterEnding("You performed a ritual to seal the demon. But nobody knew. Everyone thought the demon had vanished. You still sold your services to the townsfolk, with no thank you, nothing. You were just a normal dark mage doing your job until the day you died.", mainText);
                yield return new WaitForSeconds(1f);
                yield return TypeWriterEnding("Unknown Hero Ending", ending);
                yield return new WaitForSeconds(1f);
            }
        }
        else
        {
            yield return TypeWriterEnding("Invalid ending.", mainText);
            yield return null;
        }
        string alignmentText = "Neutral";
        if (alignment > 20) { alignmentText = "Good"; }
        if (alignment < -20) { alignmentText = "Bad"; }
        yield return TypeWriterEnding("Days spent: " + daysSpent + Environment.NewLine +
                            "Gold received: " + goldTotal + Environment.NewLine +
                            "Potions used: " + potionsUsed + Environment.NewLine +
                            "Alignment: " + alignmentText + Environment.NewLine +
                            "Blood shed: " + bloodShed, stats);
        yield return new WaitForSeconds(5f);
        SceneManager.LoadScene("Main Menu");
    }

    public void SkipEnding()
    {
        Debug.Log("Ending Skipped");
        SceneManager.LoadScene("Main Menu");
    }

    private IEnumerator TypeWriterEnding(string text, TMP_Text main)
    {
        main.text = "";
        soundEffectMananger.TextWritingSFX(true);
        foreach (char c in text)
        {
            main.text += c;
            if (c == '.')
            {
                soundEffectMananger.TextWritingSFX(false);
                yield return new WaitForSeconds(1f);
                soundEffectMananger.TextWritingSFX(true);
            }
            else if (c == ',')
            {
                soundEffectMananger.TextWritingSFX(false);
                yield return new WaitForSeconds(0.5f);
                soundEffectMananger.TextWritingSFX(true);
            }
            else if (c == ':')
            {
                soundEffectMananger.TextWritingSFX(false);
                yield return new WaitForSeconds(2f);
                soundEffectMananger.TextWritingSFX(true);
            }
            else yield return new WaitForSeconds(0.05f);
        }
        soundEffectMananger.TextWritingSFX(false);
    }
}

