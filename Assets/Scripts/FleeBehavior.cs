using UnityEngine;

public class FleeBehavior : MonoBehaviour
{
    public Transform threat;
    public float fleeRadius = 7f;
    private SteeringAgent agent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<SteeringAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 toThreat = threat.position - transform.position;
        if (toThreat.magnitude < fleeRadius)
        {
            Vector3 desired = (-toThreat.normalized) * agent.maxSpeed;
            agent.fleeForce = desired - agent.GetComponent<Rigidbody>()?.linearVelocity ?? Vector3.zero;
        }
        else agent.fleeForce = Vector3.zero;
    }
}
