using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door2 : IhenBase
{
  private readonly Vector3 POSITION_FWD = new Vector3(37.5f, 0.1f, 14.94f);
  private readonly Vector3 POSITION_BWD = new Vector3(-37.5f, 0.1f, -14.94f);
  private readonly Vector3 ROTATION_FWD = new Vector3(0f, 180f, 0f);
  private readonly Vector3 ROTATION_BWD = new Vector3(0f, 0f, 0f);
  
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
    GameObject[] Door2array = new GameObject[]
    {
        Resources.Load<GameObject>("decoration/door/doorihen2"),
        Resources.Load<GameObject>("decoration/door/doorihen3"),
        Resources.Load<GameObject>("decoration/door/doorihen5")
    };
    GameObject Door2_ihen = Door2array[Random.Range(0, Door2array.Length)];


    Destroy(this.gameObject);
    GameObject Door2_ihenobj = Instantiate(Door2_ihen, transform.position, transform.rotation);
    // ここでIhenControlインスタンスを取得し、decoListに追加
    IhenControl ihenControl = FindObjectOfType<IhenControl>();

    if (ihenControl != null)
    {
      Door2_ihenobj.transform.SetParent(ihenControl.transform);
      ihenControl.AddihenobjList(Door2_ihenobj, isForward);      
    }    
  }
}
