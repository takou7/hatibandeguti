using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Alarm : MonoBehaviour
{
    AudioSource audioSource;
    private bool Firstttouch = true;
    public bool Razerstart = false;

    void Start() 
    {
        audioSource = GetComponent<AudioSource>();
    }


    void OnTriggerEnter(Collider other)
    {
        if(Firstttouch == true)
        {
            if (other.tag == "Player")
            {
                audioSource.PlayOneShot(audioSource.clip);
                Invoke("StopAudio",10f);
                Razerstart = true;
                Firstttouch = false;
            }
        }        
    }

    void StopAudio()
    {
        audioSource.Stop();
    }
}
