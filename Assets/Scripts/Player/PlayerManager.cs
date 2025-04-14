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

    [SerializeField]private Transform[] shortCuts;

    private PlayerController controller;
    private RagdollController ragdoll;
    public Animator anim;

    [SerializeField]private float normalSpeed, fastSpeed, slowSpeed, normalCap, fastCap, slowCap;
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

    void Update()
    {
    HandleShortcuts();
    }

void HandleShortcuts()
{
    if (Input.GetKeyDown(KeyCode.Alpha1)) TeleportToShortcut(0);
    if (Input.GetKeyDown(KeyCode.Alpha2)) TeleportToShortcut(1);
    if (Input.GetKeyDown(KeyCode.Alpha3)) TeleportToShortcut(2);
    if (Input.GetKeyDown(KeyCode.Alpha4)) TeleportToShortcut(3);
    if (Input.GetKeyDown(KeyCode.Alpha5)) TeleportToShortcut(4);
    if (Input.GetKeyDown(KeyCode.Alpha6)) TeleportToShortcut(5);
    if (Input.GetKeyDown(KeyCode.Alpha7)) TeleportToShortcut(6);
}

void TeleportToShortcut(int index)
{
    transform.position = shortCuts[index].position;
}

    public void StartGame(){
        state = PlayerState.Playing;
        controller.moveForce = normalSpeed;
        controller.maxSpeed = normalCap;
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

    public void EndGame(){
        state = PlayerState.Idle;
        GameManager.Instance.FadeInWinUI();
        GameManager.Instance.gameUI.SetActive(false);
        anim.SetTrigger("endGame");
        transform.rotation = Quaternion.Euler(0f, 180, 0f);
    }

    public void setSpeed(bool speed){
        if (speed){
            controller.moveForce = fastSpeed;
            controller.maxSpeed = fastCap;
        }else{
            controller.moveForce = slowSpeed;
            controller.maxSpeed = slowCap;
        }
    }
    public void resetSpeed(){
        controller.moveForce = normalSpeed;
        controller.maxSpeed = normalCap;
    }
}
