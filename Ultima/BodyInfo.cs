using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;

namespace Ultima {

  public class BodyInfo {
    public SortedDictionary<int, AnimInfo> data = new SortedDictionary<int, AnimInfo>();
    int xtra = Animations.NUM_ANIM; //used to store entries that are "difficult" to place

    public List<Equipconv> Equipconv { get; private set; }

    public void Init() {
      Console.WriteLine("mobtypes");
      var v1 = DateTime.Now;
      InitMobTypes();
      Console.WriteLine("elapsed {0}", DateTime.Now - v1); v1 = DateTime.Now;
      Console.WriteLine("bodyconv");
      InitBodyConv();
      Console.WriteLine("elapsed {0}", DateTime.Now - v1); v1 = DateTime.Now;
      Console.WriteLine("body");
      InitBody();
      Console.WriteLine("elapsed {0}", DateTime.Now - v1); v1 = DateTime.Now;
      Console.WriteLine("muls");
      InitAnimMul();
      Console.WriteLine("elapsed {0}", DateTime.Now - v1); v1 = DateTime.Now;
      Console.WriteLine("uops");
      InitAnimUOP();
      Console.WriteLine("elapsed {0}", DateTime.Now - v1); v1 = DateTime.Now;
      Console.WriteLine("anim seq");
      InitAnimSeq();
      Console.WriteLine("elapsed {0}", DateTime.Now - v1); v1 = DateTime.Now;
      Console.WriteLine("equipconv");
      InitEquipconv();
      Console.WriteLine("elapsed {0}", DateTime.Now - v1); v1 = DateTime.Now;
      Console.WriteLine("reorder");
      Reorder();
      Console.WriteLine("elapsed {0}", DateTime.Now - v1); v1 = DateTime.Now;
      Console.WriteLine("dump");
      dump();
      Console.WriteLine("elapsed {0}", DateTime.Now - v1); v1 = DateTime.Now;
      Extend(); //add dummies
    }

    public void Extend() {
      int last = 0;
      //Console.WriteLine("#50 {0}",data.Count);
      foreach (var kv in data) {
        //Console.WriteLine("#51 {0}", kv.Key);
        if (kv.Key > 0 && kv.Key < Animations.NUM_ANIM) last = kv.Key;
      }
      //Console.WriteLine("#52 {0}",last);
      for (int i = 0; i < last; i++) {
        //Console.WriteLine("#54 {0}",i);
        if (data.ContainsKey(i)) continue;
        AnimInfo ai = new AnimInfo(i);
        data[i] = ai;
      }
      //Console.WriteLine("#59");
      if (last==0) {
        AnimInfo ai = new AnimInfo(last );
        data[last] = ai;
      } 
      if (!data[last].IsEmpty()) {
        //Console.WriteLine("#61");
        AnimInfo ai = new AnimInfo(last + 1);
        data[last + 1] = ai;
      }
    }

    internal void RemoveAnim(int body) {

      data[body] = new AnimInfo(body); //replace with empty
      data[body].Dirty = true;
    }



    void Reorder() {
      //favor bodyconv over body
      List<AnimInfo> xtra_ai = new List<AnimInfo>();
      foreach (var v in data) {
        AnimInfo vv = v.Value;
        if (vv.body != null && vv.bodyConv != null) {
          AnimInfo ai = new AnimInfo(vv.original);
          ai.body = vv.body;
          vv.body = null;
          xtra_ai.Add(ai);
          Console.WriteLine("split {0} {1} body1", v.Key, vv.original);
        }
      }

      //follow mobtypes for mul vs uop, 

      foreach (var kv in data) {

        bool useUOP = false;
        var v = kv.Value;
        int nm = 0;
        int nu = 0;
        //this might need refinement to match classic uo (or fix those defintions to be consistent)
        if (nu == 1 && nm == 0 && v.mobTypes != null && v.mobTypes.IsUOP) {
          continue;
        } else if (nm == 1 && nu == 0 && v.bodyConv != null) {
          if (false) {
            //bodyconv mismatch get it moved 
          } else {
            continue;
          }
        } else if (nm + nu <= 1) {
          continue;
        }


        if (v.mobTypes != null && v.mobTypes.IsUOP) useUOP = true;
        int anim = 1;
        if (v.bodyConv != null) {
          if (v.bodyConv.anim2 != -1) anim = 2;
          else if (v.bodyConv.anim3 != -1) anim = 3;
          else if (v.bodyConv.anim4 != -1) anim = 4;
          else if (v.bodyConv.anim5 != -1) anim = 5;
          else if (v.bodyConv.anim6 != -1) anim = 6;

        }
      }
      foreach (var v in xtra_ai) {
        data.Add(xtra, v);
        xtra++;
      }

    }

