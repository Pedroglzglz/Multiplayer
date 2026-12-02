using UnityEngine;

public class WanderBehavior : MonoBehaviour
{
    public float wandererRadius = 2f;
    public float wandererDistance = 5f;
    public float wandererJitter = 0.3f;
    private Vector3 wanderTarget;
    private SteeringAgent agent;
    void Start()
    {
        agent = GetComponent<SteeringAgent>();
        wanderTarget = Random.insideUnitSphere * wandererRadius;
        wanderTarget.y = 0;
    }

    // Update is called once per frame
    void Update()
    {
        wanderTarget += new Vector3(Random.Range(-1f, 1f) * wandererJitter, Random.Range(-1f, 1f) * wandererJitter);
        wanderTarget = wanderTarget.normalized * wandererRadius;
        Vector3 localTarget = wanderTarget + Vector3.forward * wandererDistance;
        Vector3 worldTarget = transform.TransformPoint(localTarget);
        Vector3 desired = (worldTarget - transform.position).normalized * agent.maxSpeed;
        agent.wanderForce = desired - agent.GetComponent<Rigidbody>()?.linearVelocity ?? Vector3.zero;
    }

    
}
