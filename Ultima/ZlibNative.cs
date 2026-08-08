// // Nika 6/20/2021
// //
// //
using System;
using System.IO;
using System.IO.Compression;

namespace Ultima {
  public class ZlibNative {
    public ZlibNative() {
    }


    /// <summary>
    /// Decompresses array of bytes.
    /// </summary>
    /// <param name="dest">Destination byte array.</param>
    /// <param name="destLength">Destination length (Sets it).</param>
    /// <param name="source">Source byte array.</param>
    /// <param name="sourceLength">Source length.</param>
    /// <returns>Error</returns>
    /// 


    //https://datatracker.ietf.org/doc/html/rfc1950 (zlib)
    //borrowed parts from classicuo
    public static MemoryStream DecompressStream(ref int destLength, byte[] source, int sourceLength) {
      IProfile lp = new NoProfile();
      MemoryStream ms = new MemoryStream();
      destLength = 0;
      try {
        lp.LWrite("decompress 0");
        MemoryStream stream = new MemoryStream(source);
        var ds = new DeflateStream(stream, CompressionMode.Decompress);
        lp.LWrite("decompress 1");
        int CMF = stream.ReadByte();
        int Flag = stream.ReadByte();
        int CompressionInfo = ((CMF >> 4) & 0xF); // 7 when CM==8 --> 32k window
        int CompressionMethod = (CMF & 0xF);     // 8= deflate LZ77 (used by gzip and PNG)
        int dict = (Flag >> 5) & 1;
        int level = (Flag >> 6) & 3; //0 fast 3 max
        int check = (Flag & 0x1f); //used to make %31 equal to 0

        bool error = false;
        if (CompressionMethod != 8) { error = true; Console.WriteLine("wrong compression method {0}", CompressionMethod); }
        if (CompressionInfo != 7) { error = true; Console.WriteLine("wrong compression info {0}", CompressionInfo); }
        if (dict != 0) { error = true; Console.WriteLine("dict not 0 {0}", dict); }
        if (((CMF * 256 + Flag) % 31) != 0) { error = true; Console.WriteLine("wrong checksum {0} {1}", CMF, Flag); }
        //if (error) return null;
        lp.LWrite("decompress 2");
        ds.CopyTo(ms);
        lp.LWrite("decompress 3");
        stream.Seek(-4, SeekOrigin.End);
        byte a0 = (byte)stream.ReadByte();
        byte a1 = (byte)stream.ReadByte();
        byte a2 = (byte)stream.ReadByte();
        byte a3 = (byte)stream.ReadByte();
        uint vv = (uint)((a0 << 24) + (a1 << 16) + (a2 << 8) + a3);        
       
        uint hh=HashAdler32(  ms.ToArray());
        if (hh!=vv) {
          Console.WriteLine("adler error {0:X8} {1:X8}",vv,hh);
        //  return null;
        }
        lp.LWrite("decompress 4");
        //        Console.WriteLine("addler {0:X8}", hh);
      } catch (Exception e) {
        Console.WriteLine("zlib error {0}", e);
        return null;
      }
      destLength = (int)ms.Length;
      return ms;

    }

    //based on info from classicuo code
    public static ZLibError Decompress(byte[] dest, ref int destLength, byte[] source, int sourceLength) {
      MemoryStream ms = DecompressStream(ref destLength, source, sourceLength);
      if (ms == null) return ZLibError.DataError;
      var dd = ms.ToArray();
      for (int i = 0; i < dd.Length; i++) {
        if (i >= dest.Length) {
          //            Console.WriteLine("{0} {1:X}", i, dd[i]);
          Console.WriteLine("#85 error? {0} {1} {2}", destLength, dd.Length, dest.Length);
          return ZLibError.DataError;

        }
        dest[i] = dd[i];
      }
      return ZLibError.Okay;
    }

    //compress see classic uo code!
    //inpractice: spit out a header, calculate adler32 and append that 
    public static MemoryStream Compress(MemoryStream src) {
      Console.WriteLine("compress {0}", src.Length);
      MemoryStream out1 = new MemoryStream();
      MemoryStream out2 = new MemoryStream();
      //var d = src.ToArray();
      int cmf = 0x78;
      int flag = 0x40;
      int mod = 31 - ((cmf * 256 + flag) % 31);
      out2.WriteByte((byte)cmf);
      out2.WriteByte((byte)(flag + mod));
      //uint ha = LegacyMULConverter.HashAdler32(src.ToArray());
      //Console.WriteLine("compressing");

      DeflateStream df = new DeflateStream(out1, CompressionMode.Compress, true); //no level???
      src.CopyTo(df);
      df.Flush();
      df.Dispose();
      out1.Seek(0, SeekOrigin.Begin);
      out1.CopyTo(out2);
      out1.Dispose();


      var v=HashAdler32(src.ToArray());
      out2.WriteByte((byte)((v >> 24) & 0xff)); //MSB first
      out2.WriteByte((byte)((v >> 16) & 0xff));
      out2.WriteByte((byte)((v >>  8) & 0xff));
      out2.WriteByte((byte)((v >>  0) & 0xff));
      out2.Flush();
      //Console.WriteLine("done {0} addler {1:X8}", out2.Length,v);
      return out2;
    }

    public static void test() {
      MemoryStream data = new MemoryStream();
      Console.WriteLine("writing");
      for (int i=0;i<100;i++) data.WriteByte((byte)i);
      data.Seek(0, SeekOrigin.Begin);
      Console.WriteLine("compress");
      var res = ZlibNative.Compress(data);
      Console.WriteLine("bytes");
      byte[] bytes = res.ToArray();
      int ll = 0;
      Console.WriteLine("decompress");
      MemoryStream rr =ZlibNative.DecompressStream(ref  ll, bytes, bytes.Length);
      Console.WriteLine("seek");
      rr.Seek(0, SeekOrigin.Begin);
      Console.WriteLine("zlib {0} {1}",ll,bytes.Length);
      using (BinaryReader bin = new BinaryReader(rr)) {
        for (int i = 0; i < 100; i++) {
          byte b = bin.ReadByte();
          Console.Write("{0} {1}", i, b);
        }
      }
    }
    public static void test2() {
      MemoryStream data = new MemoryStream();
      Console.WriteLine("writing");
      for (int i = 0; i < 100; i++) data.WriteByte((byte)0);
      data.Seek(0, SeekOrigin.Begin);
      Console.WriteLine("compress");
      var res = ZlibNative.Compress(data);
      Console.WriteLine("bytes");
      byte[] bytes = res.ToArray();
      int ll = 0;
      Console.WriteLine("decompress");
      MemoryStream rr = ZlibNative.DecompressStream(ref ll, bytes, bytes.Length);
      Console.WriteLine("seek");
      rr.Seek(0, SeekOrigin.Begin);
      Console.WriteLine("zlib {0} {1}", ll, bytes.Length);
      using (BinaryReader bin = new BinaryReader(rr)) {
        for (int i = 0; i < 100; i++) {
          byte b = bin.ReadByte();
          Console.Write("#{0} {1}", i, b);
        }
      }
    }


    public static uint HashAdler32(byte[] d) {
      uint s1 = 1;
      uint s2 = 0;

      for (int i = 0; i < d.Length; i++) {
        s1 = (s1 + d[i]) % 65521;
        s2 = (s2 + s1) % 65521;
      }
      //Console.WriteLine("addler32 len:{0} {1:X4} {2:X4}", d.Length, s2, s1);

      return (s2 << 16) | s1;
    }
  }

  public enum ZLibError {
    DataError,
    Okay
  }
}