    //first round so actually no duplicates expected
    void InitMobTypes() {
      string filePath = Files.GetFilePath("mobtypes.txt", null);
      var d = MobTypes.ReadMobTypes(filePath);
      if (d == null) return;
      foreach (var kv in d) {
        int graphic = kv.Key;
        if (!data.ContainsKey(graphic)) { data[graphic] = new AnimInfo(graphic); }
        AnimInfo dd = data[graphic];
        if (dd.mobTypes != null) {
          Console.WriteLine("duplicate mobtypes {0}", graphic);
          data[xtra] = new AnimInfo(graphic);
          dd = data[xtra];
          xtra++;
        }
        dd.mobTypes = kv.Value;
      }
    }

    public AnimInfo GetAnimInfo(int body) {
      if (!data.ContainsKey(body)) return null;
      return data[body];
    }

    private AnimInfo GetAnimInfo(int body, out int hue) {
      hue = 0;
      if (!data.ContainsKey(body)) return null;
      var v = data[body];

      if (v.body != null) {
        body = v.body.Alias;
        hue = v.body.hue;
        int lhue;
        return GetAnimInfo(body, out lhue);
      }
      return v;

    }

    void InitEquipconv() {
      string path = Files.GetFilePath("Equipconv.def", null);
      Equipconv = Ultima.Equipconv.ReadEquipconv(path);

    }

    void InitBodyConv() {
      string path = Files.GetFilePath("Bodyconv.def", null);
      Dictionary<int, BodyConv> res = BodyConv.ReadBodyConv(path);
      if (res == null) return;
      foreach (var kv in res) {
        int original = kv.Key;
        AnimInfo d;
        if (data.ContainsKey(original)) {
          d = data[original];
          if (d.bodyConv != null) {
            data[xtra] = new AnimInfo(original);
            d = data[xtra];
            xtra++;
          }
        } else {
          data[original] = new AnimInfo(original);
          d = data[original];
        }
        d.bodyConv = kv.Value;
      }
    }

    public void InitBody() {

      string filePath = Files.GetFilePath("Body.def", null);
      Dictionary<int, Body> res = Body.ReadBody(filePath);

      if (res == null) return;
      foreach (var kv in res) {
        int original = kv.Key;
        AnimInfo d = null;
        if (data.ContainsKey(original)) {
          d = data[original];
          if (d == null) { Console.WriteLine("null info"); }

          Console.WriteLine("body reuse {0}", original);
          if (d.bodyConv != null) d = null;
          else if (d.body != null) d = null;
        } else {
          Console.WriteLine("body add {0}", original);
          d = new AnimInfo(original);
          data[original] = d;
        }
        if (d == null) {
          Console.WriteLine("body xtra {0}", original);
          d = new AnimInfo(original);
          data[xtra] = d;
          xtra++;
        }
        d.body = kv.Value;
      }
    }


