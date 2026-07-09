using System.Collections.Generic;
using UnityEngine;

public class MergerNode : Node
{
    private int lastPulledIndex = 0;

    public override void ProcessTick()
    {
        if (HasItem()) return;

        Vector2Int[] checkOffsets = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
        Direction[] requiredDirs = { Direction.Down, Direction.Up, Direction.Right, Direction.Left };

        List<(Node node, Direction dir)> inputs = new List<(Node, Direction)>();

        for (int i = 0; i < 4; i++)
        {
            if (checkOffsets[i] == GetDirectionVector(outputDirection)) continue;

            Vector2Int neighborPos = gridPosition + checkOffsets[i];
            Node neighbor = GridManager.Instance.GetNodeAt(neighborPos.x, neighborPos.y);

            if (neighbor != null && neighbor.IsValidOutputDirection(requiredDirs[i]))
            {
                inputs.Add((neighbor, requiredDirs[i]));
            }
        }

        if (inputs.Count == 0) return;

        for (int i = 0; i < inputs.Count; i++)
        {
            int checkIndex = (lastPulledIndex + 1 + i) % inputs.Count;
            var input = inputs[checkIndex];

            if (input.node.CanProvideItemTo(input.dir))
            {
                ReceiveItem(input.node.TakeItem(input.dir), input.node.transform.position);
                lastPulledIndex = checkIndex;
                break;
            }
        }
    }
}