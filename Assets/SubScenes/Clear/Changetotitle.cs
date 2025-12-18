using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class Changetotitle: MonoBehaviour {
    void Start()
    {
        Cursor.visible = false;
    }

    
    void Update () 
    {
        if (Input.GetKey(KeyCode.KeypadEnter) || Input.GetKey(KeyCode.Return)) 
        {
            ChangeScene();
        }
        EndGame();
    }

    void ChangeScene()
    {
      FadeManager.Instance.LoadScene("TitleScenes", 1.0f);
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