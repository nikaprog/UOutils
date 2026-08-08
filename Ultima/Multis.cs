#region References
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
#endregion

namespace Ultima {
  [Flags]
  public enum MultiFlag {
    UNKNOWN=0,
    VISIBLE=1,
    TAG=4,    //in uop, newer entries (0x100)
    BACKGROUND=2,
  }
  public enum MultiFileType {
    TXT,
    UOA,
    UOAB,
    WSC,
    MULTICACHE,
    UOADESIGN,
    MUL,        //client mul
    UOHS,       //client newer mul
    UOP         //client uop
  }
  public sealed class Multis {
    //multi uop?
    //MS caps?

    //FIXME static?
    private static MultiComponentList[] m_Components = new MultiComponentList[0x3000];
    private static FileIndex m_FileIndex = new FileIndex(Files.GetMulPath("Multi.idx"), Files.GetMulPath("Multi.mul"), Files.GetMulPath("MultiCollection.uop"), 0x3000, 14, ".bin", 0x3000);
    //private static FileIndex m_FileIndex = new FileIndex("Multi.idx", "Multi.mul", 0x3000, 14);

    public static bool PostHSFormat { get; set; }
    //public static bool UOPFormat { get { return Files.GetMulPath(Files.GetMulPath("MultiCollection.uop")) != null; } }

    /// <summary>
    /// ReReads multi.mul
    /// </summary>
    public static void Reload() {
      m_FileIndex = new FileIndex(Files.GetMulPath("Multi.idx"), Files.GetMulPath("Multi.mul"), Files.GetMulPath("MultiCollection.uop"), 0x3000, 14, ".bin", 0x3000);
      m_Components = new MultiComponentList[0x3000];
    }

    /// <summary>
    /// Gets <see cref="MultiComponentList"/> of multi
    /// </summary>
    /// <param name="index"></param>
    /// <returns></returns>
    public static MultiComponentList GetComponents(int index) {
      MultiComponentList mcl;

      index &= 0x3FFF;

      if (index >= 0 && index < m_Components.Length) {
        mcl = m_Components[index];
        if (mcl == null) {
          m_Components[index] = mcl = Load(index);
        }

      } else {
        Console.WriteLine("multi empty {0}", index);
        mcl = MultiComponentList.Empty;
      }

      return mcl;
    }

    public static MultiComponentList Load(int index) {
      MultiComponentList res = MultiComponentList.Empty;
      try {
        int length;
        byte[] extra;
        bool patched;
        Console.WriteLine("seek");
        Stream stream = m_FileIndex.Seek(index, out length, out extra, out patched);
        Console.WriteLine("read {0}", stream == null ? "null" : "ok");


        if (stream == null) {
          return MultiComponentList.Empty;
        }

        if (m_FileIndex.IsUOP) {
          res = new MultiComponentList(new BinaryReader(stream), length / 16, MultiFileType.UOP);
        } else if (PostHSFormat || Art.IsUOAHS()) { //should have "His" art not some global def
          res = new MultiComponentList(new BinaryReader(stream), length / 16, MultiFileType.UOHS);
        } else {
          res = new MultiComponentList(new BinaryReader(stream), length / 12, MultiFileType.MUL);
        }
      } catch (Exception e) {
        Console.WriteLine("multi load {0}", e);
      }
      Console.WriteLine("loaded");
      return res;
    }

    public static void Remove(int index) {
      m_Components[index] = MultiComponentList.Empty;
    }

    public static void Add(int index, MultiComponentList comp) {
      comp.Dirty = true;
      m_Components[index] = comp;
    }

    public static MultiComponentList ImportFromFile(int index, string FileName, MultiFileType type) {
      try {
        var mcl = new MultiComponentList(FileName, type);
        mcl.Dirty = true;
        m_Components[index] = mcl;
        return mcl;
      } catch (Exception e) {
        Console.WriteLine("multi import failed {0}", e);
        return m_Components[index] = MultiComponentList.Empty;
      }
    }

    public static MultiComponentList LoadFromFile(string FileName, MultiFileType type) {
      try {
        return new MultiComponentList(FileName, type);
      } catch (Exception e) {
        Console.WriteLine("multi load failed {0}", e);
        return MultiComponentList.Empty;
      }
    }

    public static List<MultiComponentList> LoadFromCache(string FileName) {
      var multilist = new List<MultiComponentList>();
      using (var ip = new StreamReader(FileName)) {
        string line;
        while ((line = ip.ReadLine()) != null) {
          string[] split = Regex.Split(line, @"\s+");
          if (split.Length == 7) {
            int count = Convert.ToInt32(split[2]);
            var mcl = new MultiComponentList(ip, count);
            mcl.Dirty = true;
            multilist.Add(mcl);
          }
        }
      }
      return multilist;
    }