    void InitAnimMul() {
      FileIndex fi;
      int idx;
      //track indexes across mul's
      List<SortedDictionary<int, int>> found = new List<SortedDictionary<int, int>>();
      for (int i = 0; i < 6; i++) found.Add(new SortedDictionary<int, int>());

      foreach (var kv in data) { //bodyconv/mobtype based mapping
        var v = kv.Value;
        AnimInfo.Storage mul = AnimInfo.Storage.UNKNOWN;
        Profile.Write("InitAnimMul4 {0}", kv.Key);
        if (v.mobTypes != null && v.mobTypes.IsUOP) continue; //uop
        if (v.body != null) continue; //alias
        if (v.bodyConv == null && v.mobTypes != null) { //anim 1
          mul = AnimInfo.Storage.ANIM;
        }

        if (v.bodyConv != null && v.mobTypes != null) {
          mul = AnimInfo.Storage.ANIM;
          if (v.bodyConv.anim2 != -1) {
            mul = AnimInfo.Storage.ANIM2;
          } else if (v.bodyConv.anim3 != -1) {
            mul = AnimInfo.Storage.ANIM3;
          } else if (v.bodyConv.anim4 != -1) {
            mul = AnimInfo.Storage.ANIM4;
          } else if (v.bodyConv.anim5 != -1) {
            mul = AnimInfo.Storage.ANIM5;
          } else if (v.bodyConv.anim6 != -1) {
            mul = AnimInfo.Storage.ANIM6;
          }
        }
        int bb = v.GetBody();
        kv.Value.filetype = mul;
        Profile.Write("InitAnimMul5 {0} {1} {2} ", mul, v.original, bb);
        if (kv.Value.filetype == AnimInfo.Storage.UNKNOWN) continue;
        int actions = v.GetActionCount();
        bool hit = false;
        for (int a = 0; a < actions; a++) {
          Animations.GetFileIndex(v, a, 0, out fi, out idx);
          if (fi == null) continue;
          bool valid = fi.Valid(idx, out int length,  out bool patched);
          //Console.WriteLine("iam1 {0} {1} {2}", a, bb, length);
          if (!valid) continue;
          if (length == 0) continue;
          hit = true;
          if (found[(int)mul - 1].ContainsKey(idx)) {
            Console.WriteLine("dupl idx {0}", idx);
          } else {
            found[(int)mul - 1].Add(idx, v.original * 0x10000 + a * 0x100);
          }
          //Console.WriteLine("adding1 f {3} ai {4} idx {0} b {1} a {2} ", idx, bb, a, mul, kv.Key);
        }
        if (!hit) kv.Value.filetype = AnimInfo.Storage.UNKNOWN;
      }


      //AnimInfo d = null;
      for (AnimInfo.Storage mul = AnimInfo.Storage.ANIM; mul <= AnimInfo.Storage.ANIM6; mul++) {
        for (int i = 0; i < Animations.NUM_ANIM; i++) {
          //build temporary anim
          AnimInfo tt = new AnimInfo(i);
          tt.filetype = mul;
          tt.mobTypes = new MobTypes();
          tt.mobTypes.type =
           i < 200 ? MobTypes.MobType.MONSTER :
           i < 400 ? MobTypes.MobType.ANIMAL :
           MobTypes.MobType.HUMAN;
          tt.bodyConv = new BodyConv(true);
          switch (mul) {
          case AnimInfo.Storage.ANIM2: tt.bodyConv.anim2 = i; break;
          case AnimInfo.Storage.ANIM3: tt.bodyConv.anim3 = i; break;
          case AnimInfo.Storage.ANIM4: tt.bodyConv.anim4 = i; break;
          case AnimInfo.Storage.ANIM5: tt.bodyConv.anim5 = i; break;
          case AnimInfo.Storage.ANIM6: tt.bodyConv.anim6 = i; break;
          }
          bool added = false;
          for (int a = 0; a < tt.GetActionCount(); a++) {
            Animations.GetFileIndex(tt, a, 0, out fi, out idx);
            if (fi == null) continue;
            if (found[(int)mul - 1].ContainsKey(idx)) { continue; } //already captured
            found[(int)mul - 1].Add(idx, i * 0x10000 + a * 0x100);
            bool valid = fi.Valid(idx, out int length,  out bool patched);
            if (!valid || length == 0) { continue; }
            //insert the temp anim 
            if (added) continue;
            Console.WriteLine("adding2 f {3} ai {4} idx {0} b {1} a {2} ", idx, i, a, mul, xtra);
            added = true;
            data[xtra] = tt;
            xtra++;
          }
        }
      }
      if (false) {
        for (int i = 0; i < 5; i++) {
          Console.WriteLine("#####   {1} {0}", Animations.GetAnimCount((AnimInfo.Storage)(i + 1)), i);
          int prev = 0;
          foreach (var kv in found[i]) {
            if (prev + 5 != kv.Key) Console.WriteLine("{0} {1} {2}!!", kv.Key, kv.Value >> 16, (kv.Value >> 8) & 0xff);
            else Console.WriteLine("{0} {1} {2}", kv.Key, kv.Value >> 16, (kv.Value >> 8) & 0xFF);
            prev = kv.Key;
          }
        }
      }
    }

