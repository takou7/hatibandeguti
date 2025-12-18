using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Firstpuls : MonoBehaviour
{
    void Start()
    {
        IhenControl _ihenControl = GetComponent<IhenControl>();
        _ihenControl.first_time = 1;
    }
}