    public static string ReadUOAString(BinaryReader bin) {
      byte flag = bin.ReadByte();

      if (flag == 0) {
        return null;
      } else {
        return bin.ReadString();
      }
    }

    public static List<Object[]> LoadFromDesigner(string FileName) {
      var multilist = new List<Object[]>();
      string root = Path.GetFileNameWithoutExtension(FileName);
      string idx = String.Format("{0}.idx", root);
      string bin = String.Format("{0}.bin", root);
      if ((!File.Exists(idx)) || (!File.Exists(bin))) {
        return multilist;
      }
      using (
        FileStream idxfs = new FileStream(idx, FileMode.Open, FileAccess.Read, FileShare.Read),
                              binfs = new FileStream(bin, FileMode.Open, FileAccess.Read, FileShare.Read)) {
        using (BinaryReader idxbin = new BinaryReader(idxfs), binbin = new BinaryReader(binfs)) {
          int count = idxbin.ReadInt32();
          int version = idxbin.ReadInt32();

          for (int i = 0; i < count; ++i) {
            var data = new Object[2];
            switch (version) {
            case 0:
              data[0] = ReadUOAString(idxbin);
              var arr = new List<MultiComponentList.MultiTileEntry>();
              data[0] += "-" + ReadUOAString(idxbin);
              data[0] += "-" + ReadUOAString(idxbin);
              int width = idxbin.ReadInt32();
              int height = idxbin.ReadInt32();
              int uwidth = idxbin.ReadInt32();
              int uheight = idxbin.ReadInt32();
              long filepos = idxbin.ReadInt64();
              int reccount = idxbin.ReadInt32();

              binbin.BaseStream.Seek(filepos, SeekOrigin.Begin);
              int index, x, y, z, level, hue;
              for (int j = 0; j < reccount; ++j) {
                index = x = y = z = level = hue = 0;
                int compVersion = binbin.ReadInt32();
                switch (compVersion) {
                case 0:
                  index = binbin.ReadInt32();
                  x = binbin.ReadInt32();
                  y = binbin.ReadInt32();
                  z = binbin.ReadInt32();
                  level = binbin.ReadInt32();
                  break;

                case 1:
                  index = binbin.ReadInt32();
                  x = binbin.ReadInt32();
                  y = binbin.ReadInt32();
                  z = binbin.ReadInt32();
                  level = binbin.ReadInt32();
                  hue = binbin.ReadInt32();
                  break;
                }
                var tempitem = new MultiComponentList.MultiTileEntry();
                tempitem.m_ItemID = (ushort)index;
                //MS tempitem.m_Flags = 1;
                tempitem.m_Flags = MultiFlag.VISIBLE;
                tempitem.m_OffsetX = (short)x;
                tempitem.m_OffsetY = (short)y;
                tempitem.m_OffsetZ = (short)z;
                //tempitem.m_Unk1 = 0;
                arr.Add(tempitem);

              }
              var mcl= new MultiComponentList(arr);
              mcl.Dirty = true;
              data[1] = mcl;
              break;

            }
            multilist.Add(data);
          }
        }
        return multilist;
      }
    }

