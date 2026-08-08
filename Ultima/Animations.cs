using System;
using System.Collections.Generic;
using System.IO;
using Ultima;
/*
anim[X].mul           Animations 
AnimationFrameX.uop   Animations
BodyConv.def          BodyConverter
Body.def              BodyTable
anim1024.bin          AnimationSequences  not read by classic uo
anim256.bin           AnimationSequences
AnimationSequence.uop AnimationSequences  only (some) frame references are used by classic uo
Anim1.def             maps actions to other actions (read by classic uo)
Anim2.def             maps actions to other actions
Corpse.def
EquipConv.def
mobtype.txt




id <200 monster
id >=200,<400 animal
id >=400 human

if no data in mul still use uop
*/
namespace Ultima {
  //MS caps?
  public class Animations {

    public static readonly int NUM_ANIM = 0x2000;
    public static readonly int NUM_ACTION = 0x80;
    // m_FileIndex = new FileIndex(
    //         "Artidx.mul", "Art.mul", "artLegacyMUL.uop", 0x10000 /*0x13FDC*/, 4, ".tga", 0x13FDC, false);

    private static FileIndex m_FileIndex = new FileIndex(Files.GetMulPath("anim.idx"), Files.GetMulPath("anim.mul"), 0x40000, 6);
    private static FileIndex m_FileIndex2 = new FileIndex(Files.GetMulPath("anim2.idx"), Files.GetMulPath("anim2.mul"), 0x10000, -1);
    private static FileIndex m_FileIndex3 = new FileIndex(Files.GetMulPath("anim3.idx"), Files.GetMulPath("anim3.mul"), 0x20000, -1);
    private static FileIndex m_FileIndex4 = new FileIndex(Files.GetMulPath("anim4.idx"), Files.GetMulPath("anim4.mul"), 0x20000, -1);
    private static FileIndex m_FileIndex5 = new FileIndex(Files.GetMulPath("anim5.idx"), Files.GetMulPath("anim5.mul"), 0x20000, -1);
    private static FileIndex m_FileIndex6 = new FileIndex(Files.GetMulPath("anim6.idx"), Files.GetMulPath("anim6.mul"), 0x20000, -1);
    private static FileIndex m_FileIndex_u2 = new FileIndex(null, null, Files.GetMulPath("AnimationFrame1.uop"), 0x10000, -1, ".bin", NUM_ACTION * NUM_ANIM);
    private static FileIndex m_FileIndex_u3 = new FileIndex(null, null, Files.GetMulPath("AnimationFrame2.uop"), 0x20000, -1, ".bin", NUM_ACTION * NUM_ANIM);
    private static FileIndex m_FileIndex_u4 = new FileIndex(null, null, Files.GetMulPath("AnimationFrame3.uop"), 0x20000, -1, ".bin", NUM_ACTION * NUM_ANIM);
    private static FileIndex m_FileIndex_u5 = new FileIndex(null, null, Files.GetMulPath("AnimationFrame4.uop"), 0x20000, -1, ".bin", NUM_ACTION * NUM_ANIM);
    private static FileIndex m_FileIndex_u6 = new FileIndex(null, null, Files.GetMulPath("AnimationFrame5.uop"), 0x20000, -1, ".bin", NUM_ACTION * NUM_ANIM);
    private static FileIndex m_FileIndex_u7 = new FileIndex(null, null, Files.GetMulPath("AnimationFrame6.uop"), 0x20000, -1, ".bin", NUM_ACTION * NUM_ANIM);


    //private static byte[] m_StreamBuffer;
    //private static MemoryStream m_MemoryStream;


    public static BodyInfo bodyInfo = new BodyInfo();

    static Animations() {
      bodyInfo = new BodyInfo();
      bodyInfo.Init();
    }

