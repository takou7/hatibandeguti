using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bulletin : IhenBase
{
  private readonly Vector3 POSITION_FWD = new Vector3(36.5f, 0f, 18f);
  private readonly Vector3 POSITION_BWD = new Vector3(-36.5f, 0f, -18f);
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
    GameObject[] Bulletinarray = new GameObject[]
    {
        Resources.Load<GameObject>("decoration/Bulletin/BulletinSetihen1"),
        Resources.Load<GameObject>("decoration/Bulletin/BulletinSetihen2"),
        Resources.Load<GameObject>("decoration/Bulletin/BulletinSetihen3"),
        Resources.Load<GameObject>("decoration/Bulletin/BulletinSetihen4"),
    };
    GameObject Bulletin_ihen = Bulletinarray[Random.Range(0, Bulletinarray.Length)];


    Destroy(this.gameObject);
    GameObject Bulletin_ihenobj = Instantiate(Bulletin_ihen, transform.position, transform.rotation);
    // ここでIhenControlインスタンスを取得し、decoListに追加
    IhenControl ihenControl = FindObjectOfType<IhenControl>();

    if (ihenControl != null)
    {
      Bulletin_ihenobj.transform.SetParent(ihenControl.transform);
      ihenControl.AddihenobjList(Bulletin_ihenobj, isForward);      
    }    
  }
}