    public static List<MultiComponentList.MultiTileEntry> RebuildTiles(MultiComponentList.MultiTileEntry[] tiles) {
      var newtiles = new List<MultiComponentList.MultiTileEntry>();
      newtiles.AddRange(tiles);

      if (newtiles[0].m_OffsetX == 0 && newtiles[0].m_OffsetY == 0 && newtiles[0].m_OffsetZ == 0) // found a centeritem
      {
        if (newtiles[0].m_ItemID != 0x1) // its a "good" one
        {
          for (int j = newtiles.Count - 1; j >= 0; --j) // remove all invis items
          {
            if (newtiles[j].m_ItemID == 0x1) {
              newtiles.RemoveAt(j);
            }
          }
          return newtiles;
        } else // a bad one
          {
          for (int i = 1; i < newtiles.Count; ++i) // do we have a better one?
          {
            if (newtiles[i].m_OffsetX == 0 && newtiles[i].m_OffsetY == 0 && newtiles[i].m_ItemID != 0x1 &&
              newtiles[i].m_OffsetZ == 0) {
              MultiComponentList.MultiTileEntry centeritem = newtiles[i];
              newtiles.RemoveAt(i); // jep so save it
              for (int j = newtiles.Count - 1; j >= 0; --j) // and remove all invis
              {
                if (newtiles[j].m_ItemID == 0x1) {
                  newtiles.RemoveAt(j);
                }
              }
              newtiles.Insert(0, centeritem);
              return newtiles;
            }
          }
          for (int j = newtiles.Count - 1; j >= 1; --j) // nothing found so remove all invis exept the first
          {
            if (newtiles[j].m_ItemID == 0x1) {
              newtiles.RemoveAt(j);
            }
          }
          return newtiles;
        }
      }
      for (int i = 0; i < newtiles.Count; ++i) // is there a good one
      {
        if (newtiles[i].m_OffsetX == 0 && newtiles[i].m_OffsetY == 0 && newtiles[i].m_ItemID != 0x1 &&
          newtiles[i].m_OffsetZ == 0) {
          MultiComponentList.MultiTileEntry centeritem = newtiles[i];
          newtiles.RemoveAt(i); // store it
          for (int j = newtiles.Count - 1; j >= 0; --j) // remove all invis
          {
            if (newtiles[j].m_ItemID == 0x1) {
              newtiles.RemoveAt(j);
            }
          }
          newtiles.Insert(0, centeritem);
          return newtiles;
        }
      }
      for (int j = newtiles.Count - 1; j >= 0; --j) // nothing found so remove all invis
      {
        if (newtiles[j].m_ItemID == 0x1) {
          newtiles.RemoveAt(j);
        }
      }
      var invisitem = new MultiComponentList.MultiTileEntry();
      invisitem.m_ItemID = 0x1; // and create a new invis
      invisitem.m_OffsetX = 0;
      invisitem.m_OffsetY = 0;
      invisitem.m_OffsetZ = 0;
      invisitem.m_Flags = MultiFlag.BACKGROUND;
      //invisitem.m_Unk1 = 0;
      newtiles.Insert(0, invisitem);
      return newtiles;
    }
    static void SaveUOP(string dir) {
      //m_FileIndex.
      string filename = "MultiCollection.uop";
      filename = Path.Combine(dir, filename);
      Console.WriteLine("saving to {0}", filename);
      UOPFile uf = new UOPFile(4, true);
      uf.FirstTable = 0x28;
      uf.TableSize = 0x64;

      for (int index = 0; index < 0x3000; ++index) {
        MultiComponentList comp = GetComponents(index);
        if (comp == MultiComponentList.Empty) continue;
        if (!comp.Dirty) {
          var fileIndex = m_FileIndex;
          if (fileIndex == null) continue;
          //fileIndex.Valid(index, out int l, out bool p);
          string entryName = string.Format("build/{0}/{1:000000}{2}", "multicollection", index, ".bin");

          uf.Copy(fileIndex, index, entryName);
          continue;
        } else {
          MemoryStream ms = new MemoryStream();
          BinaryWriter bw = new BinaryWriter(ms);
          bw.Write((UInt32)index);  //a? 32bit
          bw.Write((UInt32)comp.SortedTiles.Length); //32bit
          for (int i = 0; i < comp.SortedTiles.Length; i++) {
            var e = comp.SortedTiles[i];
            bw.Write(e.m_ItemID);  //16
            bw.Write(e.m_OffsetX);  //16
            bw.Write(e.m_OffsetY);   //16
            bw.Write(e.m_OffsetZ); //16
            bw.Write(comp.UOPMultiFlags(e.m_Flags));  //16
            if (e.m_Tag == null) {
              bw.Write((UInt32)0);
            } else {
              bw.Write((UInt32)e.m_Tag.Length); //32
              for (int j = 0; j < e.m_Tag.Length; j++) bw.Write(e.m_Tag[j]); //32
            }
          }
          string entryName = string.Format("build/{0}/{1:000000}{2}", "multicollection", index, ".bin");
          //what is in the header (12 bytes)
          MemoryStream hs = new MemoryStream();
          BinaryWriter hw = new BinaryWriter(hs);
          //just based on what was found...
          hw.Write((UInt16)3);  //version??
          hw.Write((UInt16)8);
          hw.Write((UInt16)0x08db); //changes (are these shorts or what?)
          hw.Write((UInt16)0x511c);
          hw.Write((UInt32)0x01d4c4ff); //fixed?
          uf.Add(entryName, hs, ms);
        }
      }
      //add housing bin
      if (m_FileIndex!=null) {
        uf.Copy(m_FileIndex, FileIndex.HOUSING, "build/multicollection/housing.bin");
      }

      uf.Save(filename);
    }


