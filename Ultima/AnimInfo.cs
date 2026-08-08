using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text.RegularExpressions;
using Ultima.Helpers;

namespace Ultima {
  /*
  art has an anim property in tile data that refers to the anim (so 1 anim can have multiple art)
  default gump is original + 50000 (and for female original +60000
  gump.def does aliases like body.def 
    */
  public class AnimInfo {
    public int original = -1;
    //public int filetype = -1; //1..5 mul 12,13,14,15 uop


    public enum Storage : int {
      UNKNOWN = -1,
      ANIM = 1,
      ANIM2 = 2,
      ANIM3 = 3,
      ANIM4 = 4,
      ANIM5 = 5,
      ANIM6 = 6,
      UOPS = 10,
      UOP1 = 12,
      UOP2 = 13,
      UOP3 = 14,
      UOP4 = 15,
      UOP5 = 16,
      UOP6 = 17,
    }
    public Storage filetype = Storage.UNKNOWN;

    public AnimationSequence animationSequence;
    public Body body;
    public BodyConv bodyConv;
    public MobTypes mobTypes;

    public int maleGump = -1;
    public int femaleGump = -1;

    public Dictionary<int, AnimAction> actions = new Dictionary<int, AnimAction>();
    public string edited { get {
        switch (filetype) {
        case AnimInfo.Storage.ANIM: return "Anim mul1"; 
        case AnimInfo.Storage.ANIM2: return "Anim mul2";
        case AnimInfo.Storage.ANIM3: return "Anim mul3";
        case AnimInfo.Storage.ANIM4: return "Anim mul4";
        case AnimInfo.Storage.ANIM5: return "Anim mul5";
        case AnimInfo.Storage.ANIM6: return "Anim mul6";
        case AnimInfo.Storage.UOP1: return "Anim uop1";
        case AnimInfo.Storage.UOP2: return "Anim uop2";
        case AnimInfo.Storage.UOP3: return "Anim uop3";
        case AnimInfo.Storage.UOP4: return "Anim uop4";
        case AnimInfo.Storage.UOP5: return "Anim uop5";
        case AnimInfo.Storage.UOP6: return "Anim uop6";
        }
        return "Animations";
      } }
    bool _dirty = false;
    public bool Dirty {
      get { return _dirty; }
      set {
        _dirty = value;
        Console.WriteLine("dirty {0} {1} ",body,value);
      } 
      } 
    public int Anim2 {
      get => bodyConv == null ? -1 :
            (bodyConv.anim2 == 68 ? 122 : bodyConv.anim2);
    }
    public int Anim3 { get => bodyConv == null ? -1 : bodyConv.anim3; }
    public int Anim4 { get => bodyConv == null ? -1 : bodyConv.anim4; }
    public int Anim5 { get => bodyConv == null ? -1 : bodyConv.anim5; }
    public int Anim6 { get => bodyConv == null ? -1 : bodyConv.anim6; }

    public AnimInfo(int original) { this.original = original; }
    public AnimInfo(AnimInfo rr) { 
      original = rr.original;
      filetype = rr.filetype;
      animationSequence = rr.animationSequence;
      body = rr.body;
      bodyConv = rr.bodyConv;
      mobTypes = rr.mobTypes;
      actions = rr.actions;
    }

    public bool IsEmpty() {
      if (body != null) return false;
      if (mobTypes != null) return false;
      if (bodyConv != null) return false;
      if (filetype != Storage.UNKNOWN) return false;
      return true;
    }

    public bool match(int mul, int idx) {
      if (bodyConv == null) return false;
      switch (mul) {
      case 1: return original == idx;
      case 2: return bodyConv.anim2 == idx;
      case 3: return bodyConv.anim3 == idx;
      case 4: return bodyConv.anim4 == idx;
      case 5: return bodyConv.anim5 == idx;
      case 6: return bodyConv.anim6 == idx;
      }
      return false;
    }
    int mountheight() { //not entirely inline with classicuo
      int mh = 0;
      switch (original) {
      //classicuo bodydef 
      case 0x00c0:
      case 793: mh = -9; break;
      case 0x579: mh = 9; break;
      case 0x0115: mh = 0; break; //and 0x00c0
      case 0x042d: mh = 3; break;
      //classic uo animationseq
      //case 0x042d:
      case 0x04e6:
      case 0x05f7:
      case 0x04e7: mh = 18; break;
      //case 0x0579:
      case 0x05f6:
      case 0x05a0:
      case 0x1b0: mh = 9; break;
      }
      return mh;
    }

    public int GetFirstAction() {
      for (int i = 0; i < 80; i++) {
        if (IsActionDefined(i)) return i;
      }
      return -1;
    }