    /// <summary>
    /// Rereads AnimX files and bodyconv, body.def
    /// </summary>
    public static void Reload() {
      m_FileIndex = new FileIndex(Files.GetMulPath("anim.idx"), Files.GetMulPath("anim.mul"), 0x40000, 6);
      m_FileIndex2 = new FileIndex(Files.GetMulPath("anim2.idx"), Files.GetMulPath("anim2.mul"), 0x10000, -1);
      m_FileIndex3 = new FileIndex(Files.GetMulPath("anim3.idx"), Files.GetMulPath("anim3.mul"),  0x20000, -1);
      m_FileIndex4 = new FileIndex(Files.GetMulPath("anim4.idx"), Files.GetMulPath("anim4.mul"),  0x20000, -1);
      m_FileIndex5 = new FileIndex(Files.GetMulPath("anim5.idx"), Files.GetMulPath("anim5.mul"),  0x20000, -1);
      m_FileIndex6 = new FileIndex(Files.GetMulPath("anim6.idx"), Files.GetMulPath("anim6.mul"), 0x20000, -1);
      m_FileIndex_u2 = new FileIndex(null, null, Files.GetMulPath("AnimationFrame1.uop"), 0x10000, -1, ".bin", NUM_ACTION * NUM_ANIM);
      m_FileIndex_u3 = new FileIndex(null, null, Files.GetMulPath("AnimationFrame2.uop"), 0x20000, -1, ".bin", NUM_ACTION * NUM_ANIM);
      m_FileIndex_u4 = new FileIndex(null, null, Files.GetMulPath("AnimationFrame3.uop"), 0x20000, -1, ".bin", NUM_ACTION * NUM_ANIM);
      m_FileIndex_u5 = new FileIndex(null, null, Files.GetMulPath("AnimationFrame4.uop"), 0x20000, -1, ".bin", NUM_ACTION * NUM_ANIM);
      m_FileIndex_u6 = new FileIndex(null, null, Files.GetMulPath("AnimationFrame5.uop"), 0x20000, -1, ".bin", NUM_ACTION * NUM_ANIM);
      m_FileIndex_u7 = new FileIndex(null, null, Files.GetMulPath("AnimationFrame6.uop"), 0x20000, -1, ".bin", NUM_ACTION * NUM_ANIM);

      bodyInfo = new BodyInfo();
      bodyInfo.Init();

    }
     public static  bool HasAnim6() {
      if (m_FileIndex6.Stream!=null) return true;
      return false;
    }



    public static AnimInfo GetAnimInfo(int body) {
      return bodyInfo.GetAnimInfo(body);
    }
    public static void RemoveAnim(int body) {
    
     
      bodyInfo.RemoveAnim(body);
    }