    public static void Save(string path) {
      if (m_FileIndex.IsUOP) {
        SaveUOP(path);
        return;
      }
      bool isUOAHS = PostHSFormat || Art.IsUOAHS();

      string idx = Path.Combine(path, Files.GetMulPath("Multi.idx"));
      string mul = Path.Combine(path, Files.GetMulPath("Multi.mul"));
      using (
        FileStream fsidx = new FileStream(idx, FileMode.Create, FileAccess.Write, FileShare.Write),
                              fsmul = new FileStream(mul, FileMode.Create, FileAccess.Write, FileShare.Write)) {
        using (BinaryWriter binidx = new BinaryWriter(fsidx), binmul = new BinaryWriter(fsmul)) {
          for (int index = 0; index < 0x3000; ++index) {
            MultiComponentList comp = GetComponents(index);

            if (comp == MultiComponentList.Empty) {
              binidx.Write((int)-1); // lookup
              binidx.Write((int)-1); // length
              binidx.Write((int)-1); // extra
            } else {
              List<MultiComponentList.MultiTileEntry> tiles = RebuildTiles(comp.SortedTiles);
              binidx.Write((int)fsmul.Position); //lookup
              if (isUOAHS) {
                binidx.Write((tiles.Count * 16)); //length
              } else {
                binidx.Write((tiles.Count * 12)); //length
              }
              binidx.Write(-1); //extra
              for (int i = 0; i < tiles.Count; ++i) {
                binmul.Write((ushort)tiles[i].m_ItemID);
                binmul.Write((short)tiles[i].m_OffsetX);
                binmul.Write((short)tiles[i].m_OffsetY);
                binmul.Write((short)tiles[i].m_OffsetZ);
                var x = comp.MULMultiFlags(tiles[i].m_Flags);
                if (isUOAHS) {
                  binmul.Write((ulong)x);
                } else {
                  binmul.Write((uint)x);
                }
              }
            }
          }
        }
      }
    }
  }


    public sealed class MultiComponentList {
        public static readonly MultiComponentList Empty = new MultiComponentList();

        public Point Min { get; set; }
        public Point Max { get; set; }
        public Point Center { get; private set; }
        public int Width { get; private set; }
        public int Height { get; private set; }
        public MTile[][][] Tiles { get; private set; }
        public int maxHeight { get; set; }
        public MultiTileEntry[] SortedTiles { get; }
        public int Surface { get; private set; }
        public bool Dirty { get; set; }

        public struct MultiTileEntry {
            public ushort m_ItemID;
            public short m_OffsetX, m_OffsetY, m_OffsetZ;
            public MultiFlag m_Flags;
            public UInt32[] m_Tag; //value seems to relate to function of background elements (e.g. tillerman, plank spots, doors)

            public override string ToString() {
               string s = string.Format("id: 0x{0:X} x:{1} y:{2} z:{3} f:{4} xtra:", m_ItemID, m_OffsetX, m_OffsetY, m_OffsetZ, m_Flags);
               if (m_Tag!=null) s += string.Join("", m_Tag.Select(x => $" 0x{x:X}"));
               return s;
            }
        }

    /// <summary>
    /// Returns Bitmap of Multi
    /// </summary>
    /// <returns></returns>
    public Bitmap GetImage() {
      return GetImage(300);
    }