    public bool IsActionDefined(int i) {
      if (i >= GetActionCount()) return false;
      if (actions.ContainsKey(i) ) return actions[i]!=null;
      if (filetype == Storage.UNKNOWN) return false;
      FileIndex fi = null;
      int id = 0;
      if (filetype>=Storage.UOPS) {
        int index = Animations.UOPIndex(original, i);
        Animations.GetFileIndexUOP(filetype, original, i, 0, out fi, out id);
        if (fi != null && fi.Valid(index, out int l,  out bool p)) {
          //Console.WriteLine("found action {0}.{1}",original,i);
          return true;
        }
        return false;
      }
      Animations.GetFileIndex(this, i, 0, out fi, out id);
      if (fi == null) return false;
      bool valid = fi.Valid(id, out int length,  out bool patched);
      if (!valid) return false;
      if (length <= 0) return false;
      return true;
    }

    public Storage GetFileType() {
      return filetype;
    }
    public int GetBody() {
      Storage v = GetFileType();
      switch (v) {
      case Storage.ANIM2: if (bodyConv != null) return bodyConv.anim2; break;
      case Storage.ANIM3: if (bodyConv != null) return bodyConv.anim3; break;
      case Storage.ANIM4: if (bodyConv != null) return bodyConv.anim4; break;
      case Storage.ANIM5: if (bodyConv != null) return bodyConv.anim5; break;
      case Storage.ANIM6: if (bodyConv != null) return bodyConv.anim6; break;
      }
      return original;
    }

    public int GetActionCount() {
      if (mobTypes != null) return mobTypes.GetAnimCount();

      if (filetype >= Storage.UOPS) return 78;
      int length = -1;
      switch (filetype) {
      default:
      case Storage.ANIM:
        if (original < 200)
          length = 22; //high
        else if (original < 400)
          length = 13; //low
        else
          length = 35; //people
        break;
      case Storage.ANIM2:
        if (original < 200)
          length = 22; //high
        else if (original < 400)
          length = 13; //low
        else
          length = 35; //people
        break;
      case Storage.ANIM3:
        if (original < 300)
          length = 13;
        else if (original < 400)
          length = 22;
        else
          length = 35;
        break;
      case Storage.ANIM4:
        if (original < 200)
          length = 22;
        else if (original < 400)
          length = 13;
        else
          length = 35;
        break;
      case Storage.ANIM5:
        if (original < 200)
          length = 22;
        else if (original < 400)
          length = 13;
        else
          length = 35;
        break;
      case Storage.ANIM6: //copied from 5 correct?
        if (original < 200)
          length = 22;
        else if (original < 400)
          length = 13;
        else
          length = 35;
        break;
      }
      //Console.WriteLine("gac1 {0}", length);
      return length;
    }



    public string GetDesc1() {
      List<string> xx = new List<string>();
      xx.Add(string.Format("{0}", original));
      xx.Add(filetype.ToString());
      if (body != null) xx.Add(string.Format("b: {0}->({1})({2})", original, string.Join(",", body.alias), body.hue));
      if (bodyConv != null) xx.Add(string.Format("bc: {0} {1} {2} {3} {4}", bodyConv.anim2, bodyConv.anim3, bodyConv.anim4, bodyConv.anim5, bodyConv.anim6));
      if (mobTypes != null) xx.Add(string.Format("mt: {0} ({1})", mobTypes.type2str(), mobTypes.flags2str()));
      if (animationSequence != null) xx.Add(string.Format("as"));
      return string.Join(", ", xx);
    }



