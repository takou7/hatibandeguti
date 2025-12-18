using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Poster1 : IhenBase
{
  private readonly Vector3 POSITION_FWD = new Vector3(24f, 2.3f, 20.87f);
  private readonly Vector3 POSITION_BWD = new Vector3(-24f, 2.3f, -20.87f);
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
    /*テクスチャ変えるだけなら下のような操作をする
    Renderer renderer = this.gameObject.GetComponent<Renderer>();
    renderer.material.mainTexture = Resources.Load<Texture>("decoration/poster/PosterMaterial2");
    */

    GameObject[] Poster1array = new GameObject[]
    {
        Resources.Load<GameObject>("decoration/poster/poster1_1"),
        Resources.Load<GameObject>("decoration/poster/poster1_2")
    };
    GameObject Poster1_ihen = Poster1array[Random.Range(0, Poster1array.Length)];


    Destroy(this.gameObject);
    GameObject Poster1_ihenobj = Instantiate(Poster1_ihen, transform.position, transform.rotation);
    // ここでIhenControlインスタンスを取得し、decoListに追加
    IhenControl ihenControl = FindObjectOfType<IhenControl>();

    if (ihenControl != null)
    {
      Poster1_ihenobj.transform.SetParent(ihenControl.transform);
      ihenControl.AddihenobjList(Poster1_ihenobj, isForward);      
    }   
  }
}