using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class OrengeFirstBack : MonoBehaviour
{
    private bool playerInTrigger = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            playerInTrigger = true; // プレイヤーがトリガー内に入ったことを記録
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            playerInTrigger = false; // プレイヤーがトリガーから出たときにリセット
        }
    }

    void Update()
    {
        if (playerInTrigger && !(Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D)))
        {
            FadeManager.Instance.LoadScene("main2", 1.0f);
        }
    }
}
