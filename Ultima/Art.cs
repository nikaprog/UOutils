#region References
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Security.Cryptography;
using Ultima.Helpers;

#endregion

namespace Ultima
{
    public sealed class Art
    {

       
      
//MS caps?
        private static FileIndex m_FileIndex = new FileIndex(
            Files.GetMulPath("Artidx.mul"), Files.GetMulPath("Art.mul"), Files.GetMulPath("artLegacyMUL.uop"), 0x10000 /*0x13FDC*/, 4, ".tga", 0x13FDC);

    //private static Bitmap[] m_Cache;
    private static Dictionary<int, Bitmap> Cache = new Dictionary<int, Bitmap>();
    //    private static bool[] m_Removed;
    private static HashSet<int> Removed = new HashSet<int>();
        private static readonly Hashtable m_patched = new Hashtable();
        public static bool Modified = false;

        private static byte[] m_StreamBuffer;
        private static byte[] Validbuffer;
       
        private struct CheckSums
        {
           // public byte[] checksum;
            public int pos;
            public int length;
            public int index;
        }

        static Art()
        {
            //m_Cache = new Bitmap[GetIdxLength()];
            //m_Removed = new bool[GetIdxLength()];
        }

        public static int GetMaxItemID()
        {


            if (GetIdxLength() == 0xC000)
                return 0x7FFF;

            if (GetIdxLength() == 0x13FDC)
                return 0xFFDB;

            return 0x3FFF;
        }

        public static bool IsUOAHS()
        {
            return (GetIdxLength() == 0x13FDC);
        }

        public static ushort GetLegalItemID(int itemID, bool checkmaxid=true)
        {
            if (itemID < 0)
            {
                Console.WriteLine("not legal id {0:X}", itemID);
                return 0;
            }

            if (checkmaxid)
            {
                int max = GetMaxItemID();
                if (itemID > max)
                {
                    Console.WriteLine("not legal id {0:X}", itemID);
                     return 0;
            }
            }
            return (ushort)itemID;
        }

        public static int GetIdxLength()
        {
            return (int)(m_FileIndex.IdxLength / 12);
        }

        /// <summary>
        /// ReReads Art.mul
        /// </summary>
        public static void Reload()
        {
            m_FileIndex = new FileIndex(
                Files.GetMulPath("Artidx.mul"), Files.GetMulPath("Art.mul"), Files.GetMulPath("artLegacyMUL.uop"), 0x10000 /*0x13FDC*/, 4, ".tga", 0x13FDC);
      Cache.Clear();
      Removed.Clear();
            m_patched.Clear();
            Modified = false;
        }

        /// <summary>
        /// Sets bmp of index in <see cref="m_Cache"/> of Static
        /// </summary>
        /// <param name="index"></param>
        /// <param name="bmp"></param>
        public static void ReplaceStatic(int index, Bitmap bmp)
        {
            index = GetLegalItemID(index);
            index += 0x4000;
      Cache[index]=bmp;
      Removed.Remove(index);
            if (m_patched.Contains(index))
            {
                m_patched.Remove(index);
            }
            Modified = true;
        }

        /// <summary>
        /// Sets bmp of index in <see cref="m_Cache"/> of Land
        /// </summary>
        /// <param name="index"></param>
        /// <param name="bmp"></param>
        public static void ReplaceLand(int index, Bitmap bmp)
        {
            index &= 0x3FFF;
      Cache[index]= bmp;
      Removed.Remove(index);
            if (m_patched.Contains(index))
            {
                m_patched.Remove(index);
            }
            Modified = true;
        }

        /// <summary>
        /// Removes Static index <see cref="m_Removed"/>
        /// </summary>
        /// <param name="index"></param>
        public static void RemoveStatic(int index)
        {
            index = GetLegalItemID(index);
            index += 0x4000;
      Removed.Add(index);
            Modified = true;
        }

        /// <summary>
        /// Removes Land index <see cref="m_Removed"/>
        /// </summary>
        /// <param name="index"></param>
        public static void RemoveLand(int index)
        {
            index &= 0x3FFF;
      Removed.Add(index);
            Modified = true;
        }

