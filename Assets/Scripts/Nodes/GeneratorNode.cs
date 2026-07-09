using UnityEngine;

public class GeneratorNode : Node
{
    public string itemToGenerate = "Iron";
    public int itemValue = 10;

    public override void ProcessTick()
    {
        if (!IsPowered()) return;

        if (!HasItem())
        {
            Item newItem = new Item(itemToGenerate, itemValue);
            ReceiveItem(newItem, transform.position);
        }
    }
}