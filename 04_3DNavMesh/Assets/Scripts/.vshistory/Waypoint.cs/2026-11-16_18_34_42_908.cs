using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class Waypoint : MonoBehaviour
{
    [SerializeField]
    private float gizmoRadius = 1.0f;

    [SerializeField]
    private Color gizmoColor = Color.burlywood;
    [SerializeField]
    private List<Waypoint> neighbors = new List<Waypoint>();

    private void OnDrawGizmos()
    {
        Gizmos.color = gizmoColor;
        Gizmos.DrawSphere(transform.position, gizmoRadius);
    }

    public Waypoint GetRandomNeighbor()
    {
        if (neighbors.Count == 0)
        {
            return null;
        }

        int randIndex = Random.Range(0, neighbors.Count);
        return neighbors[randIndex];
    }
}