    public Frames GetAnimation(int action, int direction, int hue = -1) {
      //Console.WriteLine("#255 ga 000 b{0} a{1} d{2} h{3:X}", original,action,direction,hue);
      if (action >= GetActionCount()) return null;
      if (direction>=5) { //mirror 
        Frames ff = GetAnimation(action, direction-4, hue);
        Frame[] f2 = new Frame[ff.Length];
        for (int i = 0; i < f2.Length; i++) {
          if (ff[i] == null) { f2[i] = null; continue; }
          Bitmap bmp = new Bitmap(ff[i].Bitmap);
          bmp.RotateFlip(RotateFlipType.RotateNoneFlipX);
          int px = ff[i].Center.X;
          int py = ff[i].Center.Y;
          px = ff[i].Width - px;
          f2[i] = new Frame(bmp, new Point(px,py), ff[i].Width, ff[i].Height);
        }
        return new Frames(f2);
      }

      if (body != null) {
        var ai = Animations.GetAnimInfo(body.Alias);
        if (ai == null) return null;
        if (hue == -1) return ai.GetAnimation(action, direction, body.hue);
        else return ai.GetAnimation(action, direction,hue);
      }
      //Console.WriteLine("ga 001");
      AnimAction fs;
      if (actions.ContainsKey(action)) {
        fs = actions[action];
        if (fs == null) return null;
        //if (fs.directions.ContainsKey(direction)) {
          Frames ff = fs.directions[direction];
          //if (ff == null) return null;
          if (hue == -1) return ff;
          Frame[] f2 = new Frame[ff.Length];
          for (int i = 0; i < f2.Length; i++) {
            if (ff[i] == null) { f2[i] = null; continue; }
            Bitmap bmp = new Bitmap(ff[i].Bitmap);
            bool onlyHueGrayPixels = (hue & 0x8000) != 0;
            Hue hueObject = Hues.GetHue(hue & ~0x8000);
            if (hueObject != null) hueObject.ApplyTo(bmp, onlyHueGrayPixels);
            f2[i] = new Frame(bmp, ff[i].Center, ff[i].Width, ff[i].Height);
          }
          return new Frames(f2);
        //} else {
        //  return null;
        //}
      } 
      Storage fileType = GetFileType();
      //Console.WriteLine("#301 ga 002 {0}",fileType);
      if (fileType > Storage.UOPS) {
        actions[action] = GetAnimationUOP( action);
        return GetAnimation(action, direction, hue);
      }

      actions[action] = GetAnimationMUL(action);

      //retry 
      return GetAnimation(action, direction, hue);


    }
    private AnimAction GetAnimationMUL(int action) {
      if (action < 0) return null;
      AnimAction fs = new AnimAction();
      for (int direction = 0; direction < 5; direction++) {
        Animations.GetFileIndex(this, action, direction, out FileIndex fileIndex, out int index);
        if (fileIndex == null) {
          //Console.WriteLine("GetAnimation no index {0} {1} {2}", body, action, direction);
          continue;
        }
        int length;
        byte[] extra;
        bool patched;
        //Console.WriteLine("ga 004 {0} {1}", fileIndex, index);
        Stream stream = fileIndex.Seek(index, out length, out extra, out patched);
        //Console.WriteLine("ga 002 {0}", extra);
        if (length <= 0) continue;


        //byte[] m_StreamBuffer = new byte[length];
        //MemoryStream m_MemoryStream = new MemoryStream(m_StreamBuffer, false);


        bool flip = direction > 4;

        using (BinaryReader bin = new BinaryReader(stream)) {
          //Console.WriteLine("ga 002");
          fs.LoadFramesMUL(direction, bin, extra);
          bin.Close();
        }
        //m_MemoryStream.Close();
        //Console.WriteLine("ga 003");
      }
      if (fs.directions.Count == 0) return null;
      return fs;
    }


    private AnimAction GetAnimationUOP(int action) {
      if (action < 0) return null;
      AnimAction fs = new AnimAction();
      // for (int direction = 0; direction < 5; direction++) {
      Animations.GetFileIndex(this, action, 0, out FileIndex fileIndex, out int index);
      if (fileIndex == null) {
        Console.WriteLine("GetAnimationUOP no index {0} {1} ", original, action);
        return null;
      }
      Console.WriteLine("GetAnimationUOP {0} {1} ", original, action);
      var str = fileIndex.Seek(index, out int GetAnimLength, out byte[] extra, out bool patched);
      //long offset = direction;
      //if (direction > 4) offset = 8 - direction;
      //bool flip = direction > 4;
      if (original==1553) {
        using (var fileStream = File.Create(string.Format("anim{0}_{1}.bin", original, action))) {
          str.Seek(0, SeekOrigin.Begin);
          str.CopyTo(fileStream);
          str.Seek(0, SeekOrigin.Begin);
        }
      }
      var tt=this.GetAnimType();
      using (BinaryReader bin = new BinaryReader(str)) {
        fs.LoadFramesUOP(bin,action,tt);
      }

      if (fs.directions.Count == 0) return null;
      return fs;
    }



    public void SaveMul(BinaryWriter bin, BinaryWriter idx) {
      int n1 = GetActionCount();
      //idx=Animations.GetIndex(GetFileType(), Anim2, 0);
      AnimAction v = null;
      for (int i = 0; i < n1; i++) {
        for (int gg = 0; gg < 5; gg++) {
          Frames f = GetAnimation(i, gg); //get data and get it cached
          if (actions.ContainsKey(i)) v = actions[i];
          if ((v == null)  || (v.directions[gg].Length == 0)) {
            idx.Write(-1);
            idx.Write(-1);
            idx.Write(-1);
            continue;
          }
          long start = bin.BaseStream.Position;
          idx.Write((int)start);

          f.WriteMUL(bin);
          start = bin.BaseStream.Position - start;
          idx.Write((int)start);
          idx.Write(0); //extra...??
        }
      }
    }

