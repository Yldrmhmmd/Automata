using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class NodeSaveData
{
    public int gridX;
    public int gridY;
    public Direction outputDirection;
    public string nodeIdentifier;

    public int currentAmount;
    public string storedItemName;

    public string specificItemTarget;
}

[System.Serializable]
public class GameSaveData
{
    public int savedMoney;
    public int savedMilestoneIndex;
    public int savedMilestoneProgress;
    public List<NodeSaveData> savedNodes = new List<NodeSaveData>();
}