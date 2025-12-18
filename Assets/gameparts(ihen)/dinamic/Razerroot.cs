using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Razerroot : MonoBehaviour
{
    [SerializeField] private Player _player;
    public bool Forward = true;


    void Start()
    {
        _player._playerEvent.AddListener(OP);
    }


    private void OP(Player.PlayerEventParams eventParams)
    {
        if (eventParams.EventType == Player.PlayerEventParams.Type.TouchGateA1Backward)
        {
            Forward = true;
        }
        if (eventParams.EventType == Player.PlayerEventParams.Type.TouchGateA2Forward)
        {
            Forward = false;
        }
    }
}