    /// <summary>
    /// Returns Framelist
    /// </summary>
    /// <param name="body"></param>
    /// <param name="action"></param>
    /// <param name="direction"></param>
    /// <param name="hue">is -1 it will use the body.def hue</param>
    /// <returns></returns>
    /// 
    /// 
    /*
    public static Frame[] GetAnimation(int body, int action, int direction, ref int hue) {

      AnimInfo ai=bodyInfo.GetAnimInfo(body,out int lhue);
      if (hue == -1) {
        Console.WriteLine("hue {0} {1}", hue, lhue);
        hue = lhue;
      }
      int fileType = ai.GetFileType();

      Console.WriteLine("GetAnimation b {0} a {1} d {2} uop {3} type {4} ", body, action, direction, IsUOP, fileType);
      if (fileType > 10) {
        return GetAnimationUOP(ai, action, direction, hue);
      }
      FileIndex fileIndex;
      int index;
      GetFileIndex(ai, action, direction,  out fileIndex, out index);
      if (fileIndex == null) {
        Console.WriteLine("GetAnimation no index {0} {1} {2}", body, action, direction);
        return null;
      }
      int length, extra;
      bool patched;
      Stream stream = fileIndex.Seek(index, out length, out extra, out patched);
      Console.WriteLine("ga 002");

      if (stream == null)
        return null;
      if (m_StreamBuffer == null || m_StreamBuffer.Length < length)
        m_StreamBuffer = new byte[length];
      stream.Read(m_StreamBuffer, 0, length);
      m_MemoryStream = new MemoryStream(m_StreamBuffer, false);

      bool flip = direction > 4;
      Frame[] frames;
      using (BinaryReader bin = new BinaryReader(m_MemoryStream)) {
        Console.WriteLine("ga 002");
        ushort[] palette = new ushort[0x100];

        for (int i = 0; i < 0x100; ++i)
          palette[i] = (ushort)(bin.ReadUInt16() | 0x8000);

        int start = (int)bin.BaseStream.Position;
        int frameCount = bin.ReadInt32();

        int[] lookups = new int[frameCount];

        for (int i = 0; i < frameCount; ++i)
          lookups[i] = start + bin.ReadInt32();

        bool onlyHueGrayPixels = (hue & 0x8000) != 0;

        hue = (hue & 0x3FFF) - 1;

        Hue hueObject;

        if (hue >= 0 && hue < Hues.List.Length)
          hueObject = Hues.List[hue];
        else
          hueObject = null;


        frames = new Frame[frameCount];

        for (int i = 0; i < frameCount; ++i) {
          bin.BaseStream.Seek(lookups[i], SeekOrigin.Begin);
          Console.WriteLine("read frame {0}",i);
          frames[i] = new Frame(palette, bin, flip);

          if (hueObject != null) {
            if (frames[i] != null) {
              if (frames[i].Bitmap != null)
                Console.WriteLine("apply hue");
              hueObject.ApplyTo(frames[i].Bitmap, onlyHueGrayPixels);
            }
          }
        }
        bin.Close();
      }
      m_MemoryStream.Close();
      Console.WriteLine("ga 003");
      return frames;
    }

    private static Frame[] GetAnimationUOP(AnimInfo ai, int action, int direction, int hue) {

      FileIndex fileIndex;
      int index;
      int ft;
      GetFileIndex(ai, action,direction, out fileIndex, out index);
      if (fileIndex == null) {
        Console.WriteLine("GetAnimationUOP no index {0} {1} {2}", ai.original, action, direction);
        return null;
      }
      var str = fileIndex.Seek(index, out int GetAnimLength, out int extra, out bool patched);
      long offset = direction;
      if (direction > 4) offset = 8 - direction;
      bool flip = direction > 4;
      using (BinaryReader bin = new BinaryReader(str)) {
        var start = str.Position;
        var tag = bin.ReadUInt32();
        Console.WriteLine("tag {0}", tag);
        uint t;
        t = bin.ReadUInt32(); Console.WriteLine("1 {0}", t);
        t = bin.ReadUInt32(); Console.WriteLine("d20c {0:X}", t);
        t = bin.ReadUInt32(); Console.WriteLine("82 {0:X}", t);
        short s;
        s = bin.ReadInt16(); Console.WriteLine("? {0}", s);
        s = bin.ReadInt16(); Console.WriteLine("? {0}", s);
        s = bin.ReadInt16(); Console.WriteLine("? {0}", s);
        s = bin.ReadInt16(); Console.WriteLine("? {0}", s);
        var colorcount = bin.ReadUInt32(); Console.WriteLine("colorcount {0:X}", colorcount);
        var colorstart = bin.ReadUInt32(); Console.WriteLine("colorstart 0x28 {0:X}", colorstart);
        //prev. skipped by classic uo

        var framecount = bin.ReadUInt32(); Console.WriteLine("framecount {0}", framecount);
        var datastart = bin.ReadUInt32(); Console.WriteLine("datastart {0:X}", datastart); //used by classic uo !

        //skip rgba palette
        for (int i = 0; i < colorcount; i++) t = bin.ReadUInt32();

        var tt = str.Position;
        Console.WriteLine("pos {0}={1}+{2}", tt, start, datastart); //correct?

        //   wrong see AnimationsLoader.cs ....
        //     get confused about structure (first group/frameid/pallete/PixelFormat offset) en dan actual frames?
        //     but that would allow to hop through those to the right frames (based on the framecount/5 thing)

        //each set is framecount/5,  5--> size SE(towards), S,SW,W,NW(away), the others are mirrored...

        //this is where datastart is supposed to point to
        uint num = framecount / 5;
        int idx = (int)(offset * num);
        long[] fstart = new long[num];
        for (int i = 0; i < framecount; i++) {
          var rstart = str.Position;
          short group = bin.ReadInt16(); Console.WriteLine("group {0} {1}", i, group);
          short frameid = bin.ReadInt16(); Console.WriteLine("frame {0}", frameid);
          s = bin.ReadInt16(); Console.WriteLine("? {0}", s); //skipped by classic uo
          s = bin.ReadInt16(); Console.WriteLine("? {0}", s); //skipped by classic uo
          s = bin.ReadInt16(); Console.WriteLine("? {0}", s); //skipped by classic uo
          s = bin.ReadInt16(); Console.WriteLine("? {0}", s); //skipped by classic uo
          var pixeloffset = bin.ReadUInt32(); Console.WriteLine("pixeloffset {0}", pixeloffset);
          if (i >= idx && i < idx + num) {
            fstart[i - idx] = rstart + pixeloffset;
          }
        }
        Console.WriteLine("frame @ {0} {1} {2} {3}", fstart, idx, direction, framecount);
        bool onlyHueGrayPixels = (hue & 0x8000) != 0;
        hue = (hue & 0x3FFF) - 1;

        Hue hueObject;

        if (hue >= 0 && hue < Hues.List.Length) {
          hueObject = Hues.List[hue];
          Console.WriteLine("uop hueing {0}", hue);
        } else {
          hueObject = null;
          Console.WriteLine("uop no hue {0}", hue);
        }
        Frame[] frames = new Frame[framecount / 5];
        for (int i = 0; i < num; i++) {
          str.Seek(fstart[i], SeekOrigin.Begin);
          Frame f = new Frame(bin, flip);
          frames[i] = f;
          if (hueObject != null) {
            if (frames[i] != null) {
              if (frames[i].Bitmap != null)
                hueObject.ApplyTo(frames[i].Bitmap, onlyHueGrayPixels,true);
            }
          }
        }

        // ushort[] palette = new ushort[0x100];
        // for (int j = 0; j < 0x100; ++j) palette[j] = (ushort)(bin.ReadUInt16() ^ 0x8000);

        //       var frm = new Frame(palette, bin, flip);
        return frames;
      }




    }
    */


