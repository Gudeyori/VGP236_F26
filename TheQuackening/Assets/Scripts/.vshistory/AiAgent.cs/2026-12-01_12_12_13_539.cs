using UnityEngine;
using UnityEngine.AI;

public class AiAgent : MonoBehaviour
{
    private NavMeshAgent agent = null;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

   public void SetDestination(Vector3 destination)
    {
        agent.SetDestination(destination);
    }

    public void Update()
    {

    }
}
