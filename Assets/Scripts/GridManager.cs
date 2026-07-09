using UnityEngine;

public class GridManager : MonoBehaviour
{
    [Header("Grid Settings")]
    public int width = 10;
    public int height = 10;
    public float cellSize = 1f;

    private Node[,] gridArray;
    private Vector3 offset;

    public static GridManager Instance;
    private void Awake() { Instance = this; }

    void Start()
    {
        gridArray = new Node[width, height];

        float offsetX = (width * cellSize) / 2f;
        float offsetY = (height * cellSize) / 2f;
        offset = new Vector3(-offsetX, -offsetY, 0f);
    }

    public Node GetNodeAt(int x, int y)
    {
        if (x >= 0 && x < width && y >= 0 && y < height) return gridArray[x, y];
        return null;
    }

    public Vector2Int WorldToCell(Vector3 worldPosition)
    {
        Vector3 localPos = worldPosition - offset;

        int x = Mathf.FloorToInt(localPos.x / cellSize);
        int y = Mathf.FloorToInt(localPos.y / cellSize);

        return new Vector2Int(x, y);
    }

    public Vector3 CellToWorld(int x, int y)
    {
        return new Vector3(x * cellSize + (cellSize / 2f), y * cellSize + (cellSize / 2f), 0) + offset;
    }

    public bool PlaceNode(Vector3 clickPosition, Node nodePrefab, Direction buildDirection)
    {
        Vector2Int cellPos = WorldToCell(clickPosition);

        if (cellPos.x >= 0 && cellPos.x < width && cellPos.y >= 0 && cellPos.y < height)
        {
            if (gridArray[cellPos.x, cellPos.y] == null)
            {
                Vector3 spawnPos = CellToWorld(cellPos.x, cellPos.y);
                Node newNode = Instantiate(nodePrefab, spawnPos, Quaternion.identity);

                newNode.gridPosition = cellPos;
                newNode.outputDirection = buildDirection;

                float angle = 0f;
                switch (buildDirection)
                {
                    case Direction.Up: angle = 90f; break;
                    case Direction.Left: angle = 180f; break;
                    case Direction.Down: angle = 270f; break;
                }
                newNode.transform.rotation = Quaternion.Euler(0, 0, angle);

                gridArray[cellPos.x, cellPos.y] = newNode;
                return true;
            }
        }
        return false;
    }
    public void RemoveNode(Vector3 clickPosition)
    {
        Vector2Int cellPos = WorldToCell(clickPosition);

        if (cellPos.x >= 0 && cellPos.x < width && cellPos.y >= 0 && cellPos.y < height)
        {
            Node nodeToRemove = gridArray[cellPos.x, cellPos.y];

            if (nodeToRemove != null)
            {
                int refundAmount = Mathf.RoundToInt(nodeToRemove.cost * EconomyManager.Instance.nodeRefundRate);

                int totalItemValue = nodeToRemove.CalculateTotalItemValue();
                if (totalItemValue > 0)
                {
                    refundAmount += Mathf.RoundToInt(totalItemValue * EconomyManager.Instance.itemRefundRate);
                }

                if (refundAmount > 0)
                {
                    EconomyManager.Instance.AddMoney(refundAmount);
                    Debug.Log($"Node removed. Refund received: ${refundAmount}");
                }

                Destroy(nodeToRemove.gameObject);
                gridArray[cellPos.x, cellPos.y] = null;
            }
        }
    }
    public void ClearAll()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (gridArray[x, y] != null)
                {
                    Destroy(gridArray[x, y].gameObject);
                    gridArray[x, y] = null;
                }
            }
        }
    }
}