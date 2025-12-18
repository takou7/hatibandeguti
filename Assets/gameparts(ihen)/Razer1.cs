using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Razer1 : IhenBase
{
  private readonly Vector3 POSITION_FWD = new Vector3(49f, 0f, 18f);
  private readonly Vector3 POSITION_BWD = new Vector3(-49f, 0f, -18f);

  private readonly Vector3 ROTATION_FWD = new Vector3(0f, 90f, 0f);
  private readonly Vector3 ROTATION_BWD = new Vector3(0f, -90f, 0f);
  
  override public void Init(bool isForward)
  {
    base.Init(isForward);
    IhenControl ihenControl = FindObjectOfType<IhenControl>();
 
    if (isForward)
    {
      this.gameObject.transform.localPosition = POSITION_FWD + ihenControl.Ihenpoint;
      this.gameObject.transform.localEulerAngles = ROTATION_FWD;
    }
    else
    {
      this.gameObject.transform.localPosition = POSITION_BWD + ihenControl.Ihenpoint;
      this.gameObject.transform.localEulerAngles = ROTATION_BWD;
    }
  }
 
  override protected void DoIhen(bool isForward)
  {
    GameObject[] Razer1array = new GameObject[]
    {
        Resources.Load<GameObject>("decoration/action/razer1ihen"),
        Resources.Load<GameObject>("decoration/action/human"),
        Resources.Load<GameObject>("decoration/action/darumaihen"),
        Resources.Load<GameObject>("decoration/action/darumaihen")
    };
    GameObject Razer1_ihen = Razer1array[Random.Range(0, Razer1array.Length)];


    Destroy(this.gameObject);
    GameObject Razer1_ihenobj = Instantiate(Razer1_ihen, transform.position, transform.rotation);
    // ここでIhenControlインスタンスを取得し、decoListに追加
    IhenControl ihenControl = FindObjectOfType<IhenControl>();

    if (ihenControl != null)
    {
      Razer1_ihenobj.transform.SetParent(ihenControl.transform);
      ihenControl.AddihenobjList(Razer1_ihenobj, isForward);      
    }    
  }
}