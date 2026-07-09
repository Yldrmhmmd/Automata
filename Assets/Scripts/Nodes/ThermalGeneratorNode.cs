using UnityEngine;

public class ThermalGeneratorNode : Node
{
    [Header("Thermal Generator Settings")]
    public string fuelItemName = "Coal";
    public int powerGeneration = 50;
    public int burnTicksPerFuel = 10;

    private int currentBurnTime = 0;
    private bool isGenerating = false;

    public override void ProcessTick()
    {
        if (currentBurnTime <= 0 && isGenerating)
            StopGenerating();

        if (currentBurnTime <= 0)
        {
            Vector2Int behindOffset = -GetDirectionVector(outputDirection);
            Vector2Int targetPos = gridPosition + behindOffset;
            Node incoming = GridManager.Instance.GetNodeAt(targetPos.x, targetPos.y);

            if (incoming != null && incoming.CanProvideItemTo(outputDirection))
            {
                Item potentialFuel = incoming.TakeItem(outputDirection);

                if (potentialFuel != null && potentialFuel.itemName == fuelItemName)
                {
                    ReceiveItem(potentialFuel, incoming.transform.position);
                    currentBurnTime = burnTicksPerFuel;
                    if (!isGenerating) StartGenerating();
                }
                else
                {
                    Debug.LogWarning($"[NODE AT {gridPosition} REFUSED] Incoming: '{potentialFuel.itemName}', Expected: '{fuelItemName}'");
                    incoming.ReceiveItem(potentialFuel, incoming.transform.position);
                }
            }
        }

        if (currentBurnTime > 0)
        {
            currentBurnTime--;

            if (currentItem != null && currentBurnTime < burnTicksPerFuel - 1)
            {
                currentItem = null;
                if (itemIndicator != null) itemIndicator.gameObject.SetActive(false);
            }
        }
    }

    private void StartGenerating()
    {
        isGenerating = true;
        if (PowerManager.Instance != null)
            PowerManager.Instance.AddCapacity(powerGeneration);
    }

    private void StopGenerating()
    {
        isGenerating = false;
        if (PowerManager.Instance != null)
            PowerManager.Instance.RemoveCapacity(powerGeneration);
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        if (isGenerating && PowerManager.Instance != null)
            PowerManager.Instance.RemoveCapacity(powerGeneration);
    }

    public override bool IsValidOutputDirection(Direction dir) => false;
    public override bool CanProvideItemTo(Direction requestedDir) => false;
}