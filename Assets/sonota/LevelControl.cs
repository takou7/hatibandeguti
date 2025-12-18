using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class LevelControl : MonoBehaviour
{
    [SerializeField] private Player _player;
    private LinkedList<GameObject> _pathList = new LinkedList<GameObject>();
    //https://techblog.kayac.com/effective-linked-list (LinkedListについて)
    private GameObject _pathAPrefab;
    private GameObject _pathBPrefab;
    private GameObject _clearpathPrefab;
    private enum PathType { A, B }
    // PathAの接続ポイント
    private readonly Vector3 CONNECTION_A1 = new Vector3(36f, 0, 18f); // 左端
    private readonly Vector3 CONNECTION_A2 = new Vector3(-36f, 0, -18f);  // 右端

    // PathBの接続ポイント
    private readonly Vector3 CONNECTION_B1 = new Vector3(36f, 0, 18f); // 左端
    private readonly Vector3 CONNECTION_B2 = new Vector3(-36f, 0, -18f);  // 右端


    void Start()
    {
        _player._playerEvent.AddListener(OnPlayerEvent); 

        LoadPrefabs();
            
        CreatePath(PathType.A, true);
        CreatePath(PathType.B, false);
        CreatePath(PathType.B, true);

    }
    
 
    private void LoadPrefabs()
    {
        _pathAPrefab = Resources.Load<GameObject>("PathA");  //Resourcesフォルダからの相対パス
        _pathBPrefab = Resources.Load<GameObject>("PathB");
        _clearpathPrefab = Resources.Load<GameObject>("Clearpath");
    }


    private GameObject CreatePathObject(PathType type, bool isForward)
    {
      GameObject prefab = null;
      Vector3 connectPoint = Vector3.zero;
      GameObject path = null;
      ClearCount _clearcount = FindObjectOfType<ClearCount>();

        if (type == PathType.A)
        {
          prefab = _pathAPrefab;
          connectPoint = (isForward) ? CONNECTION_B2 : CONNECTION_B1;
          path = Instantiate(prefab, Vector3.zero, Quaternion.identity);
        }
        else if (type == PathType.B)
        {
            if(_clearcount._clearCount < 9)
            {
                prefab = _pathBPrefab;
            }
            else
            {
                prefab = _clearpathPrefab;
            }
            
            connectPoint = (isForward) ? CONNECTION_A2 : CONNECTION_A1;
            path = isForward ? Instantiate(prefab, Vector3.zero, Quaternion.identity) : Instantiate(prefab, Vector3.zero, Quaternion.Euler(0 ,180 ,0));
        }
         //オブジェクトを回転させる方法https://xr-hub.com/archives/11515
         
        path.transform.SetParent(this.transform);
       
        
        if (_pathList.Count > 0)
        {
            Vector3 offset = (isForward) ? _pathList.First.Value.transform.localPosition : _pathList.Last.Value.transform.localPosition;
            path.transform.localPosition = offset + connectPoint;
        }

      return path;
    }
    

    private void CreatePath(PathType type, bool isForward = true)
    {
     GameObject path = CreatePathObject(type, isForward);
    

        if (isForward)
        {
         Debug.Log("Add Forward Path");
         _pathList.AddFirst(path);
        }
        else
        {
         Debug.Log("Add Backward Path");
         _pathList.AddLast(path);
        }


        CheckAndDeletePath(isForward);


    }

    
    private void CheckAndDeletePath(bool isForward )
    {
      if (_pathList.Count >= 4)
      {
        if (isForward)
        {
            GameObject path = _pathList.Last.Value;
            _pathList.RemoveLast();
            Destroy(path);
        }
        else
        {
            GameObject path = _pathList.First.Value;
            _pathList.RemoveFirst();
            Destroy(path);
        }
      }
    }


    private void OnPlayerEvent(Player.PlayerEventParams eventParams)
    {
        if (eventParams.EventType == Player.PlayerEventParams.Type.TouchGateA2Forward)
        {
            CreatePath(PathType.A, true);
        }
        else if (eventParams.EventType == Player.PlayerEventParams.Type.TouchGateA2Backward)
        {
            CreatePath(PathType.B, false);
        }
        else if (eventParams.EventType == Player.PlayerEventParams.Type.TouchGateA1Forward)
        {
            CreatePath(PathType.B, true);
        }
        else if (eventParams.EventType == Player.PlayerEventParams.Type.TouchGateA1Backward)
        {
            CreatePath(PathType.A, false);
        }
    }
} 
