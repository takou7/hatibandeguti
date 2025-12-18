using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Clearchange : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "ClearTag")
        {
            FadeManager.Instance.LoadScene("Clearscen", 1.0f);
        }
    }
}
