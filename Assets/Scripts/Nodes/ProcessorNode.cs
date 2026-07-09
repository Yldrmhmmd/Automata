using System.Text;
using UnityEngine;

public class ProcessorNode : Node
{
    [Header("İşleme Ayarları")]
    public string outputItemName = "Çelik";
    public int valueMultiplier = 3;
    public int processingTicks = 2;

    private int currentProcessingTime = 0;

    public override void ProcessTick()
    {
        if (!IsPowered()) return;

        if (HasItem() && currentProcessingTime >= processingTicks) return;

        if (HasItem() && currentProcessingTime < processingTicks)
        {
            currentProcessingTime++;

            if (currentProcessingTime >= processingTicks)
            {
                currentItem.itemName = outputItemName;
                currentItem.value *= valueMultiplier;

                // TODO:  "itemIndicator" color
            }
            return;
        }

        Vector2Int behindOffset = -GetDirectionVector(outputDirection);
        Vector2Int inputPos = gridPosition + behindOffset;

        Node incomingNode = GridManager.Instance.GetNodeAt(inputPos.x, inputPos.y);

        if (incomingNode != null && incomingNode.HasItem() && incomingNode.isReadyToExport && incomingNode.outputDirection == this.outputDirection)
        {
            ReceiveItem(incomingNode.TakeItem(outputDirection), incomingNode.transform.position);
            currentProcessingTime = 0;
        }
    }

    public override void PostTick()
    {
        if (HasItem() && currentProcessingTime >= processingTicks)
        {
            isReadyToExport = true;
        }
        else
        {
            isReadyToExport = false;
        }
    }
}