    /* not used, not maintained
public static Frame[] GetAnimation(int body, int action, int direction, int fileType)
{
FileIndex fileIndex;
int index;
GetFileIndex(body, action, direction, fileType, out fileIndex, out index);

int length, extra;
bool patched;

Stream stream = fileIndex.Seek(index, out length, out extra, out patched);

if (stream == null)
   return null;


bool flip = direction > 4;

using (BinaryReader bin = new BinaryReader(stream))
{
   ushort[] palette = new ushort[0x100];

   for (int i = 0; i < 0x100; ++i)
       palette[i] = (ushort)(bin.ReadUInt16() ^ 0x8000);

   int start = (int)bin.BaseStream.Position;
   int frameCount = bin.ReadInt32();

   int[] lookups = new int[frameCount];

   for (int i = 0; i < frameCount; ++i)
       lookups[i] = start + bin.ReadInt32();

   Frame[] frames = new Frame[frameCount];

   for (int i = 0; i < frameCount; ++i)
   {
       bin.BaseStream.Seek(lookups[i], SeekOrigin.Begin);
       frames[i] = new Frame(palette, bin, flip);
   }

   return frames;
}
}
*/

    /// <summary>
    /// Is Body with action and direction definied
    /// </summary>
    /// <param name="body"></param>
    /// <param name="action"></param>
    /// <param name="direction"></param>
    /// <returns></returns>
    public static bool IsActionDefined(int body, int action, int direction) {
      var orgbody = body;
      AnimInfo ai = GetAnimInfo(body);
      return ai.IsActionDefined(action);
    }



    /// <summary>
    /// Returns Animationcount in given animfile
    /// </summary>
    /// <param name="fileType"></param>
    /// <returns></returns>
    public static int GetAnimCount(AnimInfo.Storage fileType) {
      int count;
      switch (fileType) {
      default:
      case AnimInfo.Storage.ANIM:
        count = 400 + (int)(m_FileIndex.IdxLength - 35000 * 12) / (12 * 175);
        break;
      case AnimInfo.Storage.ANIM2:
        count = 200 + (int)(m_FileIndex2.IdxLength - 22000 * 12) / (12 * 65);
        break;
      case AnimInfo.Storage.ANIM3:
        count = 400 + (int)(m_FileIndex3.IdxLength - 35000 * 12) / (12 * 175);
        break;
      case AnimInfo.Storage.ANIM4:
        count = 400 + (int)(m_FileIndex4.IdxLength - 35000 * 12) / (12 * 175);
        break;
      case AnimInfo.Storage.ANIM5:
        count = 400 + (int)(m_FileIndex5.IdxLength - 35000 * 12) / (12 * 175);
        break;
      case AnimInfo.Storage.ANIM6:
        count = 400 + (int)(m_FileIndex6.IdxLength - 35000 * 12) / (12 * 175);
        break;
      }
      return count;
    }




    public static int UOPIndex(int body, int action) {
      return body * NUM_ACTION + action;
    }

    /// <summary>
    /// Gets Fileseek index based on fileType,body,action,direction
    /// </summary>
    /// <param name="ai"></param>
    /// <param name="action"></param>
    /// <param name="direction"></param>
    /// <param name="fileIndex"></param>
    /// <param name="index"></param>
    /// 

