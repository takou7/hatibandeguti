using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Poster6 : IhenBase
{
  private readonly Vector3 POSITION_FWD = new Vector3(44f, 2.3f, 20.87f);
  private readonly Vector3 POSITION_BWD = new Vector3(-44f, 2.3f, -20.87f);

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
    GameObject[] Poster6array = new GameObject[]
    {
        Resources.Load<GameObject>("decoration/poster/Poster6_1"),
        Resources.Load<GameObject>("decoration/poster/Poster6_2")
    };
    GameObject Poster6_ihen = Poster6array[Random.Range(0, Poster6array.Length)];


    Destroy(this.gameObject);
    GameObject Poster6_ihenobj = Instantiate(Poster6_ihen, transform.position, transform.rotation);
    // ここでIhenControlインスタンスを取得し、decoListに追加
    IhenControl ihenControl = FindObjectOfType<IhenControl>();

    if (ihenControl != null)
    {
      Poster6_ihenobj.transform.SetParent(ihenControl.transform);
      ihenControl.AddihenobjList(Poster6_ihenobj, isForward);      
    }    
  }
}