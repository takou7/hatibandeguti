using System.Collections;
using System.Collections.Generic;
using UnityEngine;

abstract public class IhenBase : MonoBehaviour  //https://rainbow-engine.com/csharp-abstract-howto/ (abstract抽象クラスとは)
{
  protected bool _isIhen;  //https://yuyu-code.com/programming-languages/c-sharp/access-modifiers/ (アクセス修飾子)
 
  public void SetIhen(bool isIhen, bool isForward)
  {
    _isIhen = isIhen;
    if (_isIhen)
    {
      DoIhen(isForward);
    }
  }
 
  virtual public void Init(bool isForward)  //https://qiita.com/kumokumocc/items/2f09fef591d651ee1617 (virtual,overideの意味がわかる例)
  {
    _isIhen = false;
  }
 
  abstract protected void DoIhen(bool isForward );
}
