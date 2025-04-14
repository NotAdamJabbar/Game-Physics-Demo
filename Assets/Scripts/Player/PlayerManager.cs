using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public enum PlayerState {Idle, Playing, Dead};
    public PlayerState state;
    private bool isGrounded;
    public static PlayerManager Instance;

    private PlayerController controller;
    private RagdollController ragdoll;
    public Animator anim;
    void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        state = PlayerState.Idle;
        controller = GetComponent<PlayerController>();
        ragdoll = GetComponent<RagdollController>();
    }

    public void StartGame(){
        state = PlayerState.Playing;
    }

    public void setGrounded(bool ground){
        isGrounded = ground;
        anim.SetBool("Jumping", !isGrounded);
    }
    public bool getGrounded(){
        return isGrounded;
    }

    public void KillPlayer(){
        state = PlayerState.Dead;
        ragdoll.EnableRagdoll();
        GameManager.Instance.FadeInDeadUI();
        GameManager.Instance.gameUI.SetActive(false);
    }
}
