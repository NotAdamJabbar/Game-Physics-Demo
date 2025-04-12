using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCollider : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Ground")PlayerManager.Instance.setGrounded(true);
    }

    void OnCollisionExit(Collision collision)
    {
        PlayerManager.Instance.setGrounded(false);
    }
}
