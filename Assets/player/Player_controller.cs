using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

//https://logmi.jp/tech/articles/326468 (Input System)
 
public class PlayerActions : MonoBehaviour  // MonoBehaviourというクラスを継承．
{
  [SerializeField] private CharacterController Controller;  //[SerializeField]はprivateでありながらinspectorで値をいじれる
  [SerializeField] private Camera MainCamera;
  public float WALK_SPEED = 6.0f; 
  public float DASH_SPEED = 13.0f; 
  private const float INVERT = -1f;
  public float ROTATION_RATIO = 0.25f;
  private Vector3 _direction;
  private Vector3 _keyInput;
  private float _cameraAngle = 0f;
  private bool _isMoving = false;
  private bool _isDash = false;


  void Start()
  {
    Cursor.visible = false;
  }



  void Update()
  {
    DoMove(Time.deltaTime);
    EndGame();
  }

 

  public void OnLookEvent(InputAction.CallbackContext context)
  {
 
    if (context.phase == InputActionPhase.Performed)
    {
      Vector2 delta = context.ReadValue<Vector2>();  //context.ReadValue<T>()メソッドを使用して、アクションに関連する入力値を取得.T は入力値の型
      _cameraAngle += delta.y * INVERT * ROTATION_RATIO;  //カメラを垂直方向に動かす
      _cameraAngle = Mathf.Clamp(_cameraAngle, -89f, 89f);  //Mathf.Clamp(値, 最小値, 最大値)で値の取る範囲を制限
      MainCamera.transform.localEulerAngles = new Vector3(_cameraAngle, 0f, 0f);
 
      this.transform.Rotate(new Vector3(0f, delta.x * ROTATION_RATIO, 0f), Space.Self);  //プレイヤーキャラクターを水平方向に動かす
 
      if (_isMoving)   //if (_isMoving == true)と同じ意味
      {
        _direction = this.transform.TransformVector(_keyInput);
      }
    }
  }
 
  public void OnMoveEvent(InputAction.CallbackContext context ) 
//これがMoveで認識されるのはPlayerInputのインスペクターにおいてBehaviorをInvoke Unity Eventsに設定しEventsのPlayerにおいてMoveと紐づけをおこなっているため

  {
    if (context.phase == InputActionPhase.Started)
    {
      _isMoving = true;
      Vector2 input = context.ReadValue<Vector2>();
      _keyInput = new Vector3(input.x, 0, input.y);
      _direction = this.transform.TransformVector(_keyInput);
    }
    else if (context.phase == InputActionPhase.Performed)
    {
      Vector2 input = context.ReadValue<Vector2>();
      _keyInput = new Vector3(input.x, 0, input.y);
      _direction = this.transform.TransformVector(_keyInput);
    }
    else if (context.phase == InputActionPhase.Canceled)
    {
      _isMoving = false;
      _direction = Vector2.zero;
    }

  }
 
  public void OnDashEvent(InputAction.CallbackContext context)
  {
    if (context.phase == InputActionPhase.Started)
    {
      _isDash = true;
    }
    else if (context.phase == InputActionPhase.Canceled)
    {
      _isDash = false;
    }
  }
 
  private void DoMove(float deltaTime)
  {
    var speed = (_isDash)? DASH_SPEED : WALK_SPEED;
    Controller.Move(_direction.normalized * deltaTime * speed);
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