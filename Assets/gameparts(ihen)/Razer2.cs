using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Razer2 : IhenBase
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
    GameObject[] Razer2array = new GameObject[]
    {
        Resources.Load<GameObject>("decoration/action/razer2ihen"),
    };
    GameObject Razer2_ihen = Razer2array[Random.Range(0, Razer2array.Length)];


    Destroy(this.gameObject);
    GameObject Razer2_ihenobj = Instantiate(Razer2_ihen, transform.position, transform.rotation);
    // ここでIhenControlインスタンスを取得し、decoListに追加
    IhenControl ihenControl = FindObjectOfType<IhenControl>();

    if (ihenControl != null)
    {
      Razer2_ihenobj.transform.SetParent(ihenControl.transform);
      ihenControl.AddihenobjList(Razer2_ihenobj, isForward);      
    }    
  }
}