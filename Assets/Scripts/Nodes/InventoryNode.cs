using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class InventorySlot
{
    public string itemName;
    public int count;
    public int itemValue;
}

public class InventoryNode : Node
{
    [Header("Capacity Settings")]
    public int maxItemType = 5;
    public int maxCountPerItem = 64;

    [Header("Filtered Output Ports")]
    public string forwardFilter = "";
    public string rightFilter = "";
    public string leftFilter = "";

    [Header("Inventory Content")]
    public List<InventorySlot> storedItems = new List<InventorySlot>();

    private Direction baseDirection;
    private Direction rightDirection;
    private Direction leftDirection;
    private bool initialized = false;

    public override void ProcessTick()
    {
        if (!initialized)
        {
            baseDirection = outputDirection;
            rightDirection = GetRightTurn(baseDirection);
            leftDirection = GetLeftTurn(baseDirection);
            initialized = true;
        }

        if (currentItem != null)
        {
            AddItemToInventory(currentItem);
            currentItem = null;
            if (itemIndicator != null) itemIndicator.gameObject.SetActive(false);
        }

        Vector2Int behindOffset = -GetDirectionVector(baseDirection);
        Vector2Int targetPos = gridPosition + behindOffset;
        Node incoming = GridManager.Instance.GetNodeAt(targetPos.x, targetPos.y);

        if (incoming != null && incoming.CanProvideItemTo(baseDirection))
        {
            Item potentialItem = incoming.TakeItem(baseDirection);

            if (CanAcceptItem(potentialItem.itemName))
            {
                ReceiveItem(potentialItem, incoming.transform.position);
            }
            else
            {
                incoming.ReceiveItem(potentialItem, incoming.transform.position);
            }
        }
    }

    public override bool CanProvideItemTo(Direction requestedDir)
    {
        string filter = GetFilterForDirection(requestedDir);

        if (string.IsNullOrEmpty(filter)) return false;

        return storedItems.Exists(s => s.itemName == filter && s.count > 0);
    }

    public override Item TakeItem(Direction requestedDir)
    {
        string filter = GetFilterForDirection(requestedDir);
        InventorySlot slot = storedItems.Find(s => s.itemName == filter);

        if (slot != null && slot.count > 0)
        {
            slot.count--;
            Item extractedItem = new Item(slot.itemName, slot.itemValue);

            if (slot.count == 0) storedItems.Remove(slot);

            return extractedItem;
        }
        return null;
    }

    private string GetFilterForDirection(Direction dir)
    {
        if (dir == baseDirection) return forwardFilter;
        if (dir == rightDirection) return rightFilter;
        if (dir == leftDirection) return leftFilter;
        return "";
    }

    private bool CanAcceptItem(string itemName)
    {
        InventorySlot existingSlot = storedItems.Find(s => s.itemName == itemName);
        if (existingSlot != null)
        {
            return existingSlot.count < maxCountPerItem;
        }
        return storedItems.Count < maxItemType;
    }

    private void AddItemToInventory(Item item)
    {
        InventorySlot existingSlot = storedItems.Find(s => s.itemName == item.itemName);
        if (existingSlot != null)
        {
            existingSlot.count++;
        }
        else
        {
            storedItems.Add(new InventorySlot { itemName = item.itemName, count = 1, itemValue = item.value });
        }
    }

    public override bool HasItem() => currentItem != null;

    public override bool IsValidOutputDirection(Direction dir)
    {
        if (dir == baseDirection) return !string.IsNullOrEmpty(forwardFilter);
        if (dir == rightDirection) return !string.IsNullOrEmpty(rightFilter);
        if (dir == leftDirection) return !string.IsNullOrEmpty(leftFilter);
        return false;
    }

    public override int CalculateTotalItemValue()
    {
        int totalValue = 0;

        if (currentItem != null)
        {
            totalValue += currentItem.value;
        }

        foreach (var slot in storedItems)
        {
            totalValue += (slot.count * slot.itemValue);
        }

        return totalValue;
    }

    private Direction GetRightTurn(Direction current) { switch (current) { case Direction.Up: return Direction.Right; case Direction.Right: return Direction.Down; case Direction.Down: return Direction.Left; case Direction.Left: return Direction.Up; default: return Direction.Right; } }
    private Direction GetLeftTurn(Direction current) { switch (current) { case Direction.Up: return Direction.Left; case Direction.Left: return Direction.Down; case Direction.Down: return Direction.Right; case Direction.Right: return Direction.Up; default: return Direction.Left; } }
}