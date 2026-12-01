using UnityEditor.PackageManager;
using UnityEngine;

public class AiAgentPerception : MonoBehaviour
{
    [SerializeField]
    private GameObject target = null;
    [SerializeField]
    private float viewDistance = 30.0f;
    [SerializeField]
    private float scanRate = 0.25f;

    private Vector3 lastSeenPosition = Vector3.zero;
    private float nextScanTime = 0.0f;

    private bool canSeeTarget = false;

    [SerializeField]
    private bool canAlwaysSee = false;

    // Update is called once per frame
    void Update()
    {
        Debug.Log("update reached");
        if (target != null && canAlwaysSee == false)
        {
            nextScanTime += Time.deltaTime;
            if (nextScanTime > scanRate)
            {
                canSeeTarget = false;
                nextScanTime = 0.0f;
                Vector3 startPosition = transform.position;
                Vector3 targetPosition = target.transform.position;
                startPosition.y += 1.0f;
                Vector3 dir = Vector3.Normalize(targetPosition - startPosition);
                startPosition += dir * 1.0f;
                RaycastHit hitInfo;
                if (Physics.Raycast(startPosition, dir, out hitInfo, viewDistance))
                {
                    if (hitInfo.collider != null && hitInfo.collider.gameObject == target && Vector3.Dot(dir, transform.forward) > 0.0f)
                    {
                        // we found the target
                        canSeeTarget = true;
                        lastSeenPosition = target.transform.position;
                        Debug.DrawLine(transform.position, hitInfo.point, Color.green, 1.0f);
                    }
                    else
                    {
                        Debug.DrawLine(transform.position, hitInfo.point, Color.red, 1.0f);
                    }
                }
                else
                {
                    Debug.DrawLine(transform.position, transform.position + dir * viewDistance, Color.red, 1.0f);
                }
            }
        }
        else if (target != null && canAlwaysSee == true)
        {
            Debug.Log("else if reached!");
            // chase! forever! GET THAT BREAD!
            lastSeenPosition = target.transform.position;
        }
    }

    public bool CanSeeTarget()
    {
        return canSeeTarget || canAlwaysSee;
    }

    public Vector3 GetTargetPosition()
    {
        return lastSeenPosition;
    }
}
