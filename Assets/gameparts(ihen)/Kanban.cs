using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Kanban : IhenBase
{
  private readonly Vector3 POSITION_FWD = new Vector3(29.95f, 5.35f, 18f);
  private readonly Vector3 POSITION_BWD = new Vector3(-29.95f, 5.35f, -18f);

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
    GameObject[] Kanbanarray = new GameObject[]
    {
        Resources.Load<GameObject>("decoration/kanban/ihen_hyouzi"),
        Resources.Load<GameObject>("decoration/kanban/ihen_hyouzi_1"),
        Resources.Load<GameObject>("decoration/kanban/ihen_hyouzi_2"),
        Resources.Load<GameObject>("decoration/kanban/ihen_hyouzi_3"),
        Resources.Load<GameObject>("decoration/kanban/ihen_hyouzi_4")
    };
    GameObject Kanban_ihen = Kanbanarray[Random.Range(0, Kanbanarray.Length)];


    Destroy(this.gameObject);
    GameObject Kanban_ihenobj = Instantiate(Kanban_ihen, transform.position, transform.rotation);
    // ここでIhenControlインスタンスを取得し、decoListに追加
    IhenControl ihenControl = FindObjectOfType<IhenControl>();

    if (ihenControl != null)
    {
      Kanban_ihenobj.transform.SetParent(ihenControl.transform);
      ihenControl.AddihenobjList(Kanban_ihenobj, isForward);      
    }   
  }
}