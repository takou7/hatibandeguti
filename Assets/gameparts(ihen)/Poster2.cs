using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Poster2 : IhenBase
{
  private readonly Vector3 POSITION_FWD = new Vector3(28f, 2.3f, 20.87f);
  private readonly Vector3 POSITION_BWD = new Vector3(-28f, 2.3f, -20.87f);
  private readonly Vector3 ROTATION_FWD = new Vector3(0f, 90f, 0f);
  private readonly Vector3 ROTATION_BWD = new Vector3(0f, 90f, 0f);
  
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
    GameObject[] Poster2array = new GameObject[]
    {
        Resources.Load<GameObject>("decoration/poster/poster2_1"),
        Resources.Load<GameObject>("decoration/poster/poster2_2"),
        Resources.Load<GameObject>("decoration/poster/poster2_3")
    };
    GameObject Poster2_ihen = Poster2array[Random.Range(0, Poster2array.Length)];


    Destroy(this.gameObject);
    GameObject Poster2_ihenobj = Instantiate(Poster2_ihen, transform.position, transform.rotation);
    // ここでIhenControlインスタンスを取得し、decoListに追加
    IhenControl ihenControl = FindObjectOfType<IhenControl>();

    if (ihenControl != null)
    {
      Poster2_ihenobj.transform.SetParent(ihenControl.transform);
      ihenControl.AddihenobjList(Poster2_ihenobj, isForward);      
    }    
  }
}