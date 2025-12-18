using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SurveillanceCamera : IhenBase
{
  private readonly Vector3 POSITION_FWD = new Vector3(65f, 5.65f, 16f);
  private readonly Vector3 POSITION_BWD = new Vector3(-65f, 5.65f, -16f);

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
    GameObject[] SurveillanceCamera = new GameObject[]
    {
        Resources.Load<GameObject>("decoration/camera/SurveillanceCamera_2"),
        Resources.Load<GameObject>("decoration/camera/SurveillanceCamera_3"),
        Resources.Load<GameObject>("decoration/camera/SurveillanceCamera_4")
    };
    GameObject SurveillanceCamera_ihen = SurveillanceCamera[Random.Range(0, SurveillanceCamera.Length)];


    Destroy(this.gameObject);
    GameObject SurveillanceCamera_ihenobj = Instantiate(SurveillanceCamera_ihen, transform.position, transform.rotation);
    // ここでIhenControlインスタンスを取得し、decoListに追加
    IhenControl ihenControl = FindObjectOfType<IhenControl>();

    if (ihenControl != null)
    {
      SurveillanceCamera_ihenobj.transform.SetParent(ihenControl.transform);
      ihenControl.AddihenobjList(SurveillanceCamera_ihenobj, isForward);      
    }    
  }
}