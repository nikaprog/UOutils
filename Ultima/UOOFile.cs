// //
// // 7/17/2022
// // by Nika
// //

//
// outlands new data format... it seems to be huffman encoded
//

using System;
using System.Collections.Generic;
using System.IO;

namespace Ultima {
  public class UOOFile {
    string file;
    Dictionary<uint, EntryUOO> index = new Dictionary<uint, EntryUOO>();
    public UOOFile() {
      file = "/home/max/tmp/xxH/Outlands-16 jul 2022/Ultima Online Outlands//gumps.uoo";


      Index();
      Dump(3);
    }

    private void Dump(uint v) {
      MemoryStream ms = Get(v);
      if (ms==null) { Console.WriteLine("{0} null", v);  return; }
      var br = new BinaryReader(ms);
      for (int i=0; i<ms.Length; i++) {
        var x = br.ReadChar();
        if (i % 16 == 0) Console.WriteLine();
        Console.Write("{0:X}", x);
      }
    }

    void Index() {
      using (var stream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read)) {
        var br = new BinaryReader(stream);
        int xx;
        xx = br.ReadInt32();
        if (xx != 0x1e7fab6d) {
          Console.WriteLine("magic {0:X}", xx);
        }
        xx = br.ReadInt32(); //not sure
        Console.WriteLine("xx {0:X}", xx);
        Console.WriteLine("size {0}", stream.Length);
        while (stream.Position < stream.Length) {
          EntryUOO oo = new EntryUOO();
          oo.pos = stream.Position;
          oo.idx = br.ReadUInt32();
          oo.len = br.ReadUInt32();
          if (oo.len == 0) break;
          oo.w = br.ReadUInt16();
          oo.h = br.ReadInt16();
          Console.WriteLine("{0} {1:X} {2}", oo.idx, oo.pos, oo.len);
          if (index.ContainsKey(oo.idx)) {
            Console.WriteLine("dup!");
          } else {
            index.Add(oo.idx, oo);
          }
          stream.Seek(oo.pos + 8 + oo.len, SeekOrigin.Begin);
        }
      }
    }
      MemoryStream Get(uint idx) {
      //Console.WriteLine("g0");
        using (var stream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read)) {
        //Console.WriteLine("g1");
        var br = new BinaryReader(stream);
        //Console.WriteLine("g2");
        if (!index.ContainsKey(idx)) return null;
        //Console.WriteLine("g3");
        EntryUOO oo = index[idx];
        //Console.WriteLine("g4");
        stream.Seek(oo.pos+6*4, SeekOrigin.Begin);
        //Console.WriteLine("g5");
        byte[] inp = br.ReadBytes((int)(oo.len - 16));
        //Console.WriteLine("g6");
        //byte[] outp = new byte[e.origlength+100];
        int len = 0;
        //Console.WriteLine("g7");
        var xxx = ZlibNative.DecompressStream(ref len, inp, (int)(oo.len - 16));
        //Console.WriteLine("g8");
        Console.WriteLine("decompress {0} {1}", oo.len, len);
        //Console.WriteLine("g10");
        xxx.Seek(0, SeekOrigin.Begin);
        //Console.WriteLine("g11");
        return xxx;
        }
      }


    private class EntryUOO {
      internal long pos;
      internal uint idx;
      internal uint len;
      internal ushort w;
      internal short h;
    }
  }
}
