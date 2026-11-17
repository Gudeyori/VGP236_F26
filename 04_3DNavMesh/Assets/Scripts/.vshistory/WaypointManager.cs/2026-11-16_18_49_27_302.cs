using UnityEngine;

public class WaypointManager : MonoBehaviour
{
    private static WaypointManager instance = null;
    public static WaypointManager Instance { get { return instance; } }

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
