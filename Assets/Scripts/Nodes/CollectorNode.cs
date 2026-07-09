using UnityEngine;

public class CollectorNode : Node
{
    public override void ProcessTick()
    {
        if (!IsPowered()) return;

        if (HasItem())
        {
            currentItem = null;
            if (itemIndicator != null) itemIndicator.gameObject.SetActive(false);
        }

        Vector2Int[] checkOffsets = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
        Direction[] requiredDirs = { Direction.Down, Direction.Up, Direction.Right, Direction.Left };

        for (int i = 0; i < 4; i++)
        {
            Vector2Int neighborPos = gridPosition + checkOffsets[i];
            Node neighbor = GridManager.Instance.GetNodeAt(neighborPos.x, neighborPos.y);

            if (neighbor != null && neighbor.IsValidOutputDirection(requiredDirs[i]))
            {
                if (neighbor.CanProvideItemTo(requiredDirs[i]))
                {
                    Item pulledItem = neighbor.TakeItem(requiredDirs[i]);
                    EconomyManager.Instance.AddMoney(pulledItem.value);

                    if (MilestoneManager.Instance != null)
                        MilestoneManager.Instance.OnItemCollected(pulledItem.itemName);

                    ReceiveItem(pulledItem, neighbor.transform.position);
                    break;
                }
            }
        }
    }
}