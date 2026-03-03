using UnityEngine;
using TMPro;

public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager instance;

    [Header("UI Reference")]
    public TMP_Text medalDisplay; // Drag your top-right counter text here

    [Header("Debug")]
    public int currentMedals = 0;

    void Awake()
    {
        // Singleton pattern: This ensures only one Bank exists
        if (instance == null) instance = this;
        else Destroy(gameObject);

        LoadCurrency();
    }

    // Call this when you finish a deed: CurrencyManager.instance.AddMedals(1);
    public void AddMedals(int amount)
    {
        currentMedals += amount;
        UpdateUI();
        SaveCurrency();
    }

    // Call this when buying: CurrencyManager.instance.SpendMedals(50);
    public bool SpendMedals(int amount)
    {
        if (currentMedals >= amount)
        {
            currentMedals -= amount;
            UpdateUI();
            SaveCurrency();
            return true; // Purchase Successful
        }
        else
        {
            Debug.Log("Not enough Medals!");
            return false; // Purchase Failed
        }
    }

    void UpdateUI()
    {
        if (medalDisplay != null)
            medalDisplay.text = currentMedals.ToString();
    }

    void SaveCurrency()
    {
        PlayerPrefs.SetInt("SunflowerMedals", currentMedals);
        PlayerPrefs.Save();
    }

    void LoadCurrency()
    {
        currentMedals = PlayerPrefs.GetInt("SunflowerMedals", 0); // Default is 0
        UpdateUI();
    }

    // Cheat function for testing
    [ContextMenu("Give 100 Medals")]
    public void CheatMoney()
    {
        AddMedals(100);
    }
}
