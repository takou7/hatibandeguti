using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class RouteChecker : MonoBehaviour
{
    [SerializeField] private Player _player;
    public class RouteEventParams  //https://www.sejuku.net/blog/102559 (クラスの基礎知識)
    {
        public enum Type
        {
            A1toA2,
            A1toA1,
            A2toA1,
            A2toA2,
            A2toA1inA,
            A1toA2inA

        }

        public Type RouteType { get; private set; }
        public RouteEventParams(Type routeType) //コンストラクタについてhttps://bunjava.com/constructor/
        {
            RouteType = routeType;
        }
    }
    
    public UnityEvent<RouteEventParams> _RouteEvent = new UnityEvent<RouteEventParams>();


    private Player.PlayerEventParams.Type _prevDetectedRoute;
    void Start()
    {
        _prevDetectedRoute = Player.PlayerEventParams.Type.Routeempty;
        _player._playerEvent.AddListener(RouteCheck); 
    }

    void RouteCheck(Player.PlayerEventParams eventParams)
    {
        if(eventParams.EventType == Player.PlayerEventParams.Type.TouchGateA2Backward)
        {
            if(_prevDetectedRoute == Player.PlayerEventParams.Type.TouchGateA1Backward)
            {
                _RouteEvent.Invoke(new RouteEventParams(RouteEventParams.Type.A1toA2));
            }

            else if(_prevDetectedRoute == Player.PlayerEventParams.Type.TouchGateA2Forward)
            {
                _RouteEvent.Invoke(new RouteEventParams(RouteEventParams.Type.A2toA2));
            }

            _prevDetectedRoute = Player.PlayerEventParams.Type.TouchGateA2Backward;
        }
        
        
        if(eventParams.EventType == Player.PlayerEventParams.Type.TouchGateA1Forward)
        {
            if(_prevDetectedRoute == Player.PlayerEventParams.Type.TouchGateA1Backward)
            {
                _RouteEvent.Invoke(new RouteEventParams(RouteEventParams.Type.A1toA1));
            }
            
            else if(_prevDetectedRoute == Player.PlayerEventParams.Type.TouchGateA2Forward)
            {
                _RouteEvent.Invoke(new RouteEventParams(RouteEventParams.Type.A2toA1));
            }

            _prevDetectedRoute = Player.PlayerEventParams.Type.TouchGateA1Forward;
        }


        if(eventParams.EventType == Player.PlayerEventParams.Type.TouchGateA2Forward)
        {
            if(_prevDetectedRoute == Player.PlayerEventParams.Type.TouchGateA1Forward)
            {
                _RouteEvent.Invoke(new RouteEventParams(RouteEventParams.Type.A1toA2inA));
            }
            _prevDetectedRoute = Player.PlayerEventParams.Type.TouchGateA2Forward;
        }


        if(eventParams.EventType == Player.PlayerEventParams.Type.TouchGateA1Backward)
        {
             if(_prevDetectedRoute == Player.PlayerEventParams.Type.TouchGateA2Backward)
             {
                _RouteEvent.Invoke(new RouteEventParams(RouteEventParams.Type.A2toA1inA));
             }
            _prevDetectedRoute = Player.PlayerEventParams.Type.TouchGateA1Backward;
        }
    }
}
