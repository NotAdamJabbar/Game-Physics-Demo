using System.Collections.Generic;
using UnityEngine;

public class RagdollController : MonoBehaviour
{
    private Rigidbody[] ragdollBodies;
    private Collider[] ragdollColliders;
    private Animator animator;

    //private Collider capsule;

    void Awake()
    {
        ragdollBodies = GetComponentsInChildren<Rigidbody>();
        ragdollColliders = GetComponentsInChildren<Collider>();
        animator = GetComponent<Animator>();
        //capsule = GetComponent<CapsuleCollider>();
        DisableRagdoll();
    }

    public void EnableRagdoll()
    {
        animator.enabled = false;

            foreach (var rb in ragdollBodies){
            rb.isKinematic = false;
        }
        
        foreach (var col in ragdollColliders)
        {
            col.enabled = true;
        }
    }

    public void DisableRagdoll()
    {
        foreach (var rb in ragdollBodies){
        if (rb.gameObject == this.gameObject)
                continue;
            rb.isKinematic = true;
        }

        foreach (var col in ragdollColliders)
        {
            if (col.gameObject == this.gameObject)
                continue;

            col.enabled = false;
        }

        animator.enabled = true;
    }
}