    void InitAnimUOP() {
      Console.WriteLine("anim uop");
      for (int i = 0; i < Animations.NUM_ANIM; i++) {
        AnimInfo ai = null;
        if (data.ContainsKey(i)) {
          ai = data[i];
          if (ai.mobTypes != null && !ai.mobTypes.IsUOP) ai = null;
          else if (ai.filetype != AnimInfo.Storage.UNKNOWN) ai = null;
        }
        for (AnimInfo.Storage k = AnimInfo.Storage.UOP1; k <= AnimInfo.Storage.UOP6; k++) {
          for (int a = 0; a < Animations.NUM_ACTION; a++) {
            int index = Animations.UOPIndex(i, a);
            Animations.GetFileIndexUOP(k, i, a, 0, out FileIndex fi, out int idx);
            if (fi != null && fi.Valid(index, out int l,  out bool p)) {
              if (ai == null) { ai = new AnimInfo(i); data[xtra] = ai; xtra++; ai.mobTypes = new MobTypes(); ai.mobTypes.flags |= MobTypes.MobTypeFlags.UOP; }
              ai.filetype = k;
            }
          }
          if (ai != null && ai.filetype == k) ai = null; //if anim info was used invalidate
        }
      }
    }

    public void Read1024() { //not used
      var f = Files.GetMulPath("Anim1024.bin");
      if (f == "") return;
      var Stream = new FileStream(f, FileMode.Open, FileAccess.Read, FileShare.Read);

      var br = new BinaryReader(Stream);
      var n = Stream.Length / (5 * 4);
      Console.WriteLine("num 1024: {0}", n);
      for (int l = 0; l < n; l++) {
        var n0 = br.ReadInt32();
        var n1 = br.ReadInt32();
        var n2 = br.ReadInt32();
        var n3 = br.ReadInt32();
        var n4 = br.ReadInt32();
        //Console.WriteLine("{0}:{1:X} {2:X} {3:X} {4:X} {5:X}", l, n0, n1, n2, n3, n4);
      }
    }

    public void Read256() { //not used
      var f = Files.GetMulPath("Anim256.bin");
      if (f == "") return;
      var Stream = new FileStream(f, FileMode.Open, FileAccess.Read, FileShare.Read);

      var br = new BinaryReader(Stream);
      var n = Stream.Length / (5 * 4);
      Console.WriteLine("num 256: {0}", n);
      for (int l = 0; l < n; l++) {
        var n0 = br.ReadInt32();
        var n1 = br.ReadInt32();
        var n2 = br.ReadInt32();
        var n3 = br.ReadInt32();
        var n4 = br.ReadInt32();
        //Console.WriteLine("{0}:{1:X} {2:X} {3:X} {4:X} {5:X}", l, n0, n1, n2, n3, n4);
      }
    }

    void dump() {
      Console.WriteLine("bodyinfo dump");
      var csv = new StreamWriter("BodyInfo.txt");

      foreach (var kv in data) {
        var d = kv.Value;
        //Console.WriteLine("bodyinfo {0} {1}", kv.Key, d.original);
        csv.WriteLine("-- {0} -- {1} --", kv.Key, d.original);
        csv.WriteLine("FileType {0}", d.filetype);
        if (d.body != null) csv.WriteLine("alias {{{0}}} hue {1}", string.Join(",", d.body.alias), d.body.hue);
        if (d.mobTypes != null) csv.WriteLine("mobtypes {0} {1} {2:X} # {3}", d.mobTypes.type2str(), d.mobTypes.flags2str(), d.mobTypes.xtra, d.mobTypes.comment);
        //csv.WriteLine("seq {0:X}", d.sequences);
        //csv.WriteLine("#bc  {0} ",d.bc_comment);
        //csv.WriteLine("#mob {0} ", d.mobcomment);
        if (d.bodyConv != null) csv.WriteLine("bodyconv {0} {1} {2} {3} {4} # {5} # {6}", d.bodyConv.anim2, d.bodyConv.anim3, d.bodyConv.anim4, d.bodyConv.anim5, d.bodyConv.anim6, d.bodyConv.generated, d.bodyConv.comment);
        //Console.WriteLine("xx10");

        //Console.Write("action map ");
        //foreach (var v in d.actionmap) Console.Write("{0}->{1} ", v.Key, v.Value);
        //Console.WriteLine();
        if (d.animationSequence != null) {
          var das = d.animationSequence;
          csv.WriteLine("sequence");
          foreach (var v in das.Replacements) csv.WriteLine("{0,3}->{1,3} {2,3} {3:X} {4}", v.oldgroup, v.newgroup, v.framecount, v.flags1, (v.hasX1 ? "x" : ""));
        }
      }
      csv.Close();
      Console.WriteLine("bodyinfo dump done");

    }




