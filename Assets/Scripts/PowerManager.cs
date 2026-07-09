using UnityEngine;

public class PowerManager : MonoBehaviour
{
    public static PowerManager Instance;

    [Header("Powerline Settings")]
    public int totalCapacity = 0;
    public int totalDraw = 0;

    private void Awake() { Instance = this; }

    private void Start()
    {
        UpdatePowerState();
    }

    public void AddCapacity(int amount) { totalCapacity += amount; UpdatePowerState(); }
    public void RemoveCapacity(int amount) { totalCapacity -= amount; UpdatePowerState(); }

    public void AddDraw(int amount) { totalDraw += amount; UpdatePowerState(); }
    public void RemoveDraw(int amount) { totalDraw -= amount; UpdatePowerState(); }

    public bool IsGridStable()
    {
        return totalCapacity >= totalDraw;
    }

    private void UpdatePowerState()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdatePower(totalDraw, totalCapacity);
        }
    }
}