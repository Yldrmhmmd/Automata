using UnityEngine;

public class SplitterNode : Node
{
    private Direction baseDirection;
    private Direction[] outputCycle;
    private int currentCycleIndex = 0;
    private bool initialized = false;

    public override void ProcessTick()
    {
        if (!initialized)
        {
            baseDirection = outputDirection;
            Direction rightDir = GetRightTurn(baseDirection);
            Direction leftDir = GetLeftTurn(baseDirection);
            outputCycle = new Direction[] { baseDirection, rightDir, leftDir };

            CycleToNextValidOutput();
            initialized = true;
        }

        if (HasItem())
        {
            CycleToNextValidOutput();
            return;
        }

        if (!HasItem())
        {
            Vector2Int behindOffset = -GetDirectionVector(baseDirection);
            Vector2Int targetPos = gridPosition + behindOffset;
            Node incoming = GridManager.Instance.GetNodeAt(targetPos.x, targetPos.y);

            if (incoming != null && incoming.CanProvideItemTo(baseDirection))
            {
                ReceiveItem(incoming.TakeItem(baseDirection), incoming.transform.position);
            }
        }
    }

    public override Item TakeItem(Direction requestedDir)
    {
        Item temp = base.TakeItem(requestedDir);
        CycleToNextValidOutput();
        return temp;
    }

    private void CycleToNextValidOutput()
    {
        for (int i = 0; i < 3; i++)
        {
            currentCycleIndex = (currentCycleIndex + 1) % 3;
            Direction checkDir = outputCycle[currentCycleIndex];

            if (IsValidOutput(checkDir))
            {
                outputDirection = checkDir;
                return;
            }
        }

        currentCycleIndex = (currentCycleIndex + 1) % 3;
        outputDirection = outputCycle[currentCycleIndex];
    }

    private bool IsValidOutput(Direction dir)
    {
        Vector2Int offset = GetDirectionVector(dir);
        Vector2Int targetPos = gridPosition + offset;
        Node neighbor = GridManager.Instance.GetNodeAt(targetPos.x, targetPos.y);

        if (neighbor != null && neighbor.outputDirection != GetOppositeDirection(dir))
        {
            return true;
        }
        return false;
    }

    private Direction GetOppositeDirection(Direction dir)
    {
        switch (dir) { case Direction.Up: return Direction.Down; case Direction.Down: return Direction.Up; case Direction.Left: return Direction.Right; case Direction.Right: return Direction.Left; default: return Direction.Down; }
    }
    private Direction GetRightTurn(Direction current)
    {
        switch (current) { case Direction.Up: return Direction.Right; case Direction.Right: return Direction.Down; case Direction.Down: return Direction.Left; case Direction.Left: return Direction.Up; default: return Direction.Right; }
    }
    private Direction GetLeftTurn(Direction current)
    {
        switch (current) { case Direction.Up: return Direction.Left; case Direction.Left: return Direction.Down; case Direction.Down: return Direction.Right; case Direction.Right: return Direction.Up; default: return Direction.Left; }
    }
}