using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GemController : MonoBehaviour
{
    [SerializeField]private DoorController door;
    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.name == "Player"){
            door.UnlockDoor();
            GameManager.Instance.ShowMessage("Door is unlocked!");
            Destroy(gameObject);
        }
    }
}
