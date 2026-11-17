using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class WaypointManager : MonoBehaviour
{
    [SerializeField]
    private List<Waypoint> waypoints = new List<Waypoint>();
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
