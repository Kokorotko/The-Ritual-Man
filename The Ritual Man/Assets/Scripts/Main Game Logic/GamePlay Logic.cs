using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GamePlayLogic : MonoBehaviour
{

    #region State Variables
    int gold;
    int maxBloodValue;
    int currentBloodValue;
    int currentDay;
    int currentHealthValue;
    int maxHealthValue;
    int healingValueAtNight;
    bool gameOver = false;

    int sacrificeDamage;
    float sacrificeMultiplier;
    bool specialSacrificeAvailable;

    public UIManager UIManager;

    int Gold { 
        get { return gold; } 
        set 
        {
            if (value < 0) value = 0;
            gold = value; 
            UIManager.UpdateGoldValue(gold); 
        }
    }

    int MaxBloodValue { 
        get { return maxBloodValue; } 
        set 
        {
            if (value < 0) return;
            maxBloodValue = value; 
            UIManager.UpdateBloodValue(CurrentBloodValue, maxBloodValue); 
        }
    }

    int CurrentBloodValue { 
        get { return currentBloodValue; } 
        set 
        {
            if (value < 0) value = 0;
            if (value > MaxBloodValue) value = MaxBloodValue;
            currentBloodValue = value; 
            UIManager.UpdateBloodValue(currentBloodValue, MaxBloodValue); 
        }
    }

    int CurrentDay { 
        get { return currentDay; } 
        set 
        { 
            currentDay = value; 
            UIManager.UpdateDay(currentDay); 
        }
    }

    int CurrentHealthValue { 
        get { return currentHealthValue; } 
        set 
        {
            if (value <= 0)
            {
                value = 0;
                UIManager.UpdateHealth(currentHealthValue, MaxHealthValue);
                gameOver = true;
                UIManager.GameOver();
            }
            if (value > MaxHealthValue) value = MaxHealthValue;
            currentHealthValue = value; 
            UIManager.UpdateHealth(currentHealthValue, MaxHealthValue); 
        }
    }

    int MaxHealthValue { 
        get { return maxHealthValue; } 
        set 
        { 
            maxHealthValue = value; 
            UIManager.UpdateHealth(CurrentHealthValue, maxHealthValue); 
        }
    }

    int HealingValueAtNight { 
        get { return healingValueAtNight; } 
        set 
        { 
            if (value < 0) value = 0;
            if (value > MaxHealthValue) value = MaxHealthValue;
            healingValueAtNight = value; 
        }
    }

    #endregion

    private void Start()
    {
        gameOver = false;

    }

    private void Update()
    {
        if (gameOver) return;
    }

    public void Sacrifice()
    {
        if (specialSacrificeAvailable) //Sacrifices most health possible without dying or to fill up the cauldron
        {
            int numberToSacrifice = (int)Mathf.Max((MaxBloodValue - currentBloodValue) * sacrificeMultiplier, MaxHealthValue - currentHealthValue - 1);
            currentBloodValue += (int)(numberToSacrifice * sacrificeMultiplier);
            currentHealthValue -= numberToSacrifice;
            return;
        }
        //Normal sacrifice
        currentBloodValue += (int)(sacrificeDamage * sacrificeMultiplier);
        currentHealthValue -= sacrificeDamage;
    }
}
