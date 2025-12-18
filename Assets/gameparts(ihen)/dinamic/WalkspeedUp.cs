using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WalkspeedUp : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        PlayerActions playerActions = FindObjectOfType<PlayerActions>();
        if (other.tag == "Player")
        {
            playerActions.WALK_SPEED = 5.5f; 
            playerActions.DASH_SPEED = 12.0f; 
        }
    }
}