    public void LoadFromVD(string file) {
      using (FileStream fs = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read)) {
        using (BinaryReader bin = new BinaryReader(fs)) {
          int filetype = bin.ReadInt16(); //6
          int animtype = bin.ReadInt16();
          if (filetype != 6) return;
          int cnt = 80;
          switch (animtype) {
          case 0: cnt = 22; break;
          case 1: cnt = 13; break;
          case 2: cnt = 35; break;
          }
          Console.WriteLine("load from vd {0} {1}", filetype, animtype);
          actions.Clear();
          Dirty = true;
          for (int i = 0; i < cnt; ++i) {
            AnimAction ffs = new AnimAction();
            for (int dir = 0; dir < 5; dir++) {
              var lookup = bin.ReadInt32();
              var length = bin.ReadInt32();
              var extra = bin.ReadBytes(4);
              var curr = bin.BaseStream.Position;
              //Console.WriteLine("pos {0} len {1} xtra {2}", lookup, length,extra);
              if ((lookup > 0) && (lookup < bin.BaseStream.Length) && (length > 0)) {
                bin.BaseStream.Seek(lookup, SeekOrigin.Begin);
                ffs.LoadFramesMUL(dir, bin, extra);
                actions[i] = ffs; //store it if it has content
              }
              bin.BaseStream.Seek(curr, SeekOrigin.Begin);
            }
          }
          //and get all the other things filled in
          this.filetype = Storage.UNKNOWN;
          bodyConv = null;
          body = null;
          mobTypes = new MobTypes();
          mobTypes.comment = file;
          mobTypes.type = MobTypes.GetType(cnt);
          if (mobTypes.type == MobTypes.MobType.UNKNOWN) {
            mobTypes.IsUOP = true;
            mobTypes.type = MobTypes.MobType.HUMAN;
          }

        }
      }
    }


    public void ExportToVD(string file) {
      //AnimInfo ai = Animations.GetAnimInfo(body);
      //AnimIdx[] cache = GetCache(filetype);
      //FileIndex fileIndex;
      //int index;
      //GetFileIndex(body, filetype, 0, 0, out fileIndex, out index);
      using (var fs = new FileStream(file, FileMode.Create, FileAccess.Write, FileShare.Write)) {
        using (var bin = new BinaryWriter(fs)) {
          bin.Write((short)6);

          int animlength = GetActionCount();
          int currtype = 3; //78
          switch(animlength) {
          case 13: currtype = 1; break;
          case 9:  currtype = 0; break;
          case 22: currtype = 0; break;
          case 35: currtype = 2; break;
          }
          bin.Write((short)currtype); 
          long indexpos = bin.BaseStream.Position;
          for (int i = 0; i < animlength; i++) {
            for (int d = 0; d < 5; d++) {
              bin.Write(-1); //lookup
              bin.Write(-1); //length
              bin.Write(-1); //extra
            }
          }
          for (int i = 0; i < animlength; i++) {
            for (int d = 0; d < 5; d++) {
              Console.WriteLine("tovd {0} {1}", i, d);
              long animpos = bin.BaseStream.Position;
              Frames ffs=GetAnimation(i, d);
              if (ffs==null) {
                Console.WriteLine("no frames...");
                indexpos += 12; //to next index
                continue;
              }
              ffs.WriteMUL(bin);
              long animpos2 = bin.BaseStream.Position;
              bin.BaseStream.Seek(indexpos, SeekOrigin.Begin);
              bin.Write((int)animpos);
              bin.Write((int)(animpos2-animpos));
              bin.Write(ffs.mul_xtra);
              indexpos = bin.BaseStream.Position; //move to next
              bin.BaseStream.Seek(animpos2, SeekOrigin.Begin); //back to end
            }
          }
        }
      }
    }


