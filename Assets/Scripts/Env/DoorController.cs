using UnityEngine;

public class DoorController : MonoBehaviour
{
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        LockDoor();
    }

    void LockDoor()
    {
        if (rb != null)
        {
            rb.isKinematic = true;
        }
    }

    public void UnlockDoor()
    {
        if (rb != null)
        {
            rb.isKinematic = false;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if(rb.isKinematic == true){
                GameManager.Instance.ShowMessage("Door is locked!, find the gems to unlock it");
            }
        }
    }
}
