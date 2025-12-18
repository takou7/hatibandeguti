using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameCoun2 : MonoBehaviour
{
    [SerializeField] private RouteChecker _RouteChecker;
    private LinkedList<GameObject> _GameCountList = new LinkedList<GameObject>();

    private Vector3 Conectpoint_FWD = new Vector3 (72 ,0 ,36);
    private Vector3 Conectpoint_BWD = new Vector3 (-72 ,0 ,-36);
    private GameObject _GameCount0Prefab;
    private GameObject _GameCount1Prefab;
    private GameObject _GameCount2Prefab;
    private GameObject _GameCount3Prefab;
    private GameObject _GameCount4Prefab;
    private GameObject _GameCount5Prefab;
    private GameObject _GameCount6Prefab;
    private GameObject _GameCount7Prefab;
    private GameObject _GameCount8Prefab;
    private GameObject _GameClearPrefab;
    private enum GameCountType { FWD, BWD }


    void Start()
    {
        _RouteChecker._RouteEvent.AddListener(OnPlayerevent); 

        LoadGameCountPrefabs();

        CreateGameCount(GameCountType.FWD, true , true);           
    }
    
    private void LoadGameCountPrefabs()
    {
        _GameCount0Prefab = Resources.Load<GameObject>("ClearCount/GameCount0");  //Resourcesフォルダからの相対パス
        _GameCount1Prefab = Resources.Load<GameObject>("ClearCount/GameCount1");
        _GameCount2Prefab = Resources.Load<GameObject>("ClearCount/GameCount2");
        _GameCount3Prefab = Resources.Load<GameObject>("ClearCount/GameCount3");
        _GameCount4Prefab = Resources.Load<GameObject>("ClearCount/GameCount4");
        _GameCount5Prefab = Resources.Load<GameObject>("ClearCount/GameCount5");
        _GameCount6Prefab = Resources.Load<GameObject>("ClearCount/GameCount6");
        _GameCount7Prefab = Resources.Load<GameObject>("ClearCount/GameCount7");
        _GameCount8Prefab = Resources.Load<GameObject>("ClearCount/GameCount8");
        _GameClearPrefab = Resources.Load<GameObject>("ClearCount/GameClear");
    }


    private GameObject CreateGameCountObject(GameCountType type, bool isForward ,bool mae)
    {
        GameObject GameCountPrefab = null;
        Vector3 connectPoint = Vector3.zero;
        GameObject GameCount = null;
        ClearCount _clearcount = FindObjectOfType<ClearCount>();

        if (type == GameCountType.FWD)
        {
            if(_clearcount._clearCount == 0)
            {
                GameCountPrefab =_GameCount0Prefab;
            }
            else if(_clearcount._clearCount == 1)
            {
                GameCountPrefab =_GameCount1Prefab;
            }
            else if(_clearcount._clearCount == 2)
            {
                GameCountPrefab =_GameCount2Prefab;
            }
            else if(_clearcount._clearCount == 3)
            {
                GameCountPrefab =_GameCount3Prefab;
            }
            else if(_clearcount._clearCount == 4)
            {
                GameCountPrefab =_GameCount4Prefab;
            }
            else if(_clearcount._clearCount == 5)
            {
                GameCountPrefab =_GameCount5Prefab;
            }
            else if(_clearcount._clearCount == 6)
            {
                GameCountPrefab =_GameCount6Prefab;
            }
            else if(_clearcount._clearCount == 7)
            {
                GameCountPrefab =_GameCount7Prefab;
            }
            else if(_clearcount._clearCount == 8)
            {
                GameCountPrefab =_GameCount8Prefab;
            }
            else if(_clearcount._clearCount >= 9)
            {
                GameCountPrefab =_GameClearPrefab;
            }
            if(mae == true)
            {
                connectPoint = (isForward) ? Conectpoint_BWD : Conectpoint_FWD;
            }
            else if(mae == false)
            {
                connectPoint = Vector3.zero;
            }
            GameCount= Instantiate(GameCountPrefab, Vector3.zero, Quaternion.Euler(0 ,0 ,0));
        }


        else if (type == GameCountType.BWD)
        {
            if(_clearcount._clearCount == 0)
            {
                GameCountPrefab =_GameCount0Prefab;
            }
            else if(_clearcount._clearCount == 1)
            {
                GameCountPrefab =_GameCount1Prefab;
                Debug.Log("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa");
            }
            else if(_clearcount._clearCount == 2)
            {
                GameCountPrefab =_GameCount2Prefab;
            }
            else if(_clearcount._clearCount == 3)
            {
                GameCountPrefab =_GameCount3Prefab;
            }
            else if(_clearcount._clearCount == 4)
            {
                GameCountPrefab =_GameCount4Prefab;
            }
            else if(_clearcount._clearCount == 5)
            {
                GameCountPrefab =_GameCount5Prefab;
            }
            else if(_clearcount._clearCount == 6)
            {
                GameCountPrefab =_GameCount6Prefab;
            }
            else if(_clearcount._clearCount == 7)
            {
                GameCountPrefab =_GameCount7Prefab;
            }
            else if(_clearcount._clearCount == 8)
            {
                GameCountPrefab =_GameCount8Prefab;
            }
            else if(_clearcount._clearCount >= 9)
            {
                GameCountPrefab =_GameClearPrefab;
            }
            if(mae == true)
            {
                connectPoint = (isForward) ? Conectpoint_BWD : Conectpoint_FWD;
            }
            else if(mae == false)
            {
                connectPoint = Vector3.zero;
            }
            
            GameCount = Instantiate(GameCountPrefab, Vector3.zero,  Quaternion.Euler(0 ,180 ,0));
        }

        GameCount.transform.SetParent(this.transform);

        if (_GameCountList.Count > 0)
        {
            Vector3 offset = (isForward) ? _GameCountList.First.Value.transform.localPosition : _GameCountList.Last.Value.transform.localPosition;
            GameCount.transform.localPosition = offset + connectPoint;
        }

        Debug.Log($"sssssssssssssssssssssssss.{GameCount.transform.localPosition}");

        return GameCount;
    }
    private void CreateGameCount(GameCountType type, bool isForward , bool mae)
    {
        GameObject path = CreateGameCountObject(type, isForward , mae);

        if (isForward)
        {
         _GameCountList.AddFirst(path);
        }
        else
        {
         _GameCountList.AddLast(path);
        }


        CheckAndDeleteGameCount(isForward);
    }



    private void CheckAndDeleteGameCount(bool isForward )
    {
        if (_GameCountList.Count >= 2)
      {
        if (isForward)
        {
            GameObject GameCount = _GameCountList.Last.Value;
            _GameCountList.RemoveLast();
            Destroy(GameCount);
        }
        else
        {
            GameObject GameCount = _GameCountList.First.Value;
            _GameCountList.RemoveFirst();
            Destroy(GameCount);
        }
      }
    }


    private void OnPlayerevent(RouteChecker.RouteEventParams routeParms)
    {
        if (routeParms.RouteType == RouteChecker.RouteEventParams.Type.A2toA1)
        {
            CreateGameCount(GameCountType.BWD, true ,true);
        }
    
        else if (routeParms.RouteType == RouteChecker.RouteEventParams.Type.A1toA2)
        {
            CreateGameCount(GameCountType.FWD, false ,true);
        }

        else if (routeParms.RouteType == RouteChecker.RouteEventParams.Type.A1toA1)
        {
            CreateGameCount(GameCountType.BWD, false ,false);
        }

        if (routeParms.RouteType == RouteChecker.RouteEventParams.Type.A2toA2)
        {
            CreateGameCount(GameCountType.FWD, true ,false);
        }
    }
}
