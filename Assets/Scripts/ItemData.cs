using UnityEngine;

[CreateAssetMenu(fileName = "NewItemData", menuName = "Automata/Item Data")]
public class ItemData : ScriptableObject
{
    public string itemName;
    public bool canBeFiltered = true;
    public int itemValue = 10;

    public void OnValidate()
    {
        if (string.IsNullOrWhiteSpace(itemName))
            itemName = name;

        ItemManager itemManager = FindAnyObjectByType<ItemManager>();
        if(!itemManager.allGameItems.Contains(this))
            itemManager.allGameItems.Add(this);
    }
}