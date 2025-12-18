using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Analytics;

public class IhenControl : MonoBehaviour
{
    [SerializeField] private Player _player;
    [SerializeField] private RouteChecker _routeChecker;
    
    
    

    private string[] _prefabNames = new string[]
                                    {
                                        "decoration/kanban/tuuzyou_hyouzi",
                                        "decoration/poster/poster1",
                                        "decoration/poster/poster2",
                                        "decoration/poster/poster3",
                                        "decoration/poster/poster4",
                                        "decoration/poster/poster5",
                                        "decoration/poster/poster6",
                                        "decoration/tenzi/tenzi_B1",
                                        "decoration/camera/SurveillanceCamera",
                                        "decoration/door/door1",
                                        "decoration/door/door2",
                                        "decoration/door/door3",
                                        "decoration/Bulletin/BulletinSet",
                                        "decoration/action/razer1",
                                        "decoration/action/razer2"
                                        //"decoration/action/daruma"
                                    };
    
    //https://qiita.com/yaaabu51/items/1ea42b29e4893dffb9ec (Listについて)
    private List<GameObject> _prefabList = new List<GameObject>();
    private List<IhenBase> _ihenList = new List<IhenBase>();
    public LinkedList<GameObject> _decoList = new LinkedList<GameObject>();
    public LinkedList<GameObject> _ihenobjList = new LinkedList<GameObject>();
    public int first_time = 0;
    private int A2create = 1;
    private int A1create = 1;
    public Vector3 Ihenpoint = Vector3.zero;
    private Vector3 Conectpoint_ihenFWD = new Vector3 (72 ,0 ,36);
    private Vector3 Conectpoint_ihenBWD = new Vector3 (-72 ,0 ,-36);
    public bool isIhen;
    private System.Random randomGenerator;
    private int trueCount = 0;  
    private int falseCount = 0;

    


    void Start()
    {
        _player._playerEvent.AddListener(OPEvent);
        _routeChecker._RouteEvent .AddListener(OPRoute);
        LoadPrefabs();
        Transform path = this.transform;
        randomGenerator = new System.Random((int)System.DateTime.Now.Ticks);
    }
 
 
    private void LoadPrefabs()
    {
        foreach (string prefabName in _prefabNames)  //https://www.sejuku.net/blog/41892 (foreachループ)
        {
            GameObject prefab = Resources.Load<GameObject>(prefabName);
            if (prefab != null)
            {
                _prefabList.Add(prefab);   //ロードした異変をリストに入れる（後にindexで異変の個数を用いるため）
                Debug.Log($"Loaded prefab: {prefabName}");
            }
            else
            {
                Debug.LogError($"Prefab not found: {prefabName}");  //$を使うと文字列補間を使うと、文字列の中に {} で囲まれた変数や式を挿入することができる
            }
        }
    }


    private bool checkisIhen()
    {
        int randomcount2;
        int randomfigure = randomGenerator.Next(0, 201);     
        int randomcount = randomGenerator.Next(0,220);

        if(0 <= randomcount && randomcount < 106)
        {
            randomcount2 = 2;
        }
        else if(105 < randomcount && randomcount < 200)
        {
            randomcount2 = 3;
        }
        else if(199 < randomcount && randomcount < 215)
        {
            randomcount2 = 1;
        }
        else
        {
            randomcount2 = 4;
        }
        
        if (0 < randomfigure && randomfigure < 103)
        {
            if(trueCount < randomcount2)
            {
                trueCount++;
                falseCount = 0;
                return true;
            }
            else
            {
                falseCount++;
                trueCount = 0;
                return false;
            }          
        }
        else
        {
            if(falseCount < randomcount2)
            {
                falseCount++;
                trueCount = 0;
                return false;
            }
            else
            {
                trueCount++;
                falseCount = 0;
                return true;
            }          
        }
    }

 
    public void CreateObjects(bool isForward, bool firsttime)
    {
        isIhen = firsttime ? false : checkisIhen();

        if (isIhen == true) 
        {
            Debug.Log("isIhen.true");
        }
        else
        {
            Debug.Log("isIhen.false");
        }


        int index = (isIhen) ? IhenObjectIndex() : -1;
        CreateIhenObjects(isForward, index);

        int index2 = _prefabList.Count;

        CheckAndDeletePath(isForward, index2);
    }

 
    private int IhenObjectIndex()
    {
        return Random.Range(0, _prefabList.Count);
    }
 
