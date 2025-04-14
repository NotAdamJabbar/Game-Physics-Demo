using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveForce = 5f;
    public float jumpForce = 7f;
    public float maxSpeed = 5f;
    //public bool canBeControlled = false;

    private float move;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update(){
        if(PlayerManager.Instance.state != PlayerManager.PlayerState.Playing) return;
        move = Input.GetAxis("Horizontal");

        if (Input.GetKeyDown(KeyCode.Space) && PlayerManager.Instance.getGrounded())
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

     void FixedUpdate()
    {
        if(PlayerManager.Instance.state != PlayerManager.PlayerState.Playing) return;


        if (move > 0.1f || move < -0.1f)
        {
            if (move > 0) transform.rotation = Quaternion.Euler(0f, 90f, 0f);
            if (move < 0) transform.rotation = Quaternion.Euler(0f, -90f, 0f);
            PlayerManager.Instance.anim.SetBool("isMoving", true);
        }
        else
        {
            PlayerManager.Instance.anim.SetBool("isMoving", false);
        }

        rb.AddForce(new Vector3(move * moveForce, 0f, 0f), ForceMode.Acceleration);

        Vector3 currentVelocity = rb.velocity;
        if (Mathf.Abs(currentVelocity.x) > maxSpeed)
        {
            currentVelocity.x = Mathf.Sign(currentVelocity.x) * maxSpeed;
            rb.velocity = new Vector3(currentVelocity.x, currentVelocity.y, 0f);
        }
    }
}
