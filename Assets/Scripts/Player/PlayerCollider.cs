using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCollider : MonoBehaviour
{
    private int groundContacts = 0;

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            groundContacts++;
            PlayerManager.Instance.setGrounded(true);
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            groundContacts--;
            if (groundContacts <= 0)
            {
                PlayerManager.Instance.setGrounded(false);
                groundContacts = 0;
            }
        }
    }
}
