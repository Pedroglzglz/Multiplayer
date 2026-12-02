using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class SteeringAgent : MonoBehaviour
{
    public float maxSpeed = 5f;
    public float maxForce = 10f;
    private Vector3 velocity;
    private Rigidbody rb;

    [HideInInspector] public Vector3 seekForce;
    [HideInInspector] public Vector3 fleeForce;
    [HideInInspector] public Vector3 wanderForce;
    [HideInInspector] public Vector3 avoidanceForce;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    // Update is called once per frame
    void Update()
    {
        Vector3 totalForce = (seekForce * 0.5f) + (fleeForce * 1.0f) + (wanderForce * 0.3f) + (avoidanceForce * 2.0f);
        totalForce = Vector3.ClampMagnitude(totalForce, maxForce);
        velocity = Vector3.ClampMagnitude(velocity + totalForce * Time.fixedDeltaTime, maxSpeed);
        rb.MovePosition(rb.position + velocity * Time.fixedDeltaTime);

        if(velocity != Vector3.zero)
        {
            Vector3 lookDir = new Vector3(velocity.x, 0, velocity.z);
            Quaternion lookRotation = Quaternion.LookRotation(lookDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 8f);
        }
    }
}