    /// <summary>
    /// Tests if Static is definied (width and hight check)
    /// </summary>
    /// <param name="index"></param>
    /// <returns></returns>
    public static unsafe bool IsValidStatic(int index) {
      index = GetLegalItemID(index);
      index += 0x4000;

      if (Removed.Contains(index)) {
        Console.WriteLine("nv removed {0:X}", index);
        return false;
      }
      if (Cache.ContainsKey(index)) {
        return true;
      }

      int length;
      byte[] extra;
      bool patched;
      using (Stream stream = m_FileIndex.Seek(index, out length, out extra, out patched)) {

        if (stream == null) {
          Console.WriteLine("nv no stream {0:X}", index);
          return false;
        }

        if (Validbuffer == null) {
          Validbuffer = new byte[4];
        }
        stream.Seek(4, SeekOrigin.Current);
        stream.Read(Validbuffer, 0, 4);
        fixed (byte* b = Validbuffer) {
          var dat = (short*)b;
          if (*dat++ <= 0 || *dat <= 0) {
            //Console.WriteLine("nv size {0:X}", index);
            return false;
          }
          return true;
        }
      }
    }

        /// <summary>
        /// Tests if LandTile is definied
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public static bool IsValidLand(int index)
        {

            index &= 0x3FFF;
            if (Removed.Contains(index))
            {
                return false;
            }
            if (Cache.ContainsKey(index))
            {
                return true;
            }




      return m_FileIndex.Valid(index, out int length, out bool patched);
    }

    /// <summary>
    /// Returns Bitmap of LandTile (with Cache)
    /// </summary>
    /// <param name="index"></param>
    /// <returns></returns>
    public static Bitmap GetLand(int index)
        {
            bool patched;
            return GetLand(index, out patched);
        }

    /// <summary>
    /// Returns Bitmap of LandTile (with Cache) and verdata bool
    /// </summary>
    /// <param name="index"></param>
    /// <param name="patched"></param>
    /// <returns></returns>
    public static Bitmap GetLand(int index, out bool patched) {
      index &= 0x3FFF;
      if (m_patched.Contains(index)) {
        patched = (bool)m_patched[index];
      } else {
        patched = false;
      }

      if (Removed.Contains(index)) {
        return null;
      }
      if (Cache.ContainsKey(index)) {
        return Cache[index];
      }


      int length;
      byte[] extra;
      using (Stream stream = m_FileIndex.Seek(index, out length, out extra, out patched)) {
        if (stream == null) {
          return null;
        }
        if (patched) {
          m_patched[index] = true;
        }

        if (Files.CacheData) {
          var bmp = LoadLand(stream, length);
          Cache.Add(index, bmp);
          return bmp;
        } else {
          return LoadLand(stream, length);
        }
      }
    }

        public static byte[] GetRawLand(int index)
        {
            index &= 0x3FFF;

      int length;
      byte[] extra;
      bool patched;
            Stream stream = m_FileIndex.Seek(index, out length, out extra, out patched);
            if (stream == null)
            {
                return null;
            }
            var buffer = new byte[length];
            stream.Read(buffer, 0, length);
        //    stream.Close();
            return buffer;
        }

        /// <summary>
        /// Returns Bitmap of Static (with Cache)
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public static Bitmap GetStatic(int index, bool checkmaxid=true)
        {
            bool patched;
            return GetStatic(index, out patched, checkmaxid);
        }

    /// <summary>
    /// Returns Bitmap of Static (with Cache) and verdata bool
    /// </summary>
    /// <param name="index"></param>
    /// <param name="patched"></param>
    /// <returns></returns>
    public static Bitmap GetStatic(int index, out bool patched, bool checkmaxid = true) {
      //Console.WriteLine("#318 {0}", index);
      index = GetLegalItemID(index, checkmaxid);
      index += 0x4000;

      if (m_patched.Contains(index)) {
        patched = (bool)m_patched[index];
      } else {
        patched = false;
      }

      if (Removed.Contains(index)) {
        Console.WriteLine("art is removed {0:X}", index);
        return null;
      }
      if (Cache.ContainsKey(index)) {
        return Cache[index];
      }

      int length;
      byte[] extra;
      using (Stream stream = m_FileIndex.Seek(index, out length, out extra, out patched)) {
        if (stream == null) {
          Console.WriteLine("art is missing {0:X}", index);
          return null;
        }

        if (patched) {
          //Console.WriteLine("patched");
          m_patched[index] = true;
        }
        var bmp = LoadStatic(stream, length);
        //Console.WriteLine("#349 {0} {1}",index, bmp);
        if (Files.CacheData) Cache.Add(index, bmp);
        //Console.WriteLine("#350 {0}", bmp);
        return bmp;
      }       
    }

