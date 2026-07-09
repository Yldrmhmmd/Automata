using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerController : MonoBehaviour
{
    public GridManager gridManager;

    [Header("Node Prefabs")]
    public Node generatorPrefab;
    public Node pathPrefab;
    public Node collectorPrefab;
    public Node processorPrefab;
    public Node splitterPrefab;
    public Node mergerPrefab;
    public Node filterPrefab;
    public Node drawerPrefab;
    public Node inventoryPrefab;
    public Node thermalGeneratorPrefab;

    [Header("Preview (Ghost)")]
    public Transform ghostObject;
    public GameObject ghostIndicator;

    private Node selectedPrefab;
    private int currentCost = 0;
    private Direction currentDirection = Direction.Right;
    private string pendingItemToGenerate = "";

    private void Start()
    {
        selectedPrefab = null;
        if (ghostObject != null) ghostObject.gameObject.SetActive(false);
    }

    void Update()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            if (ghostObject != null && ghostObject.gameObject.activeSelf) ghostObject.gameObject.SetActive(false);
            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            selectedPrefab = null;
            if (ghostObject != null) ghostObject.gameObject.SetActive(false);
        }

        float scrollDelta = -Input.mouseScrollDelta.y;
        if (scrollDelta > 0f)
        {
            switch (currentDirection)
            {
                case Direction.Up: currentDirection = Direction.Right; break;
                case Direction.Right: currentDirection = Direction.Down; break;
                case Direction.Down: currentDirection = Direction.Left; break;
                case Direction.Left: currentDirection = Direction.Up; break;
            }
        }
        else if (scrollDelta < 0f)
        {
            switch (currentDirection)
            {
                case Direction.Up: currentDirection = Direction.Left; break;
                case Direction.Left: currentDirection = Direction.Down; break;
                case Direction.Down: currentDirection = Direction.Right; break;
                case Direction.Right: currentDirection = Direction.Up; break;
            }
        }

        if (ghostObject != null && selectedPrefab != null)
        {
            if (!ghostObject.gameObject.activeSelf) ghostObject.gameObject.SetActive(true);

            if (selectedPrefab.GetComponent<CollectorNode>() != null)
                ghostIndicator.gameObject.SetActive(false);
            else
                ghostIndicator.gameObject.SetActive(true);

            float angle = 0f;
            switch (currentDirection)
            {
                case Direction.Right: angle = 0f; break;
                case Direction.Up: angle = 90f; break;
                case Direction.Left: angle = 180f; break;
                case Direction.Down: angle = 270f; break;
            }
            ghostObject.rotation = Quaternion.Euler(0, 0, angle);

            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePos.z = 0f;
            Vector2Int cellPos = gridManager.WorldToCell(mousePos);
            ghostObject.position = gridManager.CellToWorld(cellPos.x, cellPos.y);
        }
        else if (ghostObject != null && selectedPrefab == null)
        {
            if (ghostObject.gameObject.activeSelf) ghostObject.gameObject.SetActive(false);
        }

        // --- 1. Left Click: Build ---
        if (Input.GetMouseButtonDown(0) && selectedPrefab != null)
        {
            if (EconomyManager.Instance.currentMoney >= currentCost)
            {
                Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                mousePos.z = 0f;
                Vector2Int cellPos = gridManager.WorldToCell(mousePos);

                if (gridManager.PlaceNode(mousePos, selectedPrefab, currentDirection))
                {
                    EconomyManager.Instance.SpendMoney(currentCost);

                    Node newlyPlacedNode = gridManager.GetNodeAt(cellPos.x, cellPos.y);
                    if (newlyPlacedNode is GeneratorNode generator)
                    {
                        generator.itemToGenerate = pendingItemToGenerate;
                    }
                }
            }
            else
            {
                Debug.Log("Not enough money!");
            }
        }

        // --- 2. Right Click: Remove ---
        if (Input.GetMouseButtonDown(1))
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePos.z = 0f;

            gridManager.RemoveNode(mousePos);
        }

        // --- 3. Middle Click: REPLACE ---
        if (Input.GetMouseButtonDown(2) && selectedPrefab != null)
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePos.z = 0f;
            Vector2Int cellPos = gridManager.WorldToCell(mousePos);

            Node existingNode = gridManager.GetNodeAt(cellPos.x, cellPos.y);

            if (existingNode != null)
            {
                if (EconomyManager.Instance.currentMoney >= currentCost)
                {
                    Direction oldDirection = existingNode.outputDirection;

                    gridManager.RemoveNode(mousePos);

                    if (gridManager.PlaceNode(mousePos, selectedPrefab, oldDirection))
                    {
                        EconomyManager.Instance.SpendMoney(currentCost);

                        Node newlyPlacedNode = gridManager.GetNodeAt(cellPos.x, cellPos.y);
                        if (newlyPlacedNode is GeneratorNode generator)
                        {
                            generator.itemToGenerate = pendingItemToGenerate;
                        }
                    }
                }
                else
                {
                    Debug.Log("Not enough money to replace!");
                }
            }
        }
    }

    public void SelectGenerator(string itemToGenerate) { selectedPrefab = generatorPrefab; currentCost = generatorPrefab.cost; pendingItemToGenerate = itemToGenerate; }
    public void SelectPath() { selectedPrefab = pathPrefab; currentCost = pathPrefab.cost; }
    public void SelectCollector() { selectedPrefab = collectorPrefab; currentCost = collectorPrefab.cost; }
    public void SelectProcessor() { selectedPrefab = processorPrefab; currentCost = processorPrefab.cost; }
    public void SelectSplitter() { selectedPrefab = splitterPrefab; currentCost = splitterPrefab.cost; }
    public void SelectFilter() { selectedPrefab = filterPrefab; currentCost = filterPrefab.cost; }
    public void SelectMerger() { selectedPrefab = mergerPrefab; currentCost = mergerPrefab.cost; }
    public void SelectDrawer() { selectedPrefab = drawerPrefab; currentCost = drawerPrefab.cost; }
    public void SelectInventory() { selectedPrefab = inventoryPrefab; currentCost = inventoryPrefab.cost; }
    public void SelectThermalGenerator() { selectedPrefab = thermalGeneratorPrefab; currentCost = thermalGeneratorPrefab.cost; }
}