    //internal List<AnimationSequence> data;
    public void InitAnimSeq() {
      bool print = false;

      Profile.Write("-AnimationSequence-");
      //const int num = 2000 * 0x100;
      const int num = 10000;
      //var csv = new StreamWriter("AnimationSequence.csv");
      //csv.WriteLine("idx,frame,xtra");
      FileIndex seq = new FileIndex("", "", Files.GetMulPath("AnimationSequence.uop"), 0x20000, -1, ".bin", num);
      //data = new List<AnimationSequence>();
      for (int i = 0; i < num; i++) {

        int length;
        byte[] extra;
        bool patched;
        var s = seq.Seek(i, out length, out extra, out patched);
        if (s == null) continue;
        using (BinaryReader bin = new BinaryReader(s)) {
          int tmp;

          //AnimationSequence animseq = new AnimationSequence();
          //var replacements = new List<ASReplace>();
          var animid = bin.ReadInt32();
          Profile.Write("InitAnimSeq {0} {1} ", i, animid);

          AnimInfo d;
          if (!data.ContainsKey(i)) { data[i] = new AnimInfo(i); }
          d = data[i];
          AnimationSequence das = new AnimationSequence();
          if (d.animationSequence!=null) {
            //trusting 'i'! the gorilla has 29, the gorilla giant has 29 too.... 
            Profile.Write("REDEFINING anim!=i {0} {1} ", animid,i);
            //continue;
          }
          d.animationSequence = das;
          for (int k = 0; k < 12; k++) { //skip 48 (4*12)
            tmp = bin.ReadInt32();
            das.unk0[k]=tmp;
            if (tmp != 0) {
              Profile.Write(" non zero {0} {1}", k, tmp);
            }
          }
          var replace = bin.ReadInt32();

          if (print) Console.WriteLine("replace=={0}", replace);

          for (int k = 0; k < replace; k++) {
            ASReplace asr = new ASReplace();
            asr.oldgroup = bin.ReadInt32();
            asr.framecount = bin.ReadInt32(); //this is not the number of frames in the animation
            asr.newgroup = bin.ReadInt32();
            if (asr.newgroup == -1) {
              if (print) Console.Write("{0} -> {1} f:{2} ", asr.oldgroup, asr.newgroup, asr.framecount);
            } else {
              if (print) Console.Write("{0} -> {1} ", asr.oldgroup, asr.newgroup);
              if (asr.framecount != 0) if (print) Console.Write("f!: {0}", asr.framecount);
            }

            asr.flags1 = bin.ReadInt32();
            if (asr.newgroup == -1) {
              if (print) Console.Write("{0:X}", asr.flags1);
            } else {
              if (asr.flags1 != 0x0) if (print) Console.Write("c {0:X}", asr.flags1);
            }


            for (int l = 0; l < 4 * 4; l++) {
              //var v1 = bin.ReadUInt32();
              var v1 = bin.ReadSByte();
              asr.unk1.Add(v1);
              if (asr.newgroup == -1) {
                if (v1 != -128) if (print) Console.Write(" {1}: b {0} ", v1, l);
              } else {
                if (v1 != 0x0) if (print) Console.Write(" {1}: b {0} ", v1, l);
              }
            }
            for (int l = 0; l < 8; l++) {
              tmp = bin.ReadInt32();
              asr.unk2.Add(tmp);
              if (tmp != 0) if (print) Console.Write("a {1} i {0:X} ", tmp, l);
            }
            if (print) Console.WriteLine();
            tmp = bin.ReadInt32();
            if (print) Console.WriteLine("props [#{0}", tmp);
            for (int l = 0; l < tmp; l++) {
              ASProps props = new ASProps();
              props.w0 = bin.ReadInt32();//  01 00 00 00 
              props.w1 = bin.ReadInt32();//  01 00 00 00
              props.w2 = bin.ReadInt32();//  11 00 00 00 
              props.w3 = bin.ReadInt32();//  01 00 00 00 
              props.w4 = bin.ReadInt32();//  01 00 00 00 
              props.w5 = bin.ReadInt32();//  01 00 00 00 
              props.s6 = bin.ReadInt16();//  2b 01 
              props.w7 = bin.ReadInt32();//  00 00 00 00 
              props.s8 = bin.ReadInt16();//  80 3f 
              if (print) Console.WriteLine(" {0}: i {1} i {2} i {3} i {4} i {5} i {6} s {7:X} i {8} s {9:X}", l, props.w0, props.w1, props.w2, props.w3, props.w4, props.w5, props.s6, props.w7, props.s8);
              asr.props.Add(props);
            }
            tmp = bin.ReadInt32();
            if (print) Console.WriteLine("] [#{0}", tmp);
            for (int l = 0; l < tmp; l++) {
              var w0 = bin.ReadInt32();//  00 00 00 00 
              if (print) Console.Write(" {0}: i {1}", l, w0);
              asr.unk3.Add(w0);
            }
            if (print) Console.WriteLine("]");


            das.Replacements.Add(asr);
          }
          var xtra = bin.ReadInt32();
          if (print) Console.WriteLine("seq groups: {0}", xtra);
          for (int k = 0; k < xtra; k++) {
            ASSequence ass = new ASSequence();
            das.sequences.Add(ass);
            ass.mob_mode = bin.ReadByte(); //identifies seq combat/emote/ride/fly/...
                                        //d.sequences |= (1 << seqgroup);
            ass.b2 = bin.ReadSByte();
            ass.def_action = bin.ReadInt32();
            int ff;
            ff = bin.ReadInt32();
            if (print) Console.Write("{0}: group {1} b {2} i {3} [ #{4} ", k, ass.mob_mode, ass.b2, ass.def_action, ff);
            for (int l = 0; l < ff; l++) {
              var assd = new ASSequenceD0();
              assd.b6 = bin.ReadByte();
              assd.n5 = bin.ReadInt32();
              if (print) Console.Write(" b {0} i {1},", assd.b6, assd.n5);
              ass.d0.Add(assd);
            }
            ff = bin.ReadInt32();
            if (print) Console.WriteLine(" ] [#{0} ", ff);
            for (int l = 0; l < ff; l++) { //3 or 1
              var assd = new ASSequenceD1();
              assd.action = bin.ReadByte();
              assd.anim1h = bin.ReadInt32();
              assd.anim2h = bin.ReadInt32();
              if (print) Console.Write(" {0}: b {1} i {2} i {3}", l, assd.action, assd.anim1h, assd.anim2h);
              if (assd.action != l) if (print) Console.Write(" b3={0}", assd.action);
              if (assd.anim1h != assd.anim2h) if (print) Console.Write(" i0!=i1 {0} {1}", assd.anim1h, assd.anim2h);
              if (print) Console.WriteLine();
              ass.d1.Add(assd);
            }
            if (print) Console.WriteLine(" ] [");
            var n1 = bin.ReadInt32();
            for (int l = 0; l < n1; l++) {
              var assd = new ASSequenceD2();
              assd.type = bin.ReadSByte();
              assd.action = bin.ReadSByte();

              if (print) Console.Write(" {0}: b {1} b {2} [", l, assd.type, assd.action);
              var n2 = bin.ReadInt32();
              for (int m = 0; m < n2; m++) {
                var anim = bin.ReadInt32();
                assd.anims.Add(anim);
                if (print) Console.Write(" id {0}", anim);
              }
              if (print) Console.WriteLine(" ]");
              ass.d2.Add(assd);
            }
            if (print) Console.WriteLine(" ]");
          }

          if (print) Console.WriteLine("CHK1 {0} {1}",d.original, d.animationSequence.GetReplacement(3));
          //          csv.WriteLine("{0},{1},{2}", i, animseq.replace, xtra);
        }
      }
     // AnimInfo td = data[29];
     // Console.WriteLine("CHK2 {0} {1}", td.original, td.animationSequence.GetReplacement(3));
      //      csv.Close();
    }