    public static byte[] GetRawStatic(int index) {
      index = GetLegalItemID(index);
      index += 0x4000;

      int length;
      byte[] extra;
      bool patched;
      using (Stream stream = m_FileIndex.Seek(index, out length, out extra, out patched)) {
        if (stream == null) {
          return null;
        }
        var buffer = new byte[length];
        stream.Read(buffer, 0, length);
        //     stream.Close();
        return buffer;
      }
    }

    public static unsafe void Measure(Bitmap bmp, out int xMin, out int yMin, out int xMax, out int yMax) {
      xMin = yMin = 0;
      xMax = yMax = -1;

      if (bmp == null || bmp.Width <= 0 || bmp.Height <= 0) {
        return;
      }

      BitmapData bd = bmp.LockBits(
          new Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.ReadOnly, System.Drawing.Imaging.PixelFormat.Format32bppArgb);

      int delta = (bd.Stride >> 1) - bd.Width;
      int lineDelta = bd.Stride >> 2;

      var pBuffer = (uint*)bd.Scan0;
      uint* pLineEnd = pBuffer + bd.Width;
      uint* pEnd = pBuffer + (bd.Height * lineDelta);

      bool foundPixel = false;

      int x = 0, y = 0;

      while (pBuffer < pEnd) {
        while (pBuffer < pLineEnd) {
          ushort c = HueHelper.Color32To16(*pBuffer++);

          if ((c & 0x8000) != 0) {
            if (!foundPixel) {
              foundPixel = true;
              xMin = xMax = x;
              yMin = yMax = y;
            } else {
              if (x < xMin) {
                xMin = x;
              }

              if (y < yMin) {
                yMin = y;
              }

              if (x > xMax) {
                xMax = x;
              }

              if (y > yMax) {
                yMax = y;
              }
            }
          }
          ++x;
        }

        pBuffer += delta;
        pLineEnd += lineDelta;
        ++y;
        x = 0;
      }

      bmp.UnlockBits(bd);
    }

    public static unsafe Bitmap LoadStatic(Stream stream, int length) {
      IProfile profile =new NoProfile();
      Bitmap bmp;
     // Profile.Write("LoadStatic 100 {0}", length);
      if (length == 0) return null;

      if (m_StreamBuffer == null || m_StreamBuffer.Length < length) {
        m_StreamBuffer = new byte[length];
      }
      stream.Read(m_StreamBuffer, 0, length);
      //stream.Close();

     // Profile.Write("LoadStatic 110");
      fixed (byte* data = m_StreamBuffer) {
        var bindata = (ushort*)data;
        int count = 2;
        //bin.ReadInt32();
        int width = bindata[count++];
        int height = bindata[count++];

        if (width <= 0 || height <= 0) {
          Console.WriteLine("art has 0 size");
          return null;
        }

        var lookups = new int[height];

        int start = (height + 4);

       // Profile.Write("LoadStatic 120");
        for (int i = 0; i < height; ++i) {
          lookups[i] = (start + (bindata[count++]));
        }
        profile.LWrite("#464 size {0} {1}", width, height);

        profile.LWrite("#466 LoadStatic");
        bmp = new Bitmap(width, height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);

        BitmapData bd = bmp.LockBits(
            new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, System.Drawing.Imaging.PixelFormat.Format32bppArgb);

        UInt32* line = (UInt32*)bd.Scan0;
        UInt32* cur;
        UInt32* end;
        int delta = bd.Stride >> 2;
        profile.LWrite("#476 LoadStatic");
        for (int i = 0; i < width * height; i++) line[i] = 0;
        for (int y = 0; y < height; ++y, line += delta) {
          count = lookups[y];

          cur = line;

          int xOffset, xRun;

          while (((xOffset = bindata[count++]) + (xRun = bindata[count++])) != 0) {
            if (xOffset > delta) {
              Console.WriteLine("#489 art {0} > {1}", xOffset, delta);
              break;
            }
            cur += xOffset;
            if (xOffset + xRun > delta) {
              Console.WriteLine("#494 art {0} > {1}", xOffset+xRun, delta);
              break;
            }
            end = cur + xRun;

            while (cur < end) {
              ushort val = (ushort)(bindata[count++] );
              *cur = HueHelper.Color16To32(val,true);
              cur++;
            }
          }
        }
        profile.LWrite("#500 LoadStatic 150 {0}", bmp.Size);
        bmp.UnlockBits(bd);
      }
      profile.LWrite("#503 LoadStatic 160");

      return bmp;
    }



