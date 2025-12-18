using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ClearCount : MonoBehaviour
{
    public int _clearCount = 0;
    [SerializeField] private RouteChecker _routeChecker;
    private int A1toA1pra = 1;
    private int A2toA2pra = 1;
    private int A1toA2zero = 1;
    private int A2toA1zero = 1;
    private int A1toA1zero = 1;
    private int A2toA2zero = 1;
    private int A1toA2pra = 1;
    private int A2toA1pra = 1;

    
    
    void Start()
    {
        _routeChecker._RouteEvent .AddListener(ClearCount_Check);
    }

    private void ClearCount_Check(RouteChecker.RouteEventParams routeParms)
    {
        IhenControl ihenControl = FindObjectOfType<IhenControl>();
        /*FindObjectOfTypeはシーン内にあるすべてのオブジェクトからIhenControl クラスを持つオブジェクトを探し、
        オブジェクトのインスタンスを変数に格納する．すべてのオブジェクトを参照するため負荷が大きくなってしまうので
        同じオブジェクトに目的のクラスがある場合はGetComponentを使うことが望ましい*/ 
        if(ihenControl.first_time > 1)
        {
            if(ihenControl.isIhen == true)
            {
                if(A1toA1pra == 1)
                {
                    if(routeParms.RouteType == RouteChecker.RouteEventParams.Type.A1toA1)
                    {
                        _clearCount++;
                        Debug.Log($"ClearCount : {_clearCount}");
                        all0();
                    }
                }
            
                if(A2toA2pra == 1)
                {
                if(routeParms.RouteType == RouteChecker.RouteEventParams.Type.A2toA2)
                    {
                        _clearCount++;
                        Debug.Log($"ClearCount : {_clearCount}");
                        all0();
                    } 
                }
            
                if(A1toA2zero == 1)
                {
                    if(routeParms.RouteType == RouteChecker.RouteEventParams.Type.A1toA2)
                    {   
                        _clearCount = 0;
                        Debug.Log($"ClearCount : {_clearCount}");
                        all0();
                    }
                }
            
                if(A2toA1zero == 1)
                {
                    if(routeParms.RouteType == RouteChecker.RouteEventParams.Type.A2toA1)
                    {
                        _clearCount = 0;
                        Debug.Log($"ClearCount : {_clearCount}");
                        all0();
                    }
                }
            }


            if(ihenControl.isIhen == false)
            {
                if(A1toA2pra == 1)
                {
                    if(routeParms.RouteType == RouteChecker.RouteEventParams.Type.A1toA2)
                    {
                        _clearCount++;
                        Debug.Log($"ClearCount : {_clearCount}");
                        all0();
                    }
                }
            
                if(A2toA1pra == 1)
                {
                    if(routeParms.RouteType == RouteChecker.RouteEventParams.Type.A2toA1)
                    {
                        _clearCount++;
                        Debug.Log($"ClearCount : {_clearCount}");
                        all0();
                    }
                }
            
                if(A1toA1zero == 1)
                {
                    if(routeParms.RouteType == RouteChecker.RouteEventParams.Type.A1toA1)
                    {
                        _clearCount = 0;
                        Debug.Log($"ClearCount : {_clearCount}");
                        all0();
                    }
                }
            
                if(A2toA2zero == 1)
                {
                    if(routeParms.RouteType == RouteChecker.RouteEventParams.Type.A2toA2)
                    {
                        _clearCount = 0;
                        Debug.Log($"ClearCount : {_clearCount}");
                        all0();
                    }   
                }                 
            }
        } 


        
        if(routeParms.RouteType == RouteChecker.RouteEventParams.Type.A1toA2inA || routeParms.RouteType == RouteChecker.RouteEventParams.Type.A2toA1inA)
        {
            A1toA1pra = 1;
            A2toA2pra = 1;
            A1toA2zero = 1;
            A2toA1zero = 1;
            A1toA1zero = 1;
            A2toA2zero = 1;
            A1toA2pra = 1;
            A2toA1pra = 1;
        }
    }

    private void all0()
    {
        A1toA1pra = 0;
        A2toA2pra = 0;
        A1toA2zero = 0;
        A2toA1zero = 0;
        A1toA1zero = 0;
        A2toA2zero = 0;
        A1toA2pra = 0;
        A2toA1pra = 0;
    }
}
