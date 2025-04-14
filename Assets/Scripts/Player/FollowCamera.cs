using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 5f, -10f);
    public float smoothSpeed = 0.125f;
    public float maxDistance =  1;

    private Vector3 velocity = Vector3.zero;

    void LateUpdate()
    {
        if (PlayerManager.Instance.state != PlayerManager.PlayerState.Playing) return;
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;

        Vector3 smoothedPosition = Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, smoothSpeed);

        Vector3 offsetDifference = smoothedPosition - desiredPosition;
        if (offsetDifference.magnitude > maxDistance)
        {
            offsetDifference = offsetDifference.normalized * maxDistance;
            smoothedPosition = desiredPosition + offsetDifference;
        }
        transform.position = smoothedPosition;
    }
}
