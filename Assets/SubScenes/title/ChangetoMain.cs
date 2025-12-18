using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class ChangetoMain: MonoBehaviour {
    void Start()
    {
        Cursor.visible = false;
    }
    void Update () 
    {
        if (Input.GetKey(KeyCode.Space)) 
        {
            ChangeScene();
        }
        EndGame();
    }

    void ChangeScene()
    {
        FadeManager.Instance.LoadScene("main", 1.0f);
    }
    

    private void EndGame()
    {
        if (Input.GetKey(KeyCode.Escape))
        {

          #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
          #else
            Application.Quit();
          #endif
        }

    }
}