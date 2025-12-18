using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WalkspeedDown : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        PlayerActions playerActions = FindObjectOfType<PlayerActions>();
        if (other.tag == "Player")
        {
            playerActions.WALK_SPEED = 1.5f; 
            playerActions.DASH_SPEED = 1.5f; 
        }
    }
}