    /// <summary>
    /// Returns Bitmap of Multi to maxheight
    /// </summary>
    /// <param name="maxheight"></param>
    /// <returns></returns>
    public Bitmap GetImage(int maxheight) {
      if (Width == 0 || Height == 0) {
        return null;
      }

      bool okay = false;
      int xMin = 0, yMin = 0;
      int xMax = 1, yMax = 1;
      //Console.WriteLine("#429 wxh {0} {1}", Width, Height);
      for (int x = 0; x < Width; ++x) {
        for (int y = 0; y < Height; ++y) {
          MTile[] tiles = Tiles[x][y];

          for (int i = 0; i < tiles.Length; ++i) {
            Bitmap bmp = Art.GetStatic(tiles[i].ID);

            if (bmp == null) {
              continue;
            }

            int px = (x - y) * 22;
            int py = (x + y) * 22;

            px -= (bmp.Width / 2);
            py -= tiles[i].Z << 2;
            py -= bmp.Height;

            if (okay == false) {
              xMin = px;
              xMax = px;
              yMin = py;
              yMax = py;
              okay = true;
            }

            if (px < xMin) {
              xMin = px;
            }

            if (py < yMin) {
              yMin = py;
            }

            px += bmp.Width;
            py += bmp.Height;

            if (px > xMax) {
              xMax = px;
            }

            if (py > yMax) {
              yMax = py;
            }
          }
        }
      }
      //Console.WriteLine("#477 x {1} {0}  y {3} {2}", xMax, xMin, yMax, yMin);

      var canvas = new Bitmap(xMax - xMin, yMax - yMin, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
      Graphics gfx = Graphics.FromImage(canvas);
      gfx.Clear(Color.White);
      for (int x = 0; x < Width; ++x) {
        for (int y = 0; y < Height; ++y) {
          MTile[] tiles = Tiles[x][y];

          for (int i = 0; i < tiles.Length; ++i) {
            Bitmap bmp = Art.GetStatic(tiles[i].ID);

            if (bmp == null) {
              continue;
            }
            if ((tiles[i].Z) > maxheight) {
              continue;
            }
            int px = (x - y) * 22;
            int py = (x + y) * 22;

            px -= (bmp.Width / 2);
            py -= tiles[i].Z << 2;
            py -= bmp.Height;
            px -= xMin;
            py -= yMin;

            gfx.DrawImageUnscaled(bmp, px, py, bmp.Width, bmp.Height);
          }

          int tx = (x - y) * 22;
          int ty = (x + y) * 22;
          tx -= xMin;
          ty -= yMin;
        }
      }

      gfx.Dispose();

      return canvas;
    }

        //0 old format
        //1 PostHSFormat format
        //2 UOP format

        public MultiComponentList(BinaryReader reader, int count, MultiFileType format) {
      //bool useNewMultiFormat = Multis.PostHSFormat || Art.IsUOAHS();
     
      //Console.WriteLine("#527 format {0} ", format);
            try {
              if (format == MultiFileType.UOP) {
          int a = reader.ReadInt32();
          int cnt = reader.ReadInt32();
          //Console.WriteLine("#534 a:{0} c:{1} c:{2}", a, cnt, count);
          count = cnt;
        }
        //Console.WriteLine("#527 count {0}", count);
        SortedTiles = new MultiTileEntry[count];
        for (int i = 0; i < count; ++i) {
          Console.WriteLine("t: {0}", i);
          SortedTiles[i].m_ItemID = Art.GetLegalItemID(reader.ReadUInt16());
          SortedTiles[i].m_OffsetX = reader.ReadInt16();
          SortedTiles[i].m_OffsetY = reader.ReadInt16();
          SortedTiles[i].m_OffsetZ = reader.ReadInt16();
          //MS m_SortedTiles[i].m_Flags = reader.ReadInt32();
          // if (useNewMultiFormat)
          //     m_SortedTiles[i].m_Unk1 = reader.ReadInt32();
          // else
          //     m_SortedTiles[i].m_Unk1 = 0;
          switch (format) {
          case MultiFileType.MUL: SortedTiles[i].m_Flags = MULMultiFlags((ushort)reader.ReadUInt32()); break;
          case MultiFileType.UOHS: SortedTiles[i].m_Flags = MULMultiFlags((ushort)reader.ReadUInt64()); break;
          case MultiFileType.UOP: {
              SortedTiles[i].m_Flags = UOPMultiFlags(reader.ReadUInt16());
              UInt32 n = reader.ReadUInt32();
              SortedTiles[i].m_Tag = new UInt32[n];
              for (int j = 0; j < n; j++) SortedTiles[i].m_Tag[j] = reader.ReadUInt32();
              break;
            }
          }
        }
      } catch (Exception e) {
        Console.WriteLine("MultiComponentList constructor {0}", e);
      }
      SetMaxMin();

            ConvertList();
    }

    public MultiFlag UOPMultiFlags(ushort x) {
      switch (x) {
      case 0: return MultiFlag.VISIBLE; 
      case 1: return  MultiFlag.BACKGROUND; 
      case 256: return MultiFlag.VISIBLE|MultiFlag.TAG;
      case 257: return MultiFlag.BACKGROUND | MultiFlag.TAG; 
      default:
        Console.WriteLine("#648 unknown uop multi flag {0}", x);
        return MultiFlag.UNKNOWN;
      }
    }
    public ushort UOPMultiFlags(MultiFlag x) {
      ushort r = 0;
      //VISIBLE has value 0;
      if (x.HasFlag(MultiFlag.TAG)) r += 256;
      if (x.HasFlag(MultiFlag.BACKGROUND)) r += 1;
      return r;
    }

    public ushort MULMultiFlags(MultiFlag x) {
      ushort r = 0;
      //BACKGROUND has value 0;
      if (x.HasFlag(MultiFlag.VISIBLE)) r += 1;
      //TAG unsupported
      return r;
    }

    public MultiFlag MULMultiFlags(ushort x) {
      switch (x) {
      case 0: return MultiFlag.BACKGROUND;
      case 1: return MultiFlag.VISIBLE;
      default:
        Console.WriteLine("#657 unknown mul multi flag {0}", x);
        return MultiFlag.UNKNOWN;
      }
    }
    //extended MUL definitions
    public MultiFlag TxtMultiFlags(string s) {
      switch (Convert.ToUInt64(s)) {
      case 0: return MultiFlag.BACKGROUND; //MUL value
      case 1: return MultiFlag.VISIBLE;  //MUL value
      case 256: return MultiFlag.BACKGROUND|MultiFlag.TAG;
      case 257: return MultiFlag.VISIBLE | MultiFlag.TAG; //UOP value
      default: return MultiFlag.UNKNOWN; 
      }
    }
    public string TxtMultiFlags(MultiFlag s) {
      if (s == (MultiFlag.VISIBLE | MultiFlag.TAG)) return "257";
      if (s == (MultiFlag.BACKGROUND | MultiFlag.TAG)) return "256";
      if (s == MultiFlag.VISIBLE ) return "1";
      if (s == MultiFlag.BACKGROUND) return "0";
      return "x";
    }

    public MultiComponentList(string FileName, MultiFileType Type) {
      List<MultiTileEntry> entries = new List<MultiTileEntry>();
      switch (Type) {
                case MultiFileType.TXT:
        using (var ip = new StreamReader(FileName)) {
          string line;
          while ((line = ip.ReadLine()) != null) {
            line = line.Trim();
            if (line.Length == 0) continue;
            if (line.StartsWith("#")) continue;
            string[] split = line.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            string tmp = split[0];
            tmp = tmp.Replace("0x", "");
            MultiTileEntry e = new MultiTileEntry();
            e.m_ItemID = ushort.Parse(tmp, NumberStyles.HexNumber);
            e.m_OffsetX = Convert.ToInt16(split[1]);
            e.m_OffsetY = Convert.ToInt16(split[2]);
            e.m_OffsetZ = Convert.ToInt16(split[3]);
            e.m_Flags = TxtMultiFlags(split[4]);
            if (split.Length > 5) {
              e.m_Tag=new UInt32[split.Length-5];
              for (int i = 5; i < split.Length; i++) {
                tmp = split[i].Replace("0x", "");
                e.m_Tag[i - 5] = UInt32.Parse(tmp, NumberStyles.HexNumber); 
              }
            }
            entries.Add(e);
          }
        }
        break;
      case MultiFileType.UOA:

        using (var ip = new StreamReader(FileName)) {
          string line;
          int i = -1;
          while ((line = ip.ReadLine()) != null) {
            ++i;
            if (i < 4) {
              continue;
            }
            string[] split = line.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            MultiTileEntry e = new MultiTileEntry();
            e.m_ItemID = Convert.ToUInt16(split[0]);
            e.m_OffsetX = Convert.ToInt16(split[1]);
            e.m_OffsetY = Convert.ToInt16(split[2]);
            e.m_OffsetZ = Convert.ToInt16(split[3]);
            e.m_Flags = TxtMultiFlags(split[4]);
            entries.Add(e);
          }
        }
        break;
      case MultiFileType.UOAB:
        using (var fs = new FileStream(FileName, FileMode.Open, FileAccess.Read, FileShare.Read)) {
          using (var reader = new BinaryReader(fs)) {
            if (reader.ReadInt16() != 1) //Version check
  {
              return;
            }
            string tmp;
            tmp = Multis.ReadUOAString(reader); //Name
            tmp = Multis.ReadUOAString(reader); //Category
            tmp = Multis.ReadUOAString(reader); //Subsection
            int width = reader.ReadInt32();
            int height = reader.ReadInt32();
            int uwidth = reader.ReadInt32();
            int uheight = reader.ReadInt32();

            int count = reader.ReadInt32();

            int itemcount = 0;
            for (; itemcount < count; ++itemcount) {
              MultiTileEntry e = new MultiTileEntry();
              e.m_ItemID = (ushort)reader.ReadInt16();
              e.m_OffsetX = reader.ReadInt16();
              e.m_OffsetY = reader.ReadInt16();
              e.m_OffsetZ = reader.ReadInt16();
              reader.ReadInt16(); // level
              e.m_Flags = MultiFlag.VISIBLE;
              reader.ReadInt16(); // hue
                                  //m_SortedTiles[itemcount].m_Unk1 = 0; //MS remove?

              entries.Add(e);
            }
          }
        }
        break;

      case MultiFileType.WSC:

        using (var ip = new StreamReader(FileName)) {
          string line;
          var tempitem = new MultiTileEntry();
          tempitem.m_ItemID = 0xFFFF;
          tempitem.m_Flags = MultiFlag.VISIBLE;

          while ((line = ip.ReadLine()) != null) {
            line = line.Trim();
            if (line.StartsWith("SECTION WORLDITEM")) {
              if (tempitem.m_ItemID != 0xFFFF) {
                entries.Add(tempitem);
              }
              tempitem = new MultiTileEntry();
              tempitem.m_ItemID = 0xFFFF;
              tempitem.m_Flags = MultiFlag.VISIBLE;
            } else if (line.StartsWith("ID")) {
              line = line.Remove(0, 2);
              line = line.Trim();
              tempitem.m_ItemID = Convert.ToUInt16(line);
            } else if (line.StartsWith("X")) {
              line = line.Remove(0, 1);
              line = line.Trim();
              tempitem.m_OffsetX = Convert.ToInt16(line);
            } else if (line.StartsWith("Y")) {
              line = line.Remove(0, 1);
              line = line.Trim();
              tempitem.m_OffsetY = Convert.ToInt16(line);
            } else if (line.StartsWith("Z")) {
              line = line.Remove(0, 1);
              line = line.Trim();
              tempitem.m_OffsetZ = Convert.ToInt16(line);
            }
          }
          if (tempitem.m_ItemID != 0xFFFF) {
            entries.Add(tempitem);
          }


        }
        break;
      default:
        Console.WriteLine("unsupported format! {0}", Type);
        Profile.Trace();
        break;
      }
      SortedTiles = entries.ToArray();
      SetMaxMin();
      //Console.WriteLine("#796 {0} {1}", Max, Min);
      //ReCenter();
      //Console.WriteLine("#798 {0} {1}", Max, Min);
      //SetMaxMin();
      //Console.WriteLine("#800 {0} {1}", Max, Min);
      ConvertList();
      //Console.WriteLine("#721 tiles: {0}", SortedTiles.Length);
    }

    public void SetMaxMin() {
      for (int i = 0; i < SortedTiles.Length; i++) {
        MultiTileEntry e = SortedTiles[i];
        if (i == 0) {
          Min = new Point(e.m_OffsetX, e.m_OffsetY);
          Max = new Point(e.m_OffsetX, e.m_OffsetY);
          maxHeight = e.m_OffsetZ;
        } else {

          if (e.m_OffsetX < Min.X) { Min = new Point(e.m_OffsetX, Min.Y); }
          if (e.m_OffsetY < Min.Y) { Min = new Point(Min.X, e.m_OffsetY); }
          if (e.m_OffsetX > Max.X) { Max = new Point(e.m_OffsetX, Max.Y); }
          if (e.m_OffsetY > Max.Y) { Max = new Point(Max.X, e.m_OffsetY); }
          if (e.m_OffsetZ > maxHeight) { maxHeight = e.m_OffsetZ; }
        }
      }
    }
    void ReCenter() {
      int centerx = Max.X - (int)(Math.Round((Max.X - Min.X) / 2.0));
      int centery = Max.Y - (int)(Math.Round((Max.Y - Min.Y) / 2.0));

      for (int i = 0; i < SortedTiles.Length; i++) {
        MultiTileEntry e = SortedTiles[i];
        e.m_OffsetX -= (short)centerx;
        e.m_OffsetY -= (short)centery;
        SortedTiles[i] = e;
      }
      Min = new Point(Min.X - centerx, Min.Y - centery);
      Max = new Point(Max.X - centerx, Max.Y - centery);
    }

        public MultiComponentList(List<MultiTileEntry> arr) {
      SortedTiles = arr.ToArray();
      SetMaxMin();
      ReCenter();
      ConvertList();
    }

        public MultiComponentList(StreamReader stream, int count) {
      string line;
      int itemcount = 0;
      SortedTiles = new MultiTileEntry[count];
      while ((line = stream.ReadLine()) != null) {
        string[] split = Regex.Split(line, @"\s+");
        SortedTiles[itemcount].m_ItemID = Convert.ToUInt16(split[0]);
        SortedTiles[itemcount].m_Flags = TxtMultiFlags(split[1]);
        SortedTiles[itemcount].m_OffsetX = Convert.ToInt16(split[2]);
        SortedTiles[itemcount].m_OffsetY = Convert.ToInt16(split[3]);
        SortedTiles[itemcount].m_OffsetZ = Convert.ToInt16(split[4]);

        MultiTileEntry e = SortedTiles[itemcount];
        ++itemcount;
        if (itemcount == count) {
          break;
        }
      }
      SetMaxMin();
      ReCenter();
            ConvertList();
    }
    private void ConvertList() {
      Center = new Point(-Min.X, -Min.Y); //actually just rebiasing to start at 0,0
      Width = (Max.X - Min.X) + 1;
      Height = (Max.Y - Min.Y) + 1;
//      Console.WriteLine("#865 {0} {1} {2} {3} {4}", Min, Max, Width, Height,Center);
      var tiles = new MTileList[Width][];
      Tiles = new MTile[Width][][];

      for (int x = 0; x < Width; ++x) {
        tiles[x] = new MTileList[Height];
        Tiles[x] = new MTile[Height][];

        for (int y = 0; y < Height; ++y) {
          tiles[x][y] = new MTileList();
        }
      }

      for (int i = 0; i < SortedTiles.Length; ++i) {

        int xOffset = SortedTiles[i].m_OffsetX + Center.X;
        int yOffset = SortedTiles[i].m_OffsetY + Center.Y;

        TileFlag x = 0; //no clue what this really should be
//        Console.WriteLine("#884 {0} {1}", xOffset, yOffset);
        if (SortedTiles[i].m_Flags == MultiFlag.BACKGROUND) x = TileFlag.Background;
        tiles[xOffset][yOffset].Add((SortedTiles[i].m_ItemID), (sbyte)SortedTiles[i].m_OffsetZ, x);

      }

      Surface = 0;

      for (int x = 0; x < Width; ++x) {
        for (int y = 0; y < Height; ++y) {
          Tiles[x][y] = tiles[x][y].ToArray();
          for (int i = 0; i < Tiles[x][y].Length; ++i) { Tiles[x][y][i].Solver = i; }
          if (Tiles[x][y].Length > 1) { Array.Sort(Tiles[x][y]); }
          if (Tiles[x][y].Length > 0) { ++Surface; }
        }
      }
    }

        public MultiComponentList(MTileList[][] newtiles, int count, int width, int height) {

      SortedTiles = new MultiTileEntry[count];
      Center = new Point((int)(Math.Round((width / 2.0))) - 1, (int)(Math.Round((height / 2.0))) - 1);
      if (Center.X < 0) {Center = new Point(width / 2,Center.Y);}
      if (Center.Y < 0) {Center = new Point(Center.X,height / 2);}    

      int counter = 0;
      for (int x = 0; x < width; ++x) {
        for (int y = 0; y < height; ++y) {
          MTile[] tiles = newtiles[x][y].ToArray();
          for (int i = 0; i < tiles.Length; ++i) {
            SortedTiles[counter].m_ItemID = (tiles[i].ID);
            SortedTiles[counter].m_OffsetX = (short)(x - Center.X);
            SortedTiles[counter].m_OffsetY = (short)(y - Center.Y);
            SortedTiles[counter].m_OffsetZ = (short)(tiles[i].Z);
            if (tiles[i].Flag.HasFlag(TileFlag.Background)) SortedTiles[counter].m_Flags = MultiFlag.BACKGROUND;
            else SortedTiles[counter].m_Flags = MultiFlag.VISIBLE;
            ++counter;
          }
        }
      }
      SetMaxMin();

            ConvertList();
        }

        private MultiComponentList() {
      Tiles = new MTile[0][][];
    }


    public void ExportToFile(string FileName,MultiFileType type) {
      switch (type) {
      case MultiFileType.TXT:
        using (
       var Tex = new StreamWriter(
         new FileStream(FileName, FileMode.Create, FileAccess.ReadWrite), Encoding.GetEncoding(1252))) {
          for (int i = 0; i < SortedTiles.Length; ++i) {
            string r = String.Format(
                "0x{0:X} {1} {2} {3}",
                                  SortedTiles[i].m_ItemID,
                                  SortedTiles[i].m_OffsetX,
                                  SortedTiles[i].m_OffsetY,
                                  SortedTiles[i].m_OffsetZ);
            r += " " + TxtMultiFlags(SortedTiles[i].m_Flags);

            if (SortedTiles[i].m_Tag != null) r += string.Join("", SortedTiles[i].m_Tag.Select(x => $" 0x{x:X}"));
            Tex.WriteLine(r);
          }
        }
        break;
      case MultiFileType.WSC:
        using (
        var Tex = new StreamWriter(
          new FileStream(FileName, FileMode.Create, FileAccess.ReadWrite), Encoding.GetEncoding(1252))) {
          for (int i = 0; i < SortedTiles.Length; ++i) {
            Tex.WriteLine(String.Format("SECTION WORLDITEM {0}", i));
            Tex.WriteLine("{");
            Tex.WriteLine(String.Format("\tID\t{0}", SortedTiles[i].m_ItemID));
            Tex.WriteLine(String.Format("\tX\t{0}", SortedTiles[i].m_OffsetX));
            Tex.WriteLine(String.Format("\tY\t{0}", SortedTiles[i].m_OffsetY));
            Tex.WriteLine(String.Format("\tZ\t{0}", SortedTiles[i].m_OffsetZ));
            Tex.WriteLine("\tColor\t0");
            Tex.WriteLine("}");
          }
        }
        break;
      case MultiFileType.UOA:
        using (
        var Tex = new StreamWriter(
          new FileStream(FileName, FileMode.Create, FileAccess.ReadWrite), Encoding.GetEncoding(1252))) {
                Tex.WriteLine("6 version");
                Tex.WriteLine("1 template id");
                Tex.WriteLine("-1 item version");
                Tex.WriteLine(String.Format("{0} num components", SortedTiles.Length));
                for (int i = 0; i < SortedTiles.Length; ++i) {

            string  r=String.Format(
              "{0} {1} {2} {3} {4}",
                                SortedTiles[i].m_ItemID,
                                SortedTiles[i].m_OffsetX,
                                  SortedTiles[i].m_OffsetY,
                                  SortedTiles[i].m_OffsetZ
                                  );
            r += " " + TxtMultiFlags(SortedTiles[i].m_Flags);
            Tex.WriteLine(r);
          }
        }
        break;
      default:
        Console.WriteLine("unsupported format! {0}", type);
        Profile.Trace();
        break;
      }

    }

  }
}
