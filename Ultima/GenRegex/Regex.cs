using System;
using System.Diagnostics.Contracts;
using System.Text.RegularExpressions;

namespace Ultima {
  internal class GenRegex {

    /** 
     <summary>GenRegex
     translate "markup" regex to a regex
     '  ': two spaces, required space
     ' ': single space, optional space
     '#-d': signed decimal number
     '#d': decimal number
     '#h': hex number (without prefix!)
     </summary>
     <param name="r">markup regex</param>
    */


    // non capture group (?: )
    public static Regex Regex(string r) {
      Contract.Ensures(Contract.Result<Regex>() != null);
      string tt = r;
      tt=tt.Replace("  ", @"\s+"); //required space
      tt=tt.Replace(" ", @"\s*");
      tt=tt.Replace("#-d", @"-?\d+");
      tt=tt.Replace("#d", @"\d+");
      tt=tt.Replace("#h", @"[0-9a-fA-F]+");
      //Console.WriteLine("gr {0}", tt);
      return new Regex(tt);
    }
  }
}