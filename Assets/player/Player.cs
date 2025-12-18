using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;


public class Player : MonoBehaviour
{
  public class PlayerEventParams  //https://www.sejuku.net/blog/102559 (クラスの基礎知識)
  {
    public enum Type
    {
        TouchGateA2Forward,
        TouchGateA2Backward,
        TouchGateA1Forward,
        TouchGateA1Backward,
        Routeempty       
    }

    public Type EventType { get; private set; }
    public GameObject Path { get; private set; }

    public PlayerEventParams(Type eventType /*, GameObject path = null*/) //コンストラクタについてhttps://bunjava.com/constructor/
    {
        EventType = eventType;
        //Path = path;
    }
  }

        // プレイヤーがゲートを通過したときに他のクラスに通知するためのイベント機構
    public UnityEvent<PlayerEventParams> _playerEvent = new UnityEvent<PlayerEventParams>();

    // 前回検出されたゲートの名前を保存する変数
    private string _prevDetectedGate;

    void Start()
    {
        // 初期化
        _prevDetectedGate = string.Empty;
    }

  void OnTriggerEnter(Collider other)
  {
    if (other.gameObject.CompareTag("GateA2Right"))
    {
      if ( _prevDetectedGate == "GateA2Left")
      {
        _playerEvent.Invoke(new PlayerEventParams(PlayerEventParams.Type.TouchGateA2Backward));  //ここ前に進んでるけどBackになってる
      }
      _prevDetectedGate = "GateA2Right";
    }
    else if (other.gameObject.CompareTag("GateA2Left"))
    {
      if (_prevDetectedGate == "GateA2Right")
      {
        _playerEvent.Invoke(new PlayerEventParams(PlayerEventParams.Type.TouchGateA2Forward));  //ここ後ろに進んでるけどForwardになってる
      }
      _prevDetectedGate = "GateA2Left";
    }
    else if (other.gameObject.CompareTag("GateA1Right"))
    {
      if (_prevDetectedGate == "GateA1Left")
      {
        _playerEvent.Invoke(new PlayerEventParams(PlayerEventParams.Type.TouchGateA1Backward));
      }
      _prevDetectedGate = "GateA1Right";
    }
    else if (other.gameObject.CompareTag("GateA1Left"))
    {
      if (_prevDetectedGate == "GateA1Right")
      {
        _playerEvent.Invoke(new PlayerEventParams(PlayerEventParams.Type.TouchGateA1Forward));
      }
      _prevDetectedGate = "GateA1Left";
    }

  }
}