    public static void SaveBody(string dir) {
      string FileName = Path.Combine(dir, "Body.def");
      using (var fs = new FileStream(FileName, FileMode.Create, FileAccess.Write, FileShare.Write)) {
        using (var txt = new StreamWriter(fs)) {
          txt.WriteLine("# Hue'ed aliases");
          txt.WriteLine("# Generated by UoFiddler ");
          txt.WriteLine("# ORIG_BODY { NEW_BODY } HUE");
          for (int i = 0; i < Animations.NUM_ANIM; i++) {
            AnimInfo ai = Animations.GetAnimInfo(i);
            if (ai == null) continue;
            if (ai.body == null) continue;
            txt.WriteLine(ai.body.ToTxt(i));
          }
        }
      }
    }

    public static void SaveBodyDef(string dir) {
      string FileName = Path.Combine(dir, "Bodyconv.def");
      using (var fs = new FileStream(FileName, FileMode.Create, FileAccess.Write, FileShare.Write)) {
        using (var txt = new StreamWriter(fs)) {
          txt.WriteLine("# Given a body id, it will return the index in");
          txt.WriteLine("# anim2.mul/anim3.mul/etc the game should use instead of art from anim.mul");

          txt.WriteLine("# 0 - 199 = MOnsters        ");
          txt.WriteLine("# 200 - 399 = Animals       ");
          txt.WriteLine("# 400 + = HUmans/Elves and Equipment        ");
          txt.WriteLine("#       ");
          txt.WriteLine("# The maximum value for an index is 2048.       ");
          txt.WriteLine("#       ");
          txt.WriteLine("#Generated by UoFiddler ");
          txt.WriteLine("# <Object> <LBR version (anim2)> <AoS version (anim3)> <AoW version (anim4)><Mondain version (anim5)>       ");

          for (int i = 0; i < Animations.NUM_ANIM; i++) {
            AnimInfo ai = Animations.GetAnimInfo(i);
            if (ai == null) continue;
            if (ai.bodyConv == null) continue;
            txt.WriteLine(ai.bodyConv.ToTxt(i,Animations.HasAnim6()));
          }
        }
      }
    }

