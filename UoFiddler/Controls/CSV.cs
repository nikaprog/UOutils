/***************************************************************************
 *
 * $Author: Turley
 * 
 * "THE BEER-WARE LICENSE"
 * As long as you retain this notice you can do whatever you want with 
 * this stuff. If we meet some day, and you think this stuff is worth it,
 * you can buy me a beer in return.
 *
 ***************************************************************************/

using System;
using System.Collections.Generic;
using System.IO;

namespace FiddlerControls {
    internal class CSVWriter {
        StreamWriter Tex;
        char sep = ';';
        internal bool Open(string FileName) {
            try {
                Tex = new StreamWriter(new FileStream(FileName, FileMode.Create, FileAccess.ReadWrite));
            } catch (Exception e) {
        Console.WriteLine(e.Message);
                return false;
            }
            return true;
        }

        string Field(object str) {
          string tmp = str == null ? "" : str.ToString();
            if (tmp.Contains(""+sep) || tmp.Contains("\n") || tmp.StartsWith("\"")) { //reasons to wrap?
                return "\"" + tmp.Replace("\"", "\"\"") + "\""; 
            } else {
                return tmp;
            }
        }
        //simply always use quotes
        internal void Write(params object [] val) {
            string str = "";
            if (val.Length == 0) return;
            str += Field(val[0]);
            for (int i = 1; i < val.Length; i++) {
                str += sep + Field(val[i]);
            }
            Tex.WriteLine(str);
        }
    internal void Close() {
      Tex.Close();
    }
  }
    internal class CSVReader {
        StreamReader Tex;
        char sep = ';';
    internal bool Open(string FileName) {
      try {
        Tex = new StreamReader(FileName);
      } catch (Exception e) {
        Console.WriteLine(e.Message);
        return false;
      }
      return true;
    }

        internal string[] Read() {

            string str = Tex.ReadLine();
            List<string> strs = new List<string>();
            if (str == null) return null;
            int idx = 0;
            while (idx < str.Length) {
                if (str[idx]=='"') { //wrapped?
                    string tmp="";
                    idx++;
                    while (idx < str.Length) {
                        if (str[idx]=='"' && idx+1<str.Length && str[idx+1]=='"') {
                            tmp += '"';
                            idx += 2;
                            continue;
                        }
                        if (str[idx]!='"') {
                            tmp += str[idx];
                            idx++;
                            continue;
                        }
                        break;
                    }
                    idx += 2; //skip sep 
                    strs.Add(tmp);
                } else {
                    int strt = idx;  // abc;cde;efg
                    while (idx < str.Length && str[idx] != sep) idx++;
                    strs.Add(str.Substring(strt, idx - strt));
                    idx++; //skip sep
                }
            }
            return strs.ToArray();
        }

    }
}
