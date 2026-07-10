using System.Collections.Generic;
using UnityEngine;

public class ItemManager : MonoBehaviour
{
    public static ItemManager Instance;

    [Header("Master Item Registry")]
    public List<ItemData> allGameItems = new List<ItemData>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public List<string> GetFilterableItemNames()
    {
        List<string> filterableNames = new List<string>();

        foreach (ItemData item in allGameItems)
        {
            if (item != null && item.canBeFiltered)
            {
                filterableNames.Add(item.itemName);
            }
        }

        return filterableNames;
    }
}