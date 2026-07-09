using System.IO;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;

    private string saveFilePath;

    private void Awake()
    {
        Instance = this;
        saveFilePath = Application.persistentDataPath + "/factory_save.json";
    }

    private void Start()
    {
        if (MainMenuManager.ShouldLoadSaveOnStart)
        {
            Debug.Log("[Auto Load] Triggered from main menu, initializing factory...");
            LoadGame();

            MainMenuManager.ShouldLoadSaveOnStart = false;
        }
    }

    public void SaveGame()
    {
        GameSaveData data = new GameSaveData();

        if (EconomyManager.Instance != null) data.savedMoney = EconomyManager.Instance.currentMoney;
        if (MilestoneManager.Instance != null)
        {
            data.savedMilestoneIndex = MilestoneManager.Instance.currentMilestoneIndex;
            data.savedMilestoneProgress = MilestoneManager.Instance.currentAmount;
        }
        for (int x = 0; x < GridManager.Instance.width; x++)
        {
            for (int y = 0; y < GridManager.Instance.height; y++)
            {
                Node currentNode = GridManager.Instance.GetNodeAt(x, y);
                if (currentNode != null)
                {
                    NodeSaveData nodeData = new NodeSaveData
                    {
                        gridX = x,
                        gridY = y,
                        outputDirection = currentNode.outputDirection,
                        nodeIdentifier = currentNode.GetType().Name
                    };

                    if (currentNode is DrawerNode drawer)
                    {
                        nodeData.currentAmount = drawer.currentAmount;
                        nodeData.storedItemName = drawer.storedItemName;
                    }

                    else if (currentNode is GeneratorNode generator)
                    {
                        nodeData.specificItemTarget = generator.itemToGenerate;
                    }

                    data.savedNodes.Add(nodeData);
                }
            }
        }

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(saveFilePath, json);

        Debug.Log($"[Save Successful] Game saved to: {saveFilePath}");
    }

    public void LoadGame()
    {
        if (!File.Exists(saveFilePath))
        {
            Debug.LogWarning("[Load Warning] Save file not found, starting new game.");
            return;
        }

        string json = File.ReadAllText(saveFilePath);
        GameSaveData data = JsonUtility.FromJson<GameSaveData>(json);

        if (GridManager.Instance != null) GridManager.Instance.ClearAll();

        // 1. Load Economy Data
        if (EconomyManager.Instance != null)
        {
            EconomyManager.Instance.AddMoney(data.savedMoney - EconomyManager.Instance.currentMoney);
            EconomyManager.Instance.RefreshUI();
        }

        // 2. Load Milestone Data and Refresh UI
        if (MilestoneManager.Instance != null)
        {
            MilestoneManager.Instance.currentMilestoneIndex = data.savedMilestoneIndex;
            MilestoneManager.Instance.currentAmount = data.savedMilestoneProgress;
            MilestoneManager.Instance.RefreshUI();
        }

        // 3. Load Nodes
        foreach (NodeSaveData nodeData in data.savedNodes)
        {
            Node prefabToSpawn = GetPrefabByIdentifier(nodeData.nodeIdentifier);
            if (prefabToSpawn != null)
            {
                Vector3 spawnPos = GridManager.Instance.CellToWorld(nodeData.gridX, nodeData.gridY);
                GridManager.Instance.PlaceNode(spawnPos, prefabToSpawn, nodeData.outputDirection);

                Node spawnedNode = GridManager.Instance.GetNodeAt(nodeData.gridX, nodeData.gridY);
                if (spawnedNode is DrawerNode drawer)
                {
                    drawer.currentAmount = nodeData.currentAmount;
                    drawer.storedItemName = nodeData.storedItemName;
                    drawer.storedItemValue = 10;
                }
                else if (spawnedNode is GeneratorNode generator)
                {
                    generator.itemToGenerate = nodeData.specificItemTarget;
                }
            }
        }

        Debug.Log("[Load Successful] Factory loaded!");
    }

    private Node GetPrefabByIdentifier(string identifier)
    {
        PlayerController pc = FindAnyObjectByType<PlayerController>();
        if (pc == null) return null;

        switch (identifier)
        {
            case "GeneratorNode": return pc.generatorPrefab;
            case "PathNode": return pc.pathPrefab;
            case "CollectorNode": return pc.collectorPrefab;
            case "ProcessorNode": return pc.processorPrefab;
            case "SplitterNode": return pc.splitterPrefab;
            case "FilterNode": return pc.filterPrefab;
            case "MergerNode": return pc.mergerPrefab;
            case "DrawerNode": return pc.drawerPrefab;
            case "ThermalGeneratorNode": return pc.thermalGeneratorPrefab;
            default: return null;
        }
    }
}