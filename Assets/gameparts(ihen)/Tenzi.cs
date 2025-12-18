using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tenzi : IhenBase
{
  private readonly Vector3 POSITION_FWD = new Vector3(36f, 0f, 18.6f);
  private readonly Vector3 POSITION_BWD = new Vector3(-36f, 0f, -18.6f);

  private readonly Vector3 ROTATION_FWD = new Vector3(0f, 0f, 0f);
  private readonly Vector3 ROTATION_BWD = new Vector3(0f, 180f, 0f);
  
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
    GameObject[] Tenziarray = new GameObject[]
    {
        Resources.Load<GameObject>("decoration/tenzi/tenzi_B2"),
        Resources.Load<GameObject>("decoration/tenzi/tenzi_B3"),
        Resources.Load<GameObject>("decoration/tenzi/tenzi_B4"),
        Resources.Load<GameObject>("decoration/tenzi/tenzi_B5")
    };
    GameObject tenzi_ihen = Tenziarray[Random.Range(0, Tenziarray.Length)];


    Destroy(this.gameObject);
    GameObject tenzi_ihenobj = Instantiate(tenzi_ihen, transform.position, transform.rotation);
    // ここでIhenControlインスタンスを取得し、decoListに追加
    IhenControl ihenControl = FindObjectOfType<IhenControl>();

    if (ihenControl != null)
    {
      tenzi_ihenobj.transform.SetParent(ihenControl.transform);
      ihenControl.AddihenobjList(tenzi_ihenobj, isForward);      
    }    
  }
}