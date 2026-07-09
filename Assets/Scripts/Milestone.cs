using UnityEngine;

[CreateAssetMenu(fileName = "New Milestone", menuName = "Automata/Milestone")]
public class Milestone : ScriptableObject
{
    [Header("Target Settings")]
    public string milestoneName;
    public string targetItemName;
    public int targetAmount;

    // TODO: Unlockable nodes feature can be implemented in the future if needed
    // [Header("Unlocks")]
    // public Node[] unlockedNodes; 
}