using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class NodeUIManager : MonoBehaviour
{
    public static NodeUIManager Instance;

    [Header("UI Panels")]
    public GameObject mainPanel;

    [Header("Text Components")]
    public TextMeshProUGUI nodeTitleText;
    public TextMeshProUGUI nodeDetailsText;

    [Header("Filter Components")]
    public TMP_Dropdown filterDropdown;

    private Node targetNode;
    private bool isUpdatingDetails = false;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (mainPanel != null) mainPanel.SetActive(false);
        if (filterDropdown != null)
        {
            filterDropdown.onValueChanged.AddListener(OnFilterValueChanged);
            filterDropdown.gameObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (isUpdatingDetails && targetNode != null)
        {
            RefreshDynamicDetails();
        }
    }

    public void ShowPanel(Node node)
    {
        targetNode = node;
        if (mainPanel != null) mainPanel.SetActive(true);

        nodeTitleText.text = node.GetType().Name.Replace("Node", "");
        if (filterDropdown != null) filterDropdown.gameObject.SetActive(false);
        isUpdatingDetails = false;

        // Polymorphic UI routing
        if (node is DrawerNode)
        {
            isUpdatingDetails = true;
        }
        else if (node is InventoryNode)
        {
            isUpdatingDetails = true;
        }
        else if (node is GeneratorNode generator)
        {
            nodeDetailsText.text = $"Generated Item: {generator.itemToGenerate}\nStatus: Active";
        }
        else if (node is FilterNode filter)
        {
            nodeDetailsText.text = "Logistic Filter\nSelect item target to pass:";
            SetupFilterDropdown(filter);
        }
        else
        {
            nodeDetailsText.text = "Factory Component\nStatus: Operational";
        }
    }

    public void HidePanel()
    {
        targetNode = null;
        isUpdatingDetails = false;
        if (mainPanel != null) mainPanel.SetActive(false);
    }

    private void RefreshDynamicDetails()
    {
        if (targetNode is DrawerNode drawer)
        {
            string itemName = string.IsNullOrEmpty(drawer.storedItemName) ? "Empty" : drawer.storedItemName;
            nodeDetailsText.text = $"Stored: {itemName}\nAmount: {drawer.currentAmount}";
        }
        else if (targetNode is InventoryNode inventory)
        {
            int totalItemCount = 0;
            foreach (InventorySlot slot in inventory.storedItems)
            {
                totalItemCount += slot.count;
            }

            nodeDetailsText.text = $"Item Types: {inventory.storedItems.Count} / {inventory.maxItemType}\n" +
                                   $"Total Items: {totalItemCount}";
        }
    }

    private void SetupFilterDropdown(FilterNode filter)
    {
        if (filterDropdown == null || ItemManager.Instance == null) return;

        filterDropdown.gameObject.SetActive(true);
        filterDropdown.ClearOptions();

        List<string> options = new List<string>();
        options.AddRange(ItemManager.Instance.GetFilterableItemNames());
        filterDropdown.AddOptions(options);

        int currentIndex = options.IndexOf(filter.targetItemName);
        filterDropdown.value = (currentIndex != -1) ? currentIndex : 0;
    }

    private void OnFilterValueChanged(int index)
    {
        if (targetNode is FilterNode filter && filterDropdown != null)
        {
            filter.targetItemName = filterDropdown.options[index].text;
        }
    }
}