using UnityEngine;

public class AiAgentPerception : MonoBehaviour
{
    [SerializeField]
    private GameObject target = null;
    [SerializeField]
    private float viewDistance = 30.0f;

    private bool canSeeTarget = false;

    // Update is called once per frame
    void Update()
    {
        
    }

    public bool CanSeeTarget()
    {
        return canSeeTarget;
    }
}