    public static void GetFileIndex(AnimInfo ai, int action, int direction, out FileIndex fileIndex, out int index) {
      AnimInfo.Storage fileType = ai.GetFileType();
      int body = ai.GetBody();

      if (fileType >= AnimInfo.Storage.UOPS) {
        GetFileIndexUOP(fileType, body, action, direction, out fileIndex, out index);
        return;
      }

      switch (fileType) {
      case AnimInfo.Storage.ANIM: fileIndex = m_FileIndex; break;
      case AnimInfo.Storage.ANIM2: fileIndex = m_FileIndex2; break;
      case AnimInfo.Storage.ANIM3: fileIndex = m_FileIndex3; break;
      case AnimInfo.Storage.ANIM4: fileIndex = m_FileIndex4; break;
      case AnimInfo.Storage.ANIM5: fileIndex = m_FileIndex5; break;
      case AnimInfo.Storage.ANIM6: fileIndex = m_FileIndex6; break;
      default: fileIndex= null; index = -1; return;
      }

      int ac = ai.GetActionCount();
      switch (ac) {
      case 22: index = body * 110; break;
      case 13: index = (body - 200) * 65 + 22000; break;
      case 35: index = (body - 400) * 175 + 35000; break;
      case 9: index = body * 110; break;
      default: index = body * 110; break;
      }
      //Console.WriteLine("gfi {0} {1} {2} {3} {4}",ai.original,fileType,body,ac,index);

      if (index < 0) {
        fileIndex = null;
        index = -1;
        return;
      }
      index += action * 5;

      if (direction <= 4) index += direction;
      else index += direction - (direction - 4) * 2;

    }


    private static int GetIndex(int fileType, int body, int action) {
      int index = -1;
      switch (fileType) {
      default:
      case 1:
        if (body < 200) {
          if (action < 22) index = body * 110; //22 actions
        } else if (body < 400) {
          if (action < 13) index = 22000 + ((body - 200) * 65); //13 actions
        } else {
          if (action < 35) index = 35000 + ((body - 400) * 175); //35 actions
        }
        break;
      case 2:
        if (body < 200) {
          if (action < 22) index = body * 110; //22 actions
        } else if (body < 400) {
          if (action < 13) index = 22000 + ((body - 200) * 65); //13 actions
        } else {
          if (action < 35) index = 35000 + ((body - 400) * 175); //35 actions
        }
        break;
      case 3:
        //65*300=19500
        //33000+110*100=44000
        if (body < 300) {
          if (action < 13) index = body * 65; 
        } else if (body < 400) {
          if (action < 22) index = 33000 + ((body - 300) * 110);
        } else {
          if (action < 35) index = 35000 + ((body - 400) * 175);
        }
        break;
      case 4:
        if (body < 200) {
          if (action < 22) index = body * 110; //22 actions
        } else if (body < 400) {
          if (action < 13) index = 22000 + ((body - 200) * 65); //13 actions
        } else {
          if (action < 35) index = 35000 + ((body - 400) * 175); //35 actions
        }
        break;
      case 5: //body != 34?
        if (body < 200) {
          if (action < 22) index = body * 110; //22 actions
        } else if (body < 400) {
          if (action < 13) index = 22000 + ((body - 200) * 65); //13 actions
        } else {
          if (action < 35) index = 35000 + ((body - 400) * 175); //35 actions
        }
        break;
      }
      return index;
    }

    //ClassicUO?
    // anim3 has a crystal monster at 300 and a tree man at 301 which no longer show this way
    private static int GetIndex2(int fileType, int body, int action) {
      int grp = 0;
      int index = -1; 
      if (body < 200) grp = 0;
      else if (body < 400) grp = 200;
      else grp = 400;

      switch (grp) {
      case 0: if (action <22) index = body * 110; //22 actions
        break;
      case 200: if (action < 13) index = (body - 200) * 65 + 22000; break;
      case 400: if (action <35) index = (body - 400) *175 + 35000; break;
      }
      return index;
    }

