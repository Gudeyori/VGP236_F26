using System;
using UnityEngine;
using UnityEngine.AI;

public class AiAgent : MonoBehaviour
{
    private NavMeshAgent agent = null;
    [SerializeField] Animator animator;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
    }

   public void SetDestination(Vector3 destination)
    {
        agent.SetDestination(destination);
    }

    public void Update()
    {
        
    }
}