    private void CreateIhenObjects(bool isForward, int index)
    {
        int i = 0;
        foreach (GameObject prefab in _prefabList)
        {
            if (prefab == null)
            {
                Debug.LogError($"Prefab is null. Skipping instantiation.{prefab}");
                continue;
            }

            GameObject obj = Instantiate(prefab, Vector3.zero, Quaternion.identity);  
            
            
            obj.transform.SetParent(this.transform);
            IhenBase ihen = obj.GetComponent<IhenBase>();

            if (ihen != null)
            {
                ihen.Init(isForward);
                ihen.SetIhen(i == index , isForward);    //リストの中から一つ選ぶ
                _ihenList.Add(ihen);
                AddDecoList(obj, isForward);
            }
            else
            {
                Debug.LogError($"IhenBase component is missing on the instantiated object.{prefab}");
            }

            i++;

        }
    }
    public void AddDecoList(GameObject obj, bool isForward)
    {
        if (isForward)
        {
            Debug.Log("Add Forward obj to decoList");
            _decoList.AddFirst(obj);
        }
        else
        {
            Debug.Log("Add Backward obj to decoList");
            _decoList.AddLast(obj);
        }
    }

    public void AddihenobjList(GameObject ihenobj, bool isForward)
    {
        if (isForward)
        {
            Debug.Log("Add Forward obj to ihenobjList");
            _ihenobjList.AddFirst(ihenobj);
        }
        else
        {
            Debug.Log("Add Backward obj to ihenobjList");
            _ihenobjList.AddLast(ihenobj);
        }
    }

    private void CheckAndDeletePath(bool isForward , int index2 )
    {
        if (_decoList.Count >= index2 + 1)   //(_decoList.Count >= index2 * 2 + 1)にしたほうがいいかも
        {
            if((isIhen  == false && _ihenobjList.Count >= 1)  || _ihenobjList.Count >= 2)
            {
                if (isForward)
                {
                    GameObject Ihenobj = _ihenobjList.Last.Value;
                    _ihenobjList.RemoveLast();
                    Destroy(Ihenobj);
                }
                else
                {
                    GameObject Ihenobj = _ihenobjList.First.Value;
                    _ihenobjList.RemoveFirst();
                    Destroy(Ihenobj);
                }
            }
            
            int i;
            for(i = 1; i <= index2; i++)  
            {              
                if (isForward)
                {
                    GameObject Obj = _decoList.Last.Value;
                    _decoList.RemoveLast();
                    Destroy(Obj);                   
                }
                else
                {
                    GameObject Obj = _decoList.First.Value;
                    _decoList.RemoveFirst();
                    Destroy(Obj);
                }
            } 
            
        }    
    }
        


    private void OPEvent(Player.PlayerEventParams eventParams)
    {
        if (eventParams.EventType == Player.PlayerEventParams.Type.TouchGateA2Forward)
        {
            if(A2create == 1)
            {
                if(first_time == 0)
                {
                    CreateObjects(false, true);
                    first_time ++;                   
                }   
                else
                {
                    CreateObjects(false, false);
                    first_time ++;                 
                }
                A2create = 0;          
            }
            Ihenpoint = Ihenpoint + Conectpoint_ihenBWD; 
        }
            
        else if (eventParams.EventType == Player.PlayerEventParams.Type.TouchGateA1Backward)
        {
            if(A1create == 1)
            {
                if(first_time == 0)
                {
                    CreateObjects(true, true);
                    first_time ++;                
                }   
                else
                {
                    CreateObjects(true, false);
                    first_time ++;                 
                }
                A1create = 0;  
            }
            Ihenpoint = Ihenpoint + Conectpoint_ihenFWD;
        }

        else if (eventParams.EventType == Player.PlayerEventParams.Type.TouchGateA2Backward)  //ここから下二つは生成が片側に偏ることの対策
        {
            if(A2create == 1)
            {
                A2create = 0;
            }
            if(A1create == 0)
            {
                A1create = 1;          
            }          
        }
        else if (eventParams.EventType == Player.PlayerEventParams.Type.TouchGateA1Forward)
        {
            if(A1create == 1)
            {
                A1create = 0;
            }
            if(A2create == 0)
            {
                A2create = 1;
            } 
        }
        Debug.Log($"異変の位置.{Ihenpoint}");
    }
   
   
    private void  OPRoute(RouteChecker.RouteEventParams routeParms)
    {
        if (routeParms.RouteType == RouteChecker.RouteEventParams.Type.A2toA2)
        {
                Ihenpoint = Ihenpoint + Conectpoint_ihenFWD;      
        }

        else if (routeParms.RouteType == RouteChecker.RouteEventParams.Type.A1toA1)
        {
                Ihenpoint = Ihenpoint + Conectpoint_ihenBWD;
        }
        Debug.Log($"異変の位置.{Ihenpoint}");
    }
}