    //used to search uop data for anim's
    public static void GetFileIndexUOP(AnimInfo.Storage fileType, int body, int action, int direction, out FileIndex fileIndex, out int index) {
      index = UOPIndex(body, action);
      int l;

      bool p;
      bool b = false;
      switch (fileType) {
      case AnimInfo.Storage.UOP1: b = m_FileIndex_u2 != null && m_FileIndex_u2.Valid(index, out l, out p); fileIndex = m_FileIndex_u2; break;
      case AnimInfo.Storage.UOP2: b = m_FileIndex_u3 != null && m_FileIndex_u3.Valid(index, out l, out p); fileIndex = m_FileIndex_u3; break;
      case AnimInfo.Storage.UOP3: b = m_FileIndex_u4 != null && m_FileIndex_u4.Valid(index, out l, out p); fileIndex = m_FileIndex_u4; break;
      case AnimInfo.Storage.UOP4: b = m_FileIndex_u5 != null && m_FileIndex_u5.Valid(index, out l, out p); fileIndex = m_FileIndex_u5; break;
      case AnimInfo.Storage.UOP5: b = m_FileIndex_u6 != null && m_FileIndex_u6.Valid(index, out l, out p); fileIndex = m_FileIndex_u6; break;
      case AnimInfo.Storage.UOP6: b = m_FileIndex_u7 != null && m_FileIndex_u7.Valid(index, out l, out p); fileIndex = m_FileIndex_u7; break;
      default: fileIndex = null; break;
      }
      if (!b) {
        fileIndex = null;
        index = -1;
      }
      return;
    }





    /// <summary>
    /// Returns Filename body is in
    /// </summary>
    /// <param name="body"></param>
    /// <returns>anim{0}.mul</returns>
    //MS uop?
    public static string GetFileName(int body) {
      AnimInfo ai = Animations.GetAnimInfo(body);
      if (ai == null) return "unknown1";
      AnimInfo.Storage fileType = ai.GetFileType();
      if (fileType == AnimInfo.Storage.UNKNOWN) return "unknown2";
      string res = "";
      if (fileType > AnimInfo.Storage.UOPS) res += String.Format("AnimationFrame{0}.uop", (int)fileType - 10);
      else if (fileType == AnimInfo.Storage.ANIM) res += "anim.mul";
      else res += String.Format("anim{0}.mul", (int)fileType);
      return res;
    }

    public static void Save(AnimInfo.Storage filetype, string path) {
      if (filetype == AnimInfo.Storage.UNKNOWN) return;

      if (filetype < AnimInfo.Storage.UOPS) SaveMul(filetype, path);
      else  SaveUOP(filetype, path);

    }

    private static void SaveUOP(AnimInfo.Storage filetype, string path) {
      string filename = "xx";
   
      switch (filetype) {
      case AnimInfo.Storage.UOP1:filename = "AnimationFrame1.uop";break;
      case AnimInfo.Storage.UOP2:filename = "AnimationFrame2.uop";break;
      case AnimInfo.Storage.UOP3:filename = "AnimationFrame3.uop";break;
      case AnimInfo.Storage.UOP4:filename = "AnimationFrame4.uop";break;
      case AnimInfo.Storage.UOP5: filename = "AnimationFrame5.uop"; break;
      case AnimInfo.Storage.UOP6: filename = "AnimationFrame6.uop"; break;
      default: filename = "AnimationFrameX.uop"; break; //should not happen
      }
      filename = Path.Combine(path, filename);
      Console.WriteLine("saving to {0}", filename);
      UOPFile uf = new UOPFile(4, true);
      uf.FirstTable = 0x28;
      uf.TableSize = 0x64; //100
      for (int i = 0; i < NUM_ANIM; i++) {
        AnimInfo ai = Animations.GetAnimInfo(i);
        if (ai == null) continue;
        if (ai.filetype != filetype) continue;
        if (!ai.Dirty) {
          Console.WriteLine("copy ");
          for (short j = 0; j < NUM_ACTION; j++) {
            AnimInfo.Storage fileType = ai.GetFileType();
            int body = ai.GetBody();
            GetFileIndexUOP(fileType, body, j, 0, out FileIndex fileIndex, out int index);
            if (fileIndex == null) continue;
            //fileIndex.Valid(index, out int l, out bool p);
            string entryName = string.Format("build/{2}/{0:000000}/{1:00}.bin", i, j, "animationlegacyframe");
            uf.Copy(fileIndex, index, entryName);

          }
          continue;
        } else {
          Console.WriteLine("gen");
        }

        for (short j = 0; j < NUM_ACTION; j++) {
          //get the frames cached
          Frames d0 = ai.GetAnimation(j, 0);
          Frames d1 = ai.GetAnimation(j, 1);
          Frames d2 = ai.GetAnimation(j, 2);
          Frames d3 = ai.GetAnimation(j, 3);
          Frames d4 = ai.GetAnimation(j, 4);
          //still no frame set?
          if (!ai.actions.ContainsKey(j)) continue;
          AnimAction fs = ai.actions[j];
          if (fs == null) { Console.WriteLine("no action"); continue; }
          Console.WriteLine("save id {0} a {1} ", i, j);
          MemoryStream head = new MemoryStream();
          for (int h = 0; h < 12; h++) head.WriteByte(0); //no clue what is in there but...
         
         
          MemoryStream xx=  fs.SaveUOP(j,ai.GetAnimType());
          if (xx == null) continue;
          string entryName = string.Format("build/{2}/{0:000000}/{1:00}.bin", i, j, "animationlegacyframe");
          //uf.Add(entryName, head, xx); //XXX why is this not in use 
          uf.Add(entryName, null, xx); 
        }
      }

      uf.Save(Path.Combine(path,filename));
    }