    public static void SaveMobTypes(string dir) {
      string FileName = Path.Combine(dir, "mobtypes.txt");
      using (var fs = new FileStream(FileName, FileMode.Create, FileAccess.Write, FileShare.Write)) {
        using (var txt = new StreamWriter(fs)) {
          txt.WriteLine("# Animationt types for animation lookups");
          txt.WriteLine("# Generated by UoFiddler ");
          txt.WriteLine("# ID TYPE FLAGS ??");
          for (int i = 0; i < Animations.NUM_ANIM; i++) {
            AnimInfo ai = Animations.GetAnimInfo(i);
            if (ai == null) continue;
            if (ai.mobTypes == null) continue;

            txt.WriteLine(ai.mobTypes.ToTxt(i));
          }
        }
      }
    }

    public static void SaveAnimationSequence(string dir) {
      //FileIndex seq = new FileIndex("", "", Files.GetMulPath("AnimationSequence.uop"), 0x20000, -1, ".bin", num, false, false);
      string filename = "AnimationSequence.uop";
      filename = Path.Combine(dir, filename);
      Console.WriteLine("saving to {0}", filename);
      UOPFile uf = new UOPFile(4, true);
      uf.FirstTable = 40;
      uf.TableSize = 100;
      for (int i = 0; i < Animations.NUM_ANIM; i++) {
        AnimInfo ai = Animations.GetAnimInfo(i);
        if (ai == null) continue;
        if (ai.animationSequence == null) continue;
        //Console.WriteLine("#665 save animation sequence {0}", i);
        MemoryStream xx = ai.animationSequence.SaveUOP(ai.original);
        if (xx == null) continue;
        string entryName = string.Format("build/{0}/{1:D8}{2}", "animationsequence", i, ".bin");
        uf.Add(entryName, null, xx);
      }
      uf.Save(filename);
    }

  }
}



