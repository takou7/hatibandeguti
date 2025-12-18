using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Analytics;

public class Daruma : MonoBehaviour
{
    private bool hasMoved = false;
    private System.Random randomGenerator;
    private float currentAngle = 0f;
    bool isRotate;
    private Alarm alarm;

    void Start()
    {
        alarm = FindObjectOfType<Alarm>();
        randomGenerator = new System.Random((int)System.DateTime.Now.Ticks);
        StartCoroutine(RotateEveryThreeSeconds());  
    }

    void Update()
    {
        if(hasMoved == false)
        {
                if (alarm.Razerstart == true)
                {   
                    transform.Translate(0f, 0f, -9f);
                    hasMoved = true; 
                }    
  
        }                
    }

        
    IEnumerator RotateEveryThreeSeconds()
    {
        yield return new WaitForSeconds(5f);
        while (true)
        {
            int waittimer = randomGenerator.Next(3, 7);
            // 回転条件が満たされている場合にのみ回転を行う
            if (alarm.Razerstart  == true)
            {
                yield return new WaitForSeconds(waittimer);
                yield return StartCoroutine(RotateSmoothly(180f));
                isRotate = true; 
                yield return new WaitForSeconds(1f);              
                yield return StartCoroutine(RotateSmoothly(-180f));
                isRotate = false;  
            }
        }
    }

    IEnumerator RotateSmoothly(float angle)
    {      
        int rotationSpeed;
        if(isRotate == true)
        {
            rotationSpeed = 1800;
        }
        else
        {
            rotationSpeed = randomGenerator.Next(350, 700);
        }
        float startAngle = currentAngle;
        float endAngle = currentAngle + angle;
        float duration = Mathf.Abs(angle) / rotationSpeed; // 回転速度に基づいて回転時間を計算
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            float step = Mathf.Lerp(startAngle, endAngle, elapsedTime / duration); // 線形補間で角度を更新
            float deltaAngle = step - currentAngle; // 現在の角度との差分を計算
            transform.Rotate(0f, deltaAngle, 0f);   // 回転
            currentAngle = step;                    // 現在の角度を更新

            elapsedTime += Time.deltaTime;          // 経過時間を更新
            yield return null;                      // 次のフレームまで待機
        }

        // 正確に目標角度に設定
        transform.Rotate(0f, endAngle - currentAngle, 0f);
        currentAngle = endAngle;
    }
}