    public static void SaveMul(AnimInfo.Storage filetype, string path) {
      string filename;
      //AnimIdx[] cache;
     //FileIndex fileindex;
      switch (filetype) {
      case AnimInfo.Storage.ANIM:filename = "anim";break;
      case AnimInfo.Storage.ANIM2:filename = "anim2";break;
      case AnimInfo.Storage.ANIM3:filename = "anim3";break;
      case AnimInfo.Storage.ANIM4:filename = "anim4";break;
      case AnimInfo.Storage.ANIM5:filename = "anim5";break;
      case AnimInfo.Storage.ANIM6: filename = "anim6"; break;
      default: filename = "animX";break; //should not happen
      }
      string idx = Path.Combine(path, filename + ".idx");
      string mul = Path.Combine(path, filename + ".mul");
      Console.WriteLine("saving to {0}", filename);
      using (
        FileStream fsidx = new FileStream(idx, FileMode.Create, FileAccess.Write, FileShare.Write),
                              fsmul = new FileStream(mul, FileMode.Create, FileAccess.Write, FileShare.Write)) {
        Dictionary<int, int> map = new Dictionary<int, int>();
        int last = 0;
        Console.WriteLine("indexing");
        for (int i = 0; i < NUM_ANIM; i++) {
          var ai = Animations.GetAnimInfo(i);
          if (ai == null) continue;
          if (ai.GetFileType() != filetype) continue;
  
          switch (filetype) {
          case AnimInfo.Storage.ANIM: map[i] = i; last = i; break;
          case AnimInfo.Storage.ANIM2: map[ai.Anim2] = i; if (ai.Anim2 > last) last = ai.Anim2; break;
          case AnimInfo.Storage.ANIM3: map[ai.Anim3] = i; if (ai.Anim3 > last) last = ai.Anim3; break;
          case AnimInfo.Storage.ANIM4: map[ai.Anim4] = i; if (ai.Anim4 > last) last = ai.Anim4; break;
          case AnimInfo.Storage.ANIM5: map[ai.Anim5] = i; if (ai.Anim5 > last) last = ai.Anim5; break;
          case AnimInfo.Storage.ANIM6: map[ai.Anim6] = i; if (ai.Anim6 > last) last = ai.Anim6; break;
          }
        }

        AnimInfo anim_tmp = new AnimInfo(1);
        anim_tmp.filetype = filetype;
        Console.WriteLine("writing");
        using (BinaryWriter binidx = new BinaryWriter(fsidx), binmul = new BinaryWriter(fsmul)) {
          for (int i = 0; i <= last; i++) {
            if (map.ContainsKey(i)) {
              var ai = Animations.GetAnimInfo(map[i]);
              GetFileIndex(ai, 0, 0, out FileIndex fidx, out int pidx2);
              if (binidx.BaseStream.Position>pidx2*12) {
                //Console.WriteLine("IDX {0} is ahead of animation! {1} {2}",i, binidx.BaseStream.Position , pidx2 * 12);
                binidx.Seek(pidx2 * 12, SeekOrigin.Begin);
              }
              if (binidx.BaseStream.Position < pidx2 * 12) {
                //Console.WriteLine("IDX {0} skipping to {1} {2} {3} {4}",i, pidx2 * 12,ai.filetype,ai.original,map[i]);
                while (binidx.BaseStream.Position < pidx2 * 12) {
                  binidx.Write(-1);
                }
              }
              ai.SaveMul(binmul, binidx);
            }
          }
        }
      }
    }
  }


}
