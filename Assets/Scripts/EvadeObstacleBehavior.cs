using Unity.VisualScripting;
using UnityEngine;
using System.Collections.Generic;

public class EvadeObstacleBehavior : MonoBehaviour
{
    public float evadeRadius = 10f;
    public float agentRadius = 0.6f;
    public float avoidanceStrength = 22f;

    private SteeringAgent agent;
    private List<GameObject> obstacleList = new List<GameObject>();

    void Start()
    {
        agent = GetComponent<SteeringAgent>();
        obstacleList.AddRange(GameObject.FindGameObjectsWithTag("Obstacle"));
    }

    void Update()
    {
        Vector3 avoidanceForce = Vector3.zero;
        Vector3 origin = transform.position + Vector3.up * 0.5f;

        
        if (Physics.SphereCast(origin, agentRadius * 1.25f, transform.forward, out RaycastHit hit, evadeRadius))
        {
            if (hit.collider.CompareTag("Obstacle"))
            {
                
                Vector3 awayFromHit = hit.point - origin;
                awayFromHit.y = 0f;

                
                Vector3 candidateA = Vector3.Cross(Vector3.up, transform.forward).normalized;
                Vector3 candidateB = -candidateA;

                
                Vector3 lateralDir = Vector3.Dot(candidateA, hit.normal) >= Vector3.Dot(candidateB, hit.normal)
                    ? candidateA
                    : candidateB;

                float proximity = 1f - (hit.distance / evadeRadius);
                Vector3 desiredDir = (hit.normal * 0.6f + lateralDir * 1.1f).normalized;

                avoidanceForce = desiredDir * avoidanceStrength * Mathf.Clamp01(proximity);
            }
        }

        if (agent != null)
        {
            agent.avoidanceForce = avoidanceForce;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Vector3 origin = transform.position + Vector3.up * 0.5f;
        Gizmos.DrawWireSphere(origin, agentRadius * 1.25f);
        Gizmos.DrawRay(origin, transform.forward * evadeRadius);
    }
}
