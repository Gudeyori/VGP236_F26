using System;
using UnityEngine;
using UnityEngine.AI;

public class AiAgent : MonoBehaviour
{
    private NavMeshAgent agent = null;
    [SerializeField] Animator animator = null;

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
        float speed = agent.velocity.magnitude;
        animator.SetFloat("AnimatorSpeed",speed);
    }
}
