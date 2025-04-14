using UnityEngine;

public class SpeedZone : MonoBehaviour
{
    [SerializeField]bool zoneType;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                PlayerManager.Instance.setSpeed(zoneType);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                PlayerManager.Instance.resetSpeed();
            }
        }
    }
}
