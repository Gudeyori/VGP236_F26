using UnityEngine;

public class AiAgentBehavior : MonoBehaviour
{
enum BehaviorState
    {
        Wander, // randomly goes to waypoints
        Seek, // go to specified target
    }

    // data containers for behavior
    public class WanderData
    {
        public float minUpdateTime = 10.0f;
        public float maxUpdateTime = 20.0f;
        public float moveRange = 30.0f;

        //update data
        public float updateTime = 0.0f;
        public Vector3 centerPoint = Vector3.zero;
        public Vector3 currentTarget = Vector3.zero;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
