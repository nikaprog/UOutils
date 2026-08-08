// //
// // 10/20/2024
// // by Nika
// //
using System;
namespace Ultima {
  abstract class IProfile : IDisposable {
    abstract public void Dispose();
    abstract public void LWrite(string format, params object[] args);


  }
  class Profile : IProfile {
    static DateTime start = DateTime.UtcNow;
    static bool GEnable = false;
    static public void Write(string format, params object[] args) {
      if (GEnable) {
        var n = DateTime.UtcNow;
        var dif = n - start;
        Console.Write("p:{0} ", dif.TotalSeconds);
        start = n;
      }
      Console.WriteLine(format, args);

    }
    static public void Trace() {
      System.Diagnostics.StackTrace t = new System.Diagnostics.StackTrace();
      Console.WriteLine("{0}", t);
    }

    //as instance

    DateTime lstart = DateTime.MinValue;
    DateTime llast = DateTime.MinValue;

    public Profile() {


      lstart = DateTime.UtcNow;
      llast = lstart;
      Console.WriteLine("lp:start");
    }
    override public void LWrite(string format, params object[] args) {

      var dif1 = DateTime.UtcNow - lstart;
      var dif2 = DateTime.UtcNow - llast;

      Console.Write("lp:{0} {1} ", dif1.TotalSeconds, dif2.TotalSeconds);
      Console.WriteLine(format, args);

      llast = DateTime.UtcNow;
    }

    override public void Dispose() {

      var dif1 = DateTime.UtcNow - lstart;
      var dif2 = DateTime.UtcNow - llast;
      Console.Write("lp:{0} {1} ", dif1.TotalSeconds, dif2.TotalSeconds);
      Console.WriteLine("end");
    }
  }
  class NoProfile : IProfile {
    override public void Dispose() { }
    override public void LWrite(string format, params object[] args) { }
  }
}
