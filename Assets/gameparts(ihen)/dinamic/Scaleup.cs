using System.Collections;
using System.Collections.Generic;
using UnityEngine;
 
public class CubeScale : MonoBehaviour
{
    void Start()
    {
        StartCoroutine("ScaleUp");
    }
 
    IEnumerator ScaleUp()
    {
        for ( float i = 0 ; i < 1.3 ; i+=0.0008f ){
            this.transform.localScale = new Vector3(0.005f ,i + 2.7f ,i + 1.8f);
            yield return new WaitForSeconds(0.01f);
        }
    }
}