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
        if (target != null)
        {
            Vector3 dir = Vector3.Normalize(target.transform.position - transform.position);
            RaycastHit hitInfo;
            if (Physics.Raycast(transform.position, dir, out hitInfo, viewDistance))
            {
                if (hitInfo.collider != null)
                {
                    if (hitInfo.collider.gameObject == target)
                    {
                        canSeeTarget = true;
                        Debug.DrawLine(transform.position, hitInfo.point, color.green, 1.0f);
                        return;
                    }
                }
            }
        }
    }

    public bool CanSeeTarget()
    {
        return canSeeTarget;
    }
}
