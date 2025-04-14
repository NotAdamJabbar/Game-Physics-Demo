using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 7f;
    //public bool canBeControlled = false;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if(PlayerManager.Instance.state != PlayerManager.PlayerState.Playing) return;
        float move = Input.GetAxis("Horizontal");

        if (move > 0.1f || move < -0.1f)
        {
            if (move > 0) transform.rotation = Quaternion.Euler(0f, 90f, 0f);
            if (move < 0) transform.rotation = Quaternion.Euler(0f, -90f, 0f);
            PlayerManager.Instance.anim.SetBool("isMoving", true);
        } else
        {
            PlayerManager.Instance.anim.SetBool("isMoving", false);
        }
        
        Vector3 velocity = rb.velocity;
        velocity.x = move * moveSpeed;
        rb.velocity = new Vector3(velocity.x, velocity.y, 0f);

        if (Input.GetKeyDown(KeyCode.Space) && PlayerManager.Instance.getGrounded())
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }
}
