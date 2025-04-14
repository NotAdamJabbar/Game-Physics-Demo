using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class SwiperSpinner : MonoBehaviour
{
    [SerializeField]float torqueForce = 50f, maxSpeed = 5f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
{
    float currentSpeed = rb.angularVelocity.y;
    if (currentSpeed < maxSpeed)
    {
        rb.AddTorque(Vector3.up * torqueForce, ForceMode.Force);
    }
}
}
