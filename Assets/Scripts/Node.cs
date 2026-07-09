using UnityEngine;

public enum Direction { Up, Down, Left, Right }

public class Node : MonoBehaviour
{
    [HideInInspector] public Vector2Int gridPosition;
    public Direction outputDirection = Direction.Right;
    
    [Header("Economy")]
    public int cost;

    [Header("Energy")]
    public int powerCost = 0;
    [HideInInspector] public bool hasPower = true;

    [Header("Items")]
    public Transform itemIndicator;
    [HideInInspector] public bool isReadyToExport = false;
    protected Item currentItem;
    
    protected Vector3 lerpStartPos;
    protected float lerpTimer;

    protected virtual void OnEnable() 
    { 
        TickManager.OnTick += ProcessTick; 
        TickManager.OnPostTick += PostTick; 
    }
    protected virtual void OnDisable() 
    { 
        TickManager.OnTick -= ProcessTick; 
        TickManager.OnPostTick -= PostTick; 
    }
    protected virtual void Start()
    {
        if (powerCost > 0 && PowerManager.Instance != null)
            PowerManager.Instance.AddDraw(powerCost);
    }

    public virtual void ProcessTick() { }

    public virtual void PostTick()
    {
        if (HasItem()) isReadyToExport = true;
    }

    protected virtual void Update()
    {
        if (HasItem() && itemIndicator != null)
        {
            if (lerpTimer < TickManager.Instance.tickInterval)
            {
                lerpTimer += Time.deltaTime;
                float t = lerpTimer / TickManager.Instance.tickInterval;
                itemIndicator.position = Vector3.Lerp(lerpStartPos, transform.position, t);
            }
            else
            {
                itemIndicator.position = transform.position;
            }
        }
    }

    public virtual bool HasItem() => currentItem != null;

    public virtual bool IsPowered()
    {
        if (powerCost == 0) return true;

        return hasPower && PowerManager.Instance.IsGridStable();
    }

    public virtual bool IsValidOutputDirection(Direction dir) => outputDirection == dir;

    public virtual bool CanProvideItemTo(Direction requestedDir)
    {
        return HasItem() && isReadyToExport && IsValidOutputDirection(requestedDir);
    }

    public virtual int CalculateTotalItemValue()
    {
        if (currentItem != null)
        {
            return currentItem.value;
        }
        return 0;
    }

    public virtual Item TakeItem(Direction requestedDir)
    {
        Item temp = currentItem;
        currentItem = null;
        isReadyToExport = false;
        if (itemIndicator != null) itemIndicator.gameObject.SetActive(false);
        return temp;
    }

    public void ReceiveItem(Item item, Vector3 sourcePos)
    {
        currentItem = item;
        isReadyToExport = false; 
        if (itemIndicator != null) 
        {
            itemIndicator.gameObject.SetActive(true);
            lerpStartPos = sourcePos;
            lerpTimer = 0f;
            itemIndicator.position = sourcePos;
        }
    }
    protected virtual void OnDestroy()
    {
        if (powerCost > 0 && PowerManager.Instance != null)
            PowerManager.Instance.RemoveDraw(powerCost);
    }

    public Vector2Int GetDirectionVector(Direction dir)
    {
        switch (dir)
        {
            case Direction.Up: return Vector2Int.up;
            case Direction.Down: return Vector2Int.down;
            case Direction.Left: return Vector2Int.left;
            case Direction.Right: return Vector2Int.right;
            default: return Vector2Int.right;
        }
    }
}