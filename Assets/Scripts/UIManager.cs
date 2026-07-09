using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Economy Interface")]
    public TextMeshProUGUI moneyText;
    public string currencySymbol = "$";

    [Header("Power Interface")]
    public TextMeshProUGUI powerText;
    public string powerUnit = "W";
    public Color normalPowerColor = Color.white;
    public Color WarningPowerColor = Color.red;

    [Header("Milestone Interface")]
    public TextMeshProUGUI milestoneTitleText;
    public TextMeshProUGUI milestoneProgressText;
    public Slider milestoneSlider;

    private void Awake() { Instance = this; }

    public void UpdateMoney(int amount)
    {
        if (moneyText != null)
            moneyText.text = "Money: " + currencySymbol + amount;
    }

    public void UpdatePower(int currentDraw, int maxCapacity)
    {
        if (powerText != null)
        {
            powerText.text = $"Power: {currentDraw}{powerUnit} / {maxCapacity}{powerUnit}";
            powerText.color = currentDraw > maxCapacity ? WarningPowerColor : normalPowerColor;
        }
    }

    public void UpdateMilestone(string title, int current, int target)
    {
        if (milestoneTitleText != null) milestoneTitleText.text = title;
        if (milestoneProgressText != null) milestoneProgressText.text = $"{current} / {target}";

        if (milestoneSlider != null && target > 0)
        {
            milestoneSlider.value = (float)current / target;
        }
    }
}