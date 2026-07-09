using UnityEngine;

public class TickManager : MonoBehaviour
{
    public float tickInterval = 1f;
    private float timer;

    public delegate void TickAction();
    public static event TickAction OnTick;
    public static event TickAction OnPostTick;

    [Header("Singleton")]
    public static TickManager Instance;

    private void Awake() { Instance = this; }
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= tickInterval)
        {
            timer -= tickInterval;

            if (OnTick != null) OnTick.Invoke();
            if (OnPostTick != null) OnPostTick.Invoke();
        }
    }
}