    private static unsafe Bitmap LoadLand(Stream stream, int length) {
      Console.WriteLine("LoadLand {0}", length);
      var bmp = new Bitmap(44, 44, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
      BitmapData bd = bmp.LockBits(new Rectangle(0, 0, 44, 44), ImageLockMode.WriteOnly, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
      if (m_StreamBuffer == null || m_StreamBuffer.Length < length) {
        m_StreamBuffer = new byte[length];
      }
      stream.Read(m_StreamBuffer, 0, length);
      //stream.Close();
      fixed (byte* bindata = m_StreamBuffer) {
        var bdata = (ushort*)bindata;
        int xOffset = 21;
        int xRun = 2;

        var line = (UInt32*)bd.Scan0;
        for (int i = 0; i < 44 * 44; i++) line[i] = 0;
        for (int y = 0; y < 44; y++) {
          for (int x = 0; x < 44; x++) {
            *line = 0;
            line++;
          }
        }
        line = (UInt32*)bd.Scan0;
        int delta = bd.Stride >> 2;

        for (int y = 0; y < 22; ++y, --xOffset, xRun += 2, line += delta) {
          UInt32* cur = line + xOffset;
          UInt32* end = cur + xRun;

          while (cur < end) {
            *cur++ = HueHelper.Color16To32(*bdata++,true); 
          }
        }

        xOffset = 0;
        xRun = 44;

        for (int y = 0; y < 22; ++y, ++xOffset, xRun -= 2, line += delta) {
          UInt32* cur = line + xOffset;
          UInt32* end = cur + xRun;

          while (cur < end) {
            *cur++ = HueHelper.Color16To32(*bdata++,true);
          }
        }
      }
      bmp.UnlockBits(bd);
      return bmp;
    }


    public static bool IsUOP() {
      var fname = Files.GetFilePath("artLegacyMUL.uop", null);
      return fname != null;
    }
    /// <summary>
    /// Saves mul
    /// </summary>
    /// <param name="path"></param>
    public static unsafe void Save(string path) {
      if (IsUOP()) SaveUOP(path);
      else SaveMUL(path);
    }

    public static unsafe void SaveUOP(string path) {
        String tmp = Path.Combine(path, "fiddler.tmp");
        Directory.CreateDirectory(tmp);
        SaveMUL(tmp);
        string idx = Path.Combine(tmp, "artidx.mul");
        string mul = Path.Combine(tmp, "art.mul");
        string uop = Path.Combine(path, "artLegacyMUL.uop");
        LegacyMULConverter converter = new LegacyMULConverter();
        converter.ToUOP(mul, idx, uop, FileType.ArtLegacyMUL, 0);
    }

    public static unsafe void SaveMUL(string path) {
      Console.WriteLine("savemul");
      //   checksumsLand=new List<CheckSums>();
      //   checksumsStatic = new List<CheckSums>();
      Dictionary<BitmapHash, CheckSums> idxLand = new Dictionary<BitmapHash, CheckSums>();
      Dictionary<BitmapHash, CheckSums> idxStatic = new Dictionary<BitmapHash, CheckSums>();
      string idx = Path.Combine(path, "artidx.mul");
      string mul = Path.Combine(path, "art.mul");
      using (
          FileStream fsidx = new FileStream(idx, FileMode.Create, FileAccess.Write, FileShare.Write),
                        fsmul = new FileStream(mul, FileMode.Create, FileAccess.Write, FileShare.Write)) {
        //var memidx = new MemoryStream();
        // var memmul = new MemoryStream();
        var memidx = fsidx;
        var memmul = fsmul;
        //var sha = new SHA256Managed();
        //StreamWriter Tex = new StreamWriter(new FileStream("d:/artlog.txt", FileMode.Create, FileAccess.ReadWrite));

        using (BinaryWriter binidx = new BinaryWriter(memidx), binmul = new BinaryWriter(memmul)) {
          for (int index = 0; index < GetIdxLength(); index++) {
            //               Console.WriteLine("idx {0:X}",index);
            Files.FireFileSaveEvent();
            if (!Cache.ContainsKey(index)) {
                     Console.WriteLine("not cached");
              if (index < 0x4000) {
                Cache[index]=GetLand(index);
              } else {
                Cache[index]=GetStatic(index - 0x4000, false); //getstatic adds the 0x4000
              }
            }
            Bitmap bmp = Cache[index];
            if ((bmp == null) || (Removed.Contains(index))) {
                                 Console.WriteLine("none {0}",Removed.Contains(index));
              binidx.Write(-1); // lookup
              binidx.Write(0); // length
              binidx.Write(-1); // extra
                                //Tex.WriteLine(System.String.Format("0x{0:X4} : 0x{1:X4} 0x{2:X4}", index, (int)-1, (int)-1));
            } else if (index < 0x4000) {
                                Console.WriteLine("tile");
              var h = new BitmapHash(bmp);
              //                            byte[] checksum = bmp.ToArray(PixelFormat.Format16bppArgb1555).ToSha256();
              //settings.pixelformat?
              //MS                            var ms = new MemoryStream();
              //MS                            bmp.Save(ms, ImageFormat.Bmp);
              //MS                            byte[] checksum = sha.ComputeHash(ms.ToArray());
              CheckSums sum;
              if (idxLand.ContainsKey(h)) {
                                       Console.WriteLine("idx {0} ",  idxLand[h].length);
                sum = idxLand[h];

                //if (compareSaveImagesLand(checksum, out sum))
                //{
                Console.WriteLine("land re-used {0:X} {1:X}", index, sum.index);

                binidx.Write(sum.pos); //lookup
                binidx.Write(sum.length);
                binidx.Write(0);
                //Tex.WriteLine(System.String.Format("0x{0:X4} : 0x{1:X4} 0x{2:X4}", index, (int)sum.pos, (int)sum.length));
                //Tex.WriteLine(System.String.Format("0x{0:X4} -> 0x{1:X4}", sum.index, index));
                continue;
              }
              //land
              BitmapData bd = bmp.LockBits(
                  new Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.ReadOnly, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
              var line = (UInt32*)bd.Scan0;
              int delta = bd.Stride >> 2;
              binidx.Write((int)binmul.BaseStream.Position); //lookup
              var length = (int)binmul.BaseStream.Position;
              int x = 22;
              int y = 0;
              int linewidth = 2;
              for (int m = 0; m < 22; ++m, ++y, line += delta, linewidth += 2) {
                --x;
                UInt32* cur = line;
                for (int n = 0; n < linewidth; ++n) {
                  binmul.Write(HueHelper.Color32To16(cur[x + n])); //(ushort)(cur[x + n] ^ 0x8000)
                }
              }
              x = 0;
              linewidth = 44;
              y = 22;
              line = (UInt32*)bd.Scan0;
              line += delta * 22;
              for (int m = 0; m < 22; m++, y++, line += delta, ++x, linewidth -= 2) {
                UInt32* cur = line;
                for (int n = 0; n < linewidth; n++) {
                  binmul.Write(HueHelper.Color32To16(cur[x + n])); //(ushort)(cur[x + n] ^ 0x8000)
                }
              }
              int start = length;
              length = (int)binmul.BaseStream.Position - length;
                                          Console.WriteLine("saved {0} ",  length);
              binidx.Write(length);
              binidx.Write(0);
              bmp.UnlockBits(bd);
              var s = new CheckSums {
                pos = start,
                length = length,
                //                               checksum = checksum,
                index = index
              };
              //Tex.WriteLine(System.String.Format("0x{0:X4} : 0x{1:X4} 0x{2:X4}", index, start, length));
              //checksumsLand.Add(s);
              idxLand.Add(h, s);
            } else {
                                          Console.WriteLine("static");

              // byte[] checksum = bmp.ToArray(PixelFormat.Format16bppArgb1555).ToSha256();
              //MS                            var ms = new MemoryStream();
              //MS                            bmp.Save(ms, ImageFormat.Bmp);
              //MS                            byte[] checksum = sha.ComputeHash(ms.ToArray());
              CheckSums sum;
              var h = new BitmapHash(bmp);
              if (idxStatic.ContainsKey(h)) {
                //                                Console.WriteLine("idx {0} ",  idxStatic[h].length);
                sum = idxStatic[h];
                //}

                //if (compareSaveImagesStatic(checksum,out sum))
                //{
                Console.WriteLine("static re-used {0:X} {1:X}", index, sum.index);

                binidx.Write(sum.pos); //lookup
                binidx.Write(sum.length);
                binidx.Write(0);
                //Tex.WriteLine(System.String.Format("0x{0:X4} -> 0x{1:X4}", sum.index, index));
                //Tex.WriteLine(System.String.Format("0x{0:X4} : 0x{1:X4} 0x{2:X4}", index, sum.pos, sum.length));
                continue;
              }

              // art
              BitmapData bd = bmp.LockBits(
                  new Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.ReadOnly, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
              var line = (UInt32*)bd.Scan0;
              int delta = bd.Stride >> 2;
              binidx.Write((int)binmul.BaseStream.Position); //lookup
              var length = (int)binmul.BaseStream.Position;
              binmul.Write(1234); // header
              binmul.Write((short)bmp.Width);
              binmul.Write((short)bmp.Height);
                                          Console.WriteLine("bmp {0} {1}", bmp.Width, bmp.Height);

              var lookup = (int)binmul.BaseStream.Position;
              int streamloc = lookup + bmp.Height * 2;
              int width = 0;
              for (int i = 0; i < bmp.Height; ++i)// fill lookup
              {
                binmul.Write(width);
              }
              int X = 0;
              for (int Y = 0; Y < bmp.Height; ++Y, line += delta) {
                UInt32* cur = line;
                width = (int)(binmul.BaseStream.Position - streamloc) / 2;
                binmul.BaseStream.Seek(lookup + Y * 2, SeekOrigin.Begin);
                binmul.Write(width);
                binmul.BaseStream.Seek(streamloc + width * 2, SeekOrigin.Begin);
                int i = 0;
                int j = 0;
                X = 0;
                while (i < bmp.Width) {
                  i = X;
                  for (i = X; i <= bmp.Width; ++i) {
                    //first pixel set
                    if (i < bmp.Width) {
                      if (cur[i] != 0) {
                        break;
                      }
                    }
                  }
                  if (i < bmp.Width) {
                    for (j = (i + 1); j < bmp.Width; ++j) {
                      //next non set pixel
                      if (cur[j] == 0) {
                        break;
                      }
                    }
                    binmul.Write((short)(i - X)); //xoffset
                    binmul.Write((short)(j - i)); //run
                    for (int p = i; p < j; ++p) {
                      binmul.Write(HueHelper.Color32To16(cur[p])); //(ushort)(cur[p] ^ 0x8000)
                    }
                    X = j;
                  }
                }
                binmul.Write((short)0); //xOffset
                binmul.Write((short)0); //Run
              }
              int start = length;
              length = (int)binmul.BaseStream.Position - length;
                                          Console.WriteLine("saved {0} ",  length);

              binidx.Write(length);
              binidx.Write(0);
              bmp.UnlockBits(bd);
              var s = new CheckSums {
                pos = start,
                length = length,
                //  checksum = checksum,
                index = index
              };
              idxStatic.Add(h, s);
            }
          }
        }
      }
      idxStatic = null;//erase/release reference
      idxLand = null;//erase/release reference
    }


/*

        private static bool compareSaveImagesLand(byte[] newchecksum, out CheckSums sum)
        {
            sum = new CheckSums();
            for (int i = 0; i < checksumsLand.Count; ++i)
            {
                byte[] cmp = checksumsLand[i].checksum;
                if (((cmp == null) || (newchecksum == null)) || (cmp.Length != newchecksum.Length))
                {
                    return false;
                }
                bool valid = true;
                for (int j = 0; j < cmp.Length; ++j)
                {
                    if (cmp[j] != newchecksum[j])
                    {
                        valid = false;
                        break;
                    }
                }
                if (valid)
                {
                    sum = checksumsLand[i];
                    return true;
                }
            }
            return false;
        }
        */
/*
        private static bool compareSaveImagesStatic(byte[] newchecksum, out CheckSums sum)
        {
            
            
            sum = new CheckSums();
            for (int i = 0; i < checksumsStatic.Count; ++i)
            {
                byte[] cmp = checksumsStatic[i].checksum;
                if (((cmp == null) || (newchecksum == null)) || (cmp.Length != newchecksum.Length))
                {
                    return false;
                }
                bool valid = true;
                for (int j = 0; j < cmp.Length; ++j)
                {
                    if (cmp[j] != newchecksum[j])
                    {
                        valid = false;
                        break;
                    }
                }
                if (valid)
                {
                    sum = checksumsStatic[i];
                    Console.WriteLine("re-used {0:X}",i);
                    return true;
                }
            }
            return false;
        }
        */
    }
}