    //ultima patch !! need second path to dump art/gumps
    public string LoadFromUOPatch(string file,string Xpath) {
      using (FileStream fs = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read)) {
        using (BinaryReader bin = new BinaryReader(fs)) {
          char c0 = bin.ReadChar(); //'U'
          char c1 = bin.ReadChar(); //'O'
          char c2 = bin.ReadChar(); //'P'
          byte c3 = bin.ReadByte(); //'U'
          if (c0 != 'U' || c1 != 'O' || c2 != 'P' || c3 != 4) {
            Console.WriteLine("uop anim signature fail {0}{1}{2}{3}", c0, c1, c2, c3);
            return "not an uop";
          }
          ulong num = bin.ReadUInt64();
          Console.WriteLine("uop actions:{0}/5", num);
          actions.Clear();
          Dirty = true;
          string res = "";
          int art = 0;
          int gump = 0;
          string bname=Path.GetFileNameWithoutExtension(file);
          for (int i = 0; i < (int)num / 5; ++i) {
            AnimAction ffs = new AnimAction();
            for (int dir = 0; dir < 5; dir++) {
              var verdata = bin.ReadByte(); //?
              var idx = bin.ReadInt32(); //??
              var length = bin.ReadInt32();
              var extra = bin.ReadBytes(4);
              var curr = bin.BaseStream.Position;
              Console.WriteLine("tag {0} idx {1} len {2} xtra {3}", verdata, idx, length, extra);
              if (verdata==4) { //art.mul
                var bmp=Art.LoadStatic(bin.BaseStream, length);
                string f2 = Path.Combine(Xpath, string.Format("{0}_art{1}.png", bname,art));
                if (bmp != null) {
                  res += String.Format("saved {0}\n", f2);
                  bmp.Save(f2, ImageFormat.Png);
                }
                art++;
              } else if (verdata==12) { //gump.mul
                var bmp = Gumps.LoadGump(bin.BaseStream,length,extra );
                string f2 = Path.Combine(Xpath, string.Format("{0}_gump{1}.png", bname, gump));
                if (bmp != null) {
                  res += String.Format("saved {0}\n", f2);
                  bmp.Save(f2, ImageFormat.Png);
                }
                gump++;
              } else if (verdata==6) {
                if (length > 0) {
                  ffs.LoadFramesMUL(dir, bin, extra);
                  actions[i] = ffs; //store it if it has content
                }
              } else { 
                Console.WriteLine("skipping {0}", verdata);
                long indexpos = bin.BaseStream.Position + length;
                bin.BaseStream.Seek(indexpos, SeekOrigin.Begin);
                res += String.Format("skipped a type {0} element\n", verdata);
              }
            }
          }
          //and get all the other things filled in
          filetype = Storage.UNKNOWN;
          bodyConv = null;
          body = null;
          mobTypes = new MobTypes();
          mobTypes.comment = file;
          mobTypes.type = MobTypes.GetType((int)(num / 5));
          if (mobTypes.type == MobTypes.MobType.UNKNOWN) {
            mobTypes.IsUOP = true;
            mobTypes.type = MobTypes.MobType.HUMAN;
          }


          return "Success " + res;

        }
      }
    }

    public void ExportToUOPatch(string file) {
      using (var fs = new FileStream(file, FileMode.Create, FileAccess.Write, FileShare.Write)) {
        using (var bin = new BinaryWriter(fs)) {
          bin.Write('U');
          bin.Write('O');
          bin.Write('P');
          bin.Write((byte)4);
          int animlength = GetActionCount();
          bin.Write((long)animlength * 5);
          for (int i = 0; i < animlength; i++) {
            for (int d = 0; d < 5; d++) {
              Frames ffs = GetAnimation(i, d);
              bin.Write((byte)6); //verdata type
              bin.Write((int)123); //offset? id? patch index?
              if (ffs == null) {
                bin.Write((int)0); //len (mul) 0 or -1?
                bin.Write((int)0); //xtra (mul)
              } else {
                long indexpos = bin.BaseStream.Position;
                bin.Write((int)0); //len (mul) 0 or -1?
                bin.Write(ffs.mul_xtra); //xtra (mul)
                long animpos = bin.BaseStream.Position;
                ffs.WriteMUL(bin);
                long animpos2 = bin.BaseStream.Position;
                bin.BaseStream.Seek(indexpos, SeekOrigin.Begin);
                bin.Write((int)(animpos2 - animpos)); //fix len
                bin.BaseStream.Seek(animpos2, SeekOrigin.Begin);
              }
            }
          }
        }
      }
    }
    public void ExportToFolder(string dir) {
      //File.
      Directory.CreateDirectory(dir);
      Console.WriteLine("export Body.def");
      string fname = Path.Combine(dir, "Info.txt");
      using (var fi = new FileStream(fname, FileMode.Create, FileAccess.Write, FileShare.Write)) {
        using (var txti = new StreamWriter(fi)) {
          txti.WriteLine("animation: {0}", original);
          txti.WriteLine("storage: {0}", filetype);
          txti.WriteLine("animtype: {0}", GetAnimType());
          if (body != null) {
            string FileName = Path.Combine(dir, "Body.def");
            using (var fs = new FileStream(FileName, FileMode.Create, FileAccess.Write, FileShare.Write)) {
              using (var txt = new StreamWriter(fs)) {
                txt.WriteLine(body.ToTxt(original));
              }
            }
            txti.WriteLine("body.def: yes");
          } else {
            txti.WriteLine("body.def: no");
          }
          Console.WriteLine("export Bodyconv.def");
          if (bodyConv != null) {
            string FileName = Path.Combine(dir, "Bodyconv.def");
            using (var fs = new FileStream(FileName, FileMode.Create, FileAccess.Write, FileShare.Write)) {
              using (var txt = new StreamWriter(fs)) {
                txt.WriteLine(bodyConv.ToTxt(original));
              }
            }
            txti.WriteLine("Bodyconv.def: yes");
          } else {
            txti.WriteLine("Bodyconv.def: no");
          }
          Console.WriteLine("export mobtypes.def");
          if (mobTypes != null) {
            string FileName = Path.Combine(dir, "mobtypes.def");
            using (var fs = new FileStream(FileName, FileMode.Create, FileAccess.Write, FileShare.Write)) {
              using (var txt = new StreamWriter(fs)) {
                txt.WriteLine(mobTypes.ToTxt(original));
              }
            }
            txti.WriteLine("mobtypes.def: yes");
          } else {
            txti.WriteLine("mobtypes.def: no");
          }
          Console.WriteLine("export AnimationSequence.def");
          if (animationSequence != null) {
            string FileName = Path.Combine(dir, "AnimationSequence.def");
            using (var fs = new FileStream(FileName, FileMode.Create, FileAccess.Write, FileShare.Write)) {
              using (var txt = new StreamWriter(fs)) {
                txt.WriteLine(animationSequence.ToTxt(original));
              }
            }
            txti.WriteLine("AnimationSequence.def: yes");
          } else {
            txti.WriteLine("AnimationSequence.def: no");
          }
          Console.WriteLine("export animations");
          for (int i = 0; i < Animations.NUM_ACTION; i++) {
            Frames ff = GetAnimation(i, 0);
            if (ff == null) continue;
            //did not store xtra..
            //this.actions[i].directions[0].idxextra
            if (!IsActionDefined(i)) continue;
            string f1 = Path.Combine(dir, string.Format("action{0,0:D2}", i));
            Directory.CreateDirectory(f1);
            using (var fs = new FileStream(Path.Combine(f1, "center.def"), FileMode.Create, FileAccess.Write, FileShare.Write)) {
              using (var txt = new StreamWriter(fs)) {
                txt.WriteLine("v2");
                for (int j = 0; j < 5; j++) {
                  ff = GetAnimation(i, j);
                  if (ff == null) {
                    Console.WriteLine("no frames {0} {1}", i, j);
                    continue;
                  }
                  for (int k = 0; k < ff.Length; k++) {
                    if (ff[k] == null) continue;
                    string f2 = Path.Combine(f1, string.Format("frame_{0,0:D2}_{1,0:D2}.png", j, k));
                    ff[k].Bitmap.Save(f2, ImageFormat.Png);
                    //                    drawX += -m_MainPicture.Center.X * zoom;
                    //                    drawY += (-m_MainPicture.Center.Y - m_MainPicture.Height) * zoom;
                    //v1                    txt.WriteLine("{0}\t{1}\t{2}\t{3}", j, k, ff.frames[k].Center.X, ff.frames[k].Height - ff.frames[k].Center.Y);
                    txt.WriteLine("{0}\t{1}\t{2}\t{3}", j, k, ff[k].Center.X, ff[k].Height + ff[k].Center.Y);
                  }
                }
              }
            }
          }
          HashSet<int> gumps=new HashSet<int>(); //gumps to collect
          HashSet<int> items = new HashSet<int>(); //items.to collect
          foreach (var k in Animations.bodyInfo.Equipconv) {
            if (k.anim2 != original) continue; //anim2 is the where the gump applies to
            if (k.gump > 0) gumps.Add(k.gump);
            txti.WriteLine("equipconv: {0} {1} {2} {3} {4}", k.body, k.anim1, k.anim2, k.gump, k.hue);

          }

          gumps.Add(50000 + original);
          gumps.Add(60000 + original);
          foreach (var k in gumps) {
            string f2 = Path.Combine(dir, string.Format("gump{0}.png", k));

            var gg = Gumps.GetGump(k);
            Console.WriteLine("getgump {0}: {1}", k, gg);
            if (gg != null) {
              gg.Save(f2, ImageFormat.Png);
              txti.WriteLine("gump: {0}", k);
            }
          }
          items.Add(original);
          for (int x = 0; x < TileData.ItemTable.Length; x++) {
            var k = TileData.ItemTable[x];
            if (!k.Flags.HasFlag(TileFlag.Wearable)) continue;
            Console.WriteLine("wearable {0} {1} {2} {3}",x,k,k.Animation,original);
            if (!items.Contains(k.m_Animation)) continue;
            var item=Art.GetStatic(x);
            //Console.WriteLine("GetStatic {0}: {1}", k, item);
            if (item != null) {
              string f2 = Path.Combine(dir, string.Format("item{0}.png", x));
              item.Save(f2, ImageFormat.Png);
              txti.WriteLine("==item: {0} {1}==", x, k.m_Animation);
              txti.WriteLine(k.Clip);
              //int num = StringList.Item2Cliloc(x);
              //txti.WriteLine("cliloc: {0}", Cliloc.cliloc.GetString(num)); //not a global...
            }
          }
        }
      }
    }

    public string LoadFromFolder(string dir) {
      filetype = Storage.UNKNOWN;
      body = null;
      bodyConv = null;
      mobTypes = null;
      animationSequence = null;
      actions.Clear();
      Dirty = true;
      string FileName;

      FileName = Path.Combine(dir, "Body.def");
      if (File.Exists(FileName)) {
        var d = Body.ReadBody(FileName);
        if (d.Count != 1) { return String.Format("{0} read failed", FileName); }
        foreach (var kv in d) {
          body = kv.Value;
        }
      }

      FileName = Path.Combine(dir, "Bodyconv.def");
      if (File.Exists(FileName)) {
        var d = BodyConv.ReadBodyConv(FileName);
        if (d.Count != 1) { return String.Format("{0} read failed", FileName); }
        foreach (var kv in d) {
          bodyConv = kv.Value;
        }
      }
      FileName = Path.Combine(dir, "mobtypes.def");
      if (File.Exists(FileName)) {
        var d = MobTypes.ReadMobTypes(FileName);
        if (d.Count != 1) { return String.Format("{0} read failed", FileName); }
        foreach (var kv in d) {
          mobTypes = kv.Value;
        }
      }

      FileName = Path.Combine(dir, "AnimationSequence.def");
      if (File.Exists(FileName)) {
        animationSequence = AnimationSequence.ReadTxt(FileName);
        if (animationSequence == null) { return String.Format("{0} read failed", FileName); }
      }

      for (int i = 0; i < Animations.NUM_ACTION; i++) { //all are not present initially.
        actions.Add(i, null);
      }
      for (int i = 0; i < Animations.NUM_ACTION; i++) {
        //Frames ff = GetAnimation(i, 0);
        //if (ff == null) continue;
        string f1 = Path.Combine(dir, string.Format("action{0,0:D2}", i));
        string cf1 = Path.Combine(f1, "center.def");
        if (!File.Exists(cf1)) continue;
        AnimAction fs = new AnimAction();
        int v = 1;

        using (StreamReader def = new StreamReader(cf1)) {
          string line;
          Regex r = GenRegex.Regex(@"(#d)  (#d)  (#-d)  (#-d)");
          while ((line = def.ReadLine()) != null) {
            if ((line = line.Trim()).Length == 0 || line.StartsWith("#")) continue;
            if (line == "v2") { v = 2; continue; }
            Match m = r.Match(line);
            if (!m.Success) continue; //ignore line?
            int.TryParse(m.Groups[1].Value, out int dr);
            int.TryParse(m.Groups[2].Value, out int fi);
            int.TryParse(m.Groups[3].Value, out int x);
            int.TryParse(m.Groups[4].Value, out int y);
            string f2 = Path.Combine(f1, string.Format("frame_{0,0:D2}_{1,0:D2}.png", dr, fi));
            List<Frame> lf = new List<Frame>();
            Frames ff;
            //if (fs.directions.ContainsKey(dr)) {
            actions[i] = fs; //set to present
              ff = fs.directions[dr];
              for (int ffi = 0; ffi < ff.Length; ffi++) lf.Add(ff[ffi]);
            //} else {
            //  ff = new Frames();
            //  fs.directions.Add(dr, ff);
            //}
            Frame fff = null;
            if (!File.Exists(f2)) {
              return string.Format("Error file does not exist {0}", f2);
            }
            int oh = 0;
            int ox = 0;
            int oy = 0;
            using (var t1 = new Bitmap(f2)) {
              oh = t1.Height;
              var t2 = t1.Trim(out ox, out oy);
              fff = new Frame(t2);
            }
            if (fff==null) return string.Format("Error file does not load {0}", f2);
            //r=h-y
            //y=h-r

            //r=h+y
            //y=r-h

            //int x = FramePoint.X - fff.Center.X;
            //int y = FramePoint.Y - (fff.Center.Y + fff.Height);
            //e.Graphics.DrawImage(fff.Bitmap, x, y);
            //Center Y is weird...
            var y2 =y-oy;  //is the new position from the top
            var y3 =y2- fff.Height; // is the new position

            if (v==1) fff.Center = new Point(x-ox, (oh - y)-oy);  // y=fh-cy cy=fh-y
            else fff.Center = new Point(x - ox, y3);  // y=fh-cy cy=fh-y

            if (fi==lf.Count) lf.Add(fff); //add
            else if (fi<lf.Count) { //replace
              lf[fi] = fff;
            } else {
              while (fi!=lf.Count) { lf.Add(null); } //skip
              lf.Add(fff);
            }
            ff.Set(lf.ToArray());
          }
        }

       
      }
      //graphics...

      return "Success";
    }

    public void RemoveAction(int currAction) {
      GetAnimation(currAction, 0);
      actions[currAction] = null;
      Dirty = true;
    }
    public void SwapAction(int act, int vv) {
      Dirty = true;
      Console.WriteLine("swap {0} {1}", act, vv);
      GetAnimation(act, 0);
      GetAnimation(vv, 0);
      var tmp=actions[act] ;
      actions[act] = actions[vv];
      actions[vv] = tmp;
      //Console.WriteLine("swapped animations");
      if (animationSequence == null) return;
      ASReplace a1 = null;
      ASReplace a2 = null;
      foreach (ASReplace k in  animationSequence.Replacements) {
        if (k.newgroup == act) k.newgroup = vv;
        else if (k.newgroup == vv) k.newgroup = act;
        if (k.oldgroup == act) a1 = k;
        if (k.oldgroup == vv) a2 = k; 
      }
      if (a1 == null) { a1 = new ASReplace(); a1.SetRef(act, vv); }
      if (a2 == null) { a2 = new ASReplace(); a2.SetRef(vv, act); }
      ASReplace tmp2 = new ASReplace(a1);
      a1.copy(a2);
      a2.copy(tmp2);
      //Console.WriteLine("swapped sequences");
    }
    public void RemoveFrame(int action, int dir, int idx) {
      Dirty = true;
      Frames v = GetAnimation(action, dir); //ensure those are loaded
      v.Remove(idx);
    }

    public void ReplaceFrame(int action, int dir, int frameindex, Bitmap bmp) {
      Dirty = true;
      Frames v = GetAnimation(action, dir); //ensure those are loaded
      List<Frame> vv = new List<Frame>();
      for (int vvi = 0; vvi < v.Length; vvi++) vv.Add(v[vvi]);
      if (bmp == null) {
        vv[frameindex] = null;
      } else {
        if (vv[frameindex]==null) {
          vv[frameindex] = new Frame();
          vv[frameindex].Center = new Point(0, 0);
        }
        vv[frameindex].Bitmap.Dispose();
        vv[frameindex].Bitmap = bmp;
        vv[frameindex].Width = bmp.Width;
        vv[frameindex].Height = bmp.Height;
      }
      //FIXME mark palette dirty?

      v.Set(vv.ToArray());
    }
    public void AddFrame(int action, int dir, Bitmap bitmap) {
      Dirty = true;
      Frames v = GetAnimation(action, dir); //ensure those are loaded
      List<Frame> vv = new List<Frame>();
      for (int vvi = 0; vvi < v.Length; vvi++) vv.Add(v[vvi]);
      Frame n = new Frame(bitmap);
      vv.Add(n);
      v.Set( vv.ToArray());
    }

    public MobTypes.MobType GetAnimType() {
      if (mobTypes != null && mobTypes.type >= 0) {
        return mobTypes.type;
      }
      return MobTypes.GetType(GetActionCount());
//      return MobTypes.MobType.UNKNOWN;
    }

    public void RemoveAnimSeq(int act) {
      if (animationSequence == null) return;
      Dirty = true;
      foreach (var v in animationSequence.Replacements) {
        if (v.oldgroup == act) { 
          animationSequence.Replacements.Remove(v);
          return;
          }
      }
    }

    public void CreateAnimSeq(int act) {
      Frames fr = GetAnimation(act, 0); //ensure those are loaded
      if (fr == null) return;
      Dirty = true;
      if (animationSequence == null) animationSequence = new AnimationSequence();
      ASReplace r = null;
      foreach (ASReplace v in animationSequence.Replacements) {
        if (v.oldgroup==act) {
          r = v;
          break;
        }
      }
      if (r==null) {
        r = new ASReplace();
        r.oldgroup = act;
        animationSequence.Replacements.Add(r);
      }
      r.SetAnim(act,fr.Length);
    }

    public void CreateAnimSeqRef(int act, int vv) {
      Dirty = true;
      if (animationSequence == null) animationSequence = new AnimationSequence();
      ASReplace r = null;
      foreach (ASReplace v in animationSequence.Replacements) {
        if (v.oldgroup == act) {
          r = v;
          break;
        }
      }
      if (r == null) {
        r = new ASReplace();
        r.oldgroup = act;
        animationSequence.Replacements.Add(r);
      }
      r.SetRef(act,vv);
    }
    public void RemoveAnimSeqRef(int act) {
      Dirty = true;
      Frames fr = GetAnimation(act, 0); //ensure those are loaded
      if (fr == null) return;
      if (animationSequence == null) animationSequence = new AnimationSequence();
      ASReplace r = null;
      foreach (ASReplace v in animationSequence.Replacements) {
        if (v.oldgroup == act) {
          r = v;
          break;
        }
      }
      if (r == null) {
        r = new ASReplace();
        r.oldgroup = act;
        animationSequence.Replacements.Add(r);
      }
      r.SetAnim(act, fr.Length);
    }

    /// load into RAM to avoid re-loading when e.g. settings are changed
    public void Load() {
      for (int i=0;i<GetActionCount();i++) {
        for (int j=0;j<5;j++) GetAnimation(i, j);
      }
    }
  }
}


