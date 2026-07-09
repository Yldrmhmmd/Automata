using UnityEngine;

public class DrawerNode : Node
{
    [Header("Drawer Capacity Settings")]
    public int maxCapacity = 512;
    public int currentAmount = 0;

    [Header("Memory")]
    public string storedItemName = "";
    public int storedItemValue = 0;

    public override bool HasItem()
    {
        return currentItem != null || currentAmount > 0;
    }

    public override bool CanProvideItemTo(Direction requestedDir)
    {
        return HasItem() && isReadyToExport && outputDirection == requestedDir;
    }

    public override void ProcessTick()
    {
        if (currentItem != null)
        {
            currentAmount++;
            currentItem = null;
            if (itemIndicator != null) itemIndicator.gameObject.SetActive(false);
        }

        Vector2Int behindOffset = -GetDirectionVector(outputDirection);
        Vector2Int targetPos = gridPosition + behindOffset;
        Node incoming = GridManager.Instance.GetNodeAt(targetPos.x, targetPos.y);

        if (incoming != null && incoming.CanProvideItemTo(outputDirection))
        {
            Item potentialItem = incoming.TakeItem(outputDirection);

            if ((currentAmount == 0 || storedItemName == potentialItem.itemName) && currentAmount < maxCapacity)
            {
                if (currentAmount == 0)
                {
                    storedItemName = potentialItem.itemName;
                    storedItemValue = potentialItem.value;
                }

                ReceiveItem(potentialItem, incoming.transform.position);
            }
            else
            {
                incoming.ReceiveItem(potentialItem, incoming.transform.position);
            }
        }
    }

    public override void PostTick()
    {
        isReadyToExport = currentAmount > 0;
    }

    public override Item TakeItem(Direction requestedDir)
    {
        if (currentAmount > 0)
        {
            currentAmount--;
            Item extractedItem = new Item(storedItemName, storedItemValue);

            if (currentAmount == 0)
            {
                storedItemName = "";
                storedItemValue = 0;
            }

            isReadyToExport = currentAmount > 0;

            return extractedItem;
        }
        return null;
    }

    public override int CalculateTotalItemValue()
    {
        int totalValue = 0;

        if (currentItem != null)
        {
            totalValue += currentItem.value;
        }

        if (currentAmount > 0)
        {
            totalValue += (currentAmount * storedItemValue);
        }

        return totalValue;
    }
}