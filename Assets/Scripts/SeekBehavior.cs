using UnityEngine;

public class SeekBehavior : MonoBehaviour
{
    public Transform target;
    private SteeringAgent agent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<SteeringAgent>(); 
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 desired = (target.position - transform.position).normalized * agent.maxSpeed;
        agent.seekForce = desired - agent.GetComponent<Rigidbody>()?.linearVelocity ?? Vector3.zero;
        
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawLine(transform.position, target.position);
    }

}
