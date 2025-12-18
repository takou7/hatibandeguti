using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RazarBullet : MonoBehaviour
{
    public float speed = 12f;
    public float rotationSpeed = 0f;
    private Alarm alarm;
    private Razerroot razerroot;

    void Start()
    {
        alarm = FindObjectOfType<Alarm>();
        razerroot = FindObjectOfType<Razerroot>();
    }

    void Update()
    {

        if(razerroot.Forward == true)
        {
            if (alarm.Razerstart == true)
            {
                transform.Translate(Vector3.right * speed * Time.deltaTime, Space.World);
                transform.Rotate(rotationSpeed * Time.deltaTime, 0, 0);
            }    
        }

        if(razerroot.Forward == false)
        {
            if (alarm.Razerstart == true)
            {
                transform.Translate(- Vector3.right * speed * Time.deltaTime, Space.World);
                transform.Rotate(rotationSpeed * Time.deltaTime, 0, 0);
            }    
        }      
    }
}
