using UnityEngine;
using System.Collections.Generic;

public class MilestoneManager : MonoBehaviour
{
    public static MilestoneManager Instance;

    [Header("Target List (Scriptable Objects)")]
    public List<Milestone> milestones;
    public int currentMilestoneIndex = 0;

    public int currentAmount = 0;

    private void Awake() { Instance = this; }

    private void Start() { UpdateUI(); }

    public void RefreshUI() { UpdateUI();  }

    public void OnItemCollected(string itemName)
    {
        if (currentMilestoneIndex >= milestones.Count) return;

        Milestone currentMilestone = milestones[currentMilestoneIndex];

        if (itemName == currentMilestone.targetItemName && currentAmount < currentMilestone.targetAmount)
        {
            currentAmount++;
            UpdateUI();

            if (currentAmount >= currentMilestone.targetAmount)
                CompleteMilestone();
        }
    }

    private void UpdateUI()
    {
        if (UIManager.Instance != null)
        {
            if (currentMilestoneIndex < milestones.Count)
            {
                Milestone current = milestones[currentMilestoneIndex];
                UIManager.Instance.UpdateMilestone(current.milestoneName, currentAmount, current.targetAmount);
            }
            else
                UIManager.Instance.UpdateMilestone("All Milestones Complete!", 1, 1);
        }
    }

    private void CompleteMilestone()
    {
        Milestone completed = milestones[currentMilestoneIndex];
        Debug.Log($"[MILESTONE COMPLETE] {completed.milestoneName}");

        // TODO: unlockable nodes feature can be implemented in the future if needed

        currentMilestoneIndex++;
        currentAmount = 0;

        UpdateUI();
    }
}