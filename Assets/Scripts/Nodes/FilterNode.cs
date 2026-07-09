using UnityEngine;

public class FilterNode : Node
{
    [Header("Filter Settings")]
    public string targetItemName = "Steel";

    private Direction baseDirection;
    private Direction rightDirection;
    private bool initialized = false;

    public override void ProcessTick()
    {
        if (!initialized)
        {
            baseDirection = outputDirection;
            rightDirection = GetRightTurn(baseDirection);
            initialized = true;
        }

        if (!HasItem())
        {
            Vector2Int behindOffset = -GetDirectionVector(baseDirection);
            Vector2Int targetPos = gridPosition + behindOffset;
            Node incoming = GridManager.Instance.GetNodeAt(targetPos.x, targetPos.y);

            if (incoming != null && incoming.CanProvideItemTo(baseDirection))
            {
                ReceiveItem(incoming.TakeItem(baseDirection), incoming.transform.position);

                if (currentItem.itemName == targetItemName)
                {
                    outputDirection = rightDirection;
                }
                else
                {
                    outputDirection = baseDirection;
                }
            }
        }
    }

    private Direction GetRightTurn(Direction current)
    {
        switch (current)
        {
            case Direction.Up: return Direction.Right;
            case Direction.Right: return Direction.Down;
            case Direction.Down: return Direction.Left;
            case Direction.Left: return Direction.Up;
            default: return Direction.Right;
        }
    }
}