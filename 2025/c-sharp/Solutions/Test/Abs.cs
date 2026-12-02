using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test
{
  public abstract class Abs
  {
    public Abs()
    {
      // this is ok because this method should always just modify abstract class parameters not child
      Init();
    }
    public virtual void Init()
    {
      int i = 0;
    }
  }

  public class Child : Abs
  {
    public override void Init()
    {
      int x = 0;
    }
  }
}
