using UnityEngine;

public class EconomyManager : MonoBehaviour
{
    public static EconomyManager Instance;

    [Header("Economy Settings")]
    public int currentMoney = 100;

    [Header("Refund Rates (Upgradeable)")]
    public float nodeRefundRate = 0.5f;
    public float itemRefundRate = 0.5f;

    private void Awake() { Instance = this; }

    private void Start() { UpdateUI(); }

    public void RefreshUI() { UpdateUI(); }

    public void AddMoney(int amount)
    {
        currentMoney += amount;
        UpdateUI();
    }

    public bool SpendMoney(int amount)
    {
        if (currentMoney >= amount)
        {
            currentMoney -= amount;
            UpdateUI();
            return true;
        }
        return false;
    }
    private void UpdateUI() { UIManager.Instance.UpdateMoney(currentMoney); }
}