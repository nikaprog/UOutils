using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;

namespace Ultima {
  public class ASReplace {
    public int oldgroup;
    public int framecount; //0 if newgroup!=0
    public int newgroup;
    public int flags1; //0 if newgroup!=0
                       /*
                   41100000 0001
                   41400000 0100 411-> 414 change between client versions
                   40C00000 1100 action 31, several in human
                   41300000 0011 pumpkin action 0
                   42860000 1000 animated weapon
                   41f80000 1111 animated weapon
                   41000000 0000 some animal
                   */


    internal List<sbyte> unk1 = new List<sbyte>(); //4x -128 if newgroup=-1 else 0
    internal List<int> unk2 = new List<int>(); //8x usually 0
    internal List<int> unk3 = new List<int>(); // ?
    internal List<ASProps> props = new List<ASProps>(); //if these are present it seems the animation sequence describes multiple animations 
    internal bool hasX1 { get => props.Count != 0; }

    //static public Regex r0 = new Regex(@"replace\s+(\d+)\s*:\s*old\s+(\d+)\s+new\s+(\d+)\s+fc\s+(\d+)\s+flags\s+([0-9a-fA-F]+)");
    static public Regex rx_replace = GenRegex.Regex(@"replace  (#d) : old  (#-d)  new  (#-d)  fc  (#-d)  flags  (#h)");
    static public Regex rx_d = GenRegex.Regex(@"d  (#-d) : (#-d) x (#-d)  (#-d)");
    static public Regex rx_unk3 = GenRegex.Regex(@"unk3: li \( (#d) \) (#-d)?( , (#-d))*");

    public ASReplace() { }
    public ASReplace(ASReplace a1) {
      copy(a1);
    }


    public string ToTxt(int i) {
      string txt = string.Format("replace {0}: old {1} new {2} fc {3} flags {4:X}\n", i, oldgroup, newgroup, framecount, flags1);

      //0x-2 -5x-3 -5x0 0x0 5x0 5x-3 0x-2 0x0   0=~6,1=~5,2=~4 mirrored...
      for (int j = 0; j < 8; j++) {
        txt += string.Format("d {0}: {1}x{2} {3}\n", j, unk1[j * 2], unk1[j * 2 + 1], unk2[j]);
      }
      for (int j = 0; j < props.Count; j++) {
        txt += props[j].ToTxt(i, j);
      }
      txt += string.Format("unk3: li({1}) {0}\n", string.Join(",", unk3), unk3.Count);

      return txt;
    }

    internal void SaveUOP(BinaryWriter bin) {

      bin.Write(oldgroup);
      bin.Write(framecount);
      bin.Write(newgroup);
      bin.Write((int)flags1);


      for (int l = 0; l < 4 * 4; l++) bin.Write(unk1[l]);
      for (int l = 0; l < 8; l++) bin.Write(unk2[l]);
      bin.Write((int)props.Count);
      for (int l = 0; l < props.Count; l++) {
        props[l].SaveUOP(bin);

      }
      bin.Write((int)unk3.Count);
      for (int l = 0; l < unk3.Count; l++) bin.Write(unk3[l]);
    }

    internal void copy(ASReplace a1) {
      oldgroup = a1.oldgroup;
      framecount = a1.framecount;
      newgroup = a1.newgroup;
      flags1 = a1.flags1;
      unk1 = new List<sbyte>(a1.unk1);
      unk2 = new List<int>(a1.unk2);
      unk3 = new List<int>(a1.unk3);
      props.Clear(); 
      foreach( var k in a1.props) {
        props.Add(new ASProps(k));
      }
    }

    internal void SetAnim(int act ,int fc) {
      oldgroup = act;
      newgroup = -1;
      framecount = fc;
      flags1 = 0x41100000;
      unk1.Clear();
      unk2.Clear();
      unk3.Clear();
      for (int i = 0; i < 8; i++) {
        unk1.Add(-128);
        unk1.Add(-128);
        unk2.Add(0);
      }
    }

    internal void SetRef(int act, int vv) {
      oldgroup = act;
      newgroup = vv;
      framecount = 0;
      flags1 = 0;
      unk1.Clear();
      unk2.Clear();
      unk3.Clear();
      for (int i=0;i<8;i++) {
        unk1.Add(0);
        unk1.Add(0);
        unk2.Add(0);
      }
    }
  }
  class ASProps { //some of these seem fixed, most have only a few values
    internal int w0;
    internal int w1;
    internal int w2;
    internal int w3;
    internal int w4;
    internal int w5;
    internal short s6;
    internal int w7;
    internal short s8;
    static public Regex rx_props = GenRegex.Regex(@"props  (#d)  (#d) : (#-d)  (#-d)  (#-d)  (#-d)  (#-d)  (#-d)  (#-d)  (#-d)  (#-d)");

    public ASProps() { }
    public ASProps(ASProps k) {
      copy(k);
    }

    private void copy(ASProps k) {
      w0 = k.w0;
      w1 = k.w1;
      w2 = k.w2;
      w3 = k.w3;
      w4 = k.w4;
      w5 = k.w5;
      s6 = k.s6;
      w7 = k.w7;
      s8 = k.s8;
    }

    public string ToTxt(int i, int j) {
      return string.Format("props {0} {1}: {2} {3} {4} {5} {6} {7} {8} {9} {10}\n", i, j, w0, w1, w2, w3, w4, w5, s6, w7, s8);
    }

    internal void SaveUOP(BinaryWriter bin) {
      bin.Write(w0);
      bin.Write(w1);
      bin.Write(w2);
      bin.Write(w3);
      bin.Write(w4);
      bin.Write(w5);
      bin.Write(s6);
      bin.Write(w7);
      bin.Write(s8);
    }
    
  }
  class ASSequence {
    internal byte mob_mode; //0..6 type of sequences (combat=0,emote/regular=1, ride=2, ...=6 fly,ride,... (so select group on state of mobile)
    internal sbyte b2; //is b2 related to the num of d0 entries?
    internal int def_action; //default action
    internal List<ASSequenceD0> d0 = new List<ASSequenceD0>();
    internal List<ASSequenceD1> d1 = new List<ASSequenceD1>(); //stand/walk/run action
    internal List<ASSequenceD2> d2 = new List<ASSequenceD2>(); //action groups

    static public Regex rx_sequence = GenRegex.Regex(@"sequence  (#d) : grp  (#d)  b  (#-d)  i  (#-d)");
    internal string ToTxt(int i) {
      string txt = "";
      txt += string.Format("sequence {0}: grp {1} b {2} i {3}\n", i, mob_mode, b2, def_action);
      for (int j = 0; j < d0.Count; j++) {
        txt += d0[j].ToTxt(j);
      }
      txt += "\n";
      for (int j = 0; j < d1.Count; j++) {
        txt += d1[j].ToTxt(j);
      }
      for (int j = 0; j < d2.Count; j++) {
        txt += d2[j].ToTxt(j);
      }
      return txt;
    }
  }
  class ASSequenceD0 {
    internal byte b6;
    internal int n5;
    static public Regex rx_d0 = GenRegex.Regex(@"d0  (#d) : b  (#d)  i  (#-d)");
    internal string ToTxt(int j) {
      return string.Format("d0 {2}: b {0} i {1}\n", b6, n5, j);
    }
  }
  class ASSequenceD1 { //movements
    internal byte action; //stand 0, walk 1 run 2
    internal int anim1h; //usually equal but humans of 7 8  or 3 15
    internal int anim2h;
    static public Regex rx_d1 = GenRegex.Regex(@"d1  (#d) : b  (#d)  i0  (#-d)  i1  (#-d)");
    internal string ToTxt(int j) {
      return string.Format("d1 {3}: b {0} i0 {1} i1 {2}\n", action, anim1h, anim2h, j);
    }
  }
  class ASSequenceD2 { //action groups for Animate(type,action) commands
    internal sbyte type;
    internal sbyte action;
    internal List<int> anims = new List<int>(); //sub actions
    static public Regex rx_d2 = GenRegex.Regex(@"d2  (#d) : b  (#-d)  b  (#-d)  li \( (#-d) \) (#-d)?( , (#-d))*");
    internal string ToTxt(int j) {
      return string.Format("d2 {4}: b {0} b {1} li({3}) {2}\n", type, action, string.Join(",", anims), anims.Count, j);
    }
  }
  public class AnimationSequence {
    private List<ASReplace> replacements = new List<ASReplace>();
    internal List<int> unk0 = new List<int>(new int[12]);
    internal List<ASSequence> sequences = new List<ASSequence>();

    static Regex rx_version = new Regex(@"version\s+(\d+)");
    static Regex rx_body = new Regex(@"body\s+(\d+)");
    static Regex rx_unk0 = new Regex(@"unk0\s+(\d+)\s+(\d+)");

    public List<ASReplace> Replacements { get => replacements; set => replacements = value; }

    public int GetReplacement(int ix) {
      foreach (var v in Replacements) {
        if (v.oldgroup == ix) return v.newgroup;
      }
      return -1;
    }
    public bool Defined(int ix) {
      foreach (var v in Replacements) {
        if (v.oldgroup == ix) return true;
      }
      return false;
    }


      internal string ToTxt(int original) {

      string txt = "version 2\n";
      txt += string.Format("body {0}\n", original);

      for (int i = 0; i < Replacements.Count; i++) {
        txt += Replacements[i].ToTxt(i);
      }
      for (int i = 0; i < unk0.Count; i++) {
        txt += string.Format("unk0 {0} {1}\n", i, unk0[i]);
      }
      for (int i = 0; i < sequences.Count; i++) {
        txt += sequences[i].ToTxt(i);
      }
      return txt;

    }

    internal static AnimationSequence ReadTxt(string path) {

      AnimationSequence ass = new AnimationSequence();
      //Regex rx = new Regex(@"(\d+)\s+(-?\d+)(\s+-?\d+)?(\s+-?\d+)?(\s+-?\d+)?\s*(#.*)?"); //tab seperated?


      //string txt = string.Format("replace {0}: old {1} new {2} fc {3} flags {4:X}\n", i, oldgroup, newgroup, framecount, flags1);
      //Regex r1 = new Regex(@"replace\s+(\d+)\s+old\s+");
      Match m = null;
      int cnt=0;
      if (path == null) return null;
      Console.WriteLine("reading {0}", path);
      using (StreamReader ip = new StreamReader(path)) {
        string line;
        int state = 0;
        ASReplace asr = null;
        ASSequence assq = null;
        sbyte vv_sb = 1;
        int vv_i = 1;
        while ((line = ip.ReadLine()) != null) {
          //Console.WriteLine("# {0}", line);
          if ((line = line.Trim()).Length == 0 || line.StartsWith("#")) continue;
          switch (state) {
          case 0:
            m = rx_version.Match(line);
            if (m.Success) { state = 1; } else { return null; } //version marker missing
            break;
          case 1:
            m = rx_body.Match(line);
            cnt = 0;
            if (m.Success) { state = 10; } else { return null; } //body marker missing
            break;
          case 10: //replacements
            m = ASReplace.rx_replace.Match(line); //replace
            if (!m.Success) goto case 20;
            asr = new ASReplace();
            // string txt = string.Format("replace {0}: old {1} new {2} fc {3} flags {4:X}\n", i, oldgroup, newgroup, framecount, flags1);
            int.TryParse(m.Groups[2].Value, out asr.oldgroup);
            int.TryParse(m.Groups[3].Value, out asr.newgroup);
            int.TryParse(m.Groups[4].Value, out asr.framecount);
            int.TryParse(m.Groups[5].Value, NumberStyles.HexNumber, CultureInfo.CurrentCulture, out asr.flags1);
            ass.Replacements.Add(asr);
            state = 11;
            break;
          case 11: //
            //txt += string.Format("d {0}: {1}x{2} {3}\n", j, unk1[j * 2], unk1[j * 2 + 1], unk2[j]);
            m = ASReplace.rx_d.Match(line);
            if (!m.Success) { return null; }
            sbyte.TryParse(m.Groups[2].Value, out vv_sb); asr.unk1.Add(vv_sb);
            sbyte.TryParse(m.Groups[3].Value, out vv_sb); asr.unk1.Add(vv_sb);
            int.TryParse(m.Groups[4].Value, out vv_i); asr.unk2.Add(vv_i);
            int.TryParse(m.Groups[1].Value, out vv_i);
            if (vv_i == 7) state = 12;
            break;
          case 12:
            m = ASProps.rx_props.Match(line);
            if (!m.Success) goto case 13;
            ASProps asp = new ASProps();
            int.TryParse(m.Groups[3].Value, out asp.w0);
            int.TryParse(m.Groups[4].Value, out asp.w1);
            int.TryParse(m.Groups[5].Value, out asp.w2);
            int.TryParse(m.Groups[6].Value, out asp.w3);
            int.TryParse(m.Groups[7].Value, out asp.w4);
            int.TryParse(m.Groups[8].Value, out asp.w5);
            short.TryParse(m.Groups[9].Value, out asp.s6);
            int.TryParse(m.Groups[10].Value, out asp.w7);
            short.TryParse(m.Groups[11].Value, out asp.s8);
            asr.props.Add(asp);
            break;
          case 13:
            //string.Format("unk3: li({1}) {0}\n",  string.Join(",", unk3), unk3.Count);
            //GenRegex.Regex(@"unk3: li \( (#d) \) (#-d)?( , (#-d))*");
            m = ASReplace.rx_unk3.Match(line);
            if (!m.Success) {
              Console.WriteLine("expected unk3 in replace");
              goto case 10;
            }
            if (m.Groups[2].Success) {
              int.TryParse(m.Groups[2].Value, out vv_i);
              asr.unk3.Add(vv_i);
            }
            for (int n = 0; n < m.Groups[4].Captures.Count; n++) {
              int.TryParse(m.Groups[4].Captures[n].Value, out vv_i);
              asr.unk3.Add(vv_i);
            }
            int.TryParse(m.Groups[1].Value, out vv_i);
            if (vv_i != asr.unk3.Count) Console.WriteLine("unk3 count mismatch");
            state = 10;
            break;
          case 20:
            m = rx_unk0.Match(line);
            if (!m.Success) goto case 30;
            int.TryParse(m.Groups[2].Value, out vv_i);
            ass.unk0[cnt]=vv_i;
            cnt++;
            break;
          case 30:
            m = ASSequence.rx_sequence.Match(line);
            if (!m.Success) return null;
            assq = new ASSequence();
            //      txt += string.Format("sequence {0}: grp {1} b {2} i {3}\n",i,group,b2,n3);
            byte.TryParse(m.Groups[2].Value, out assq.mob_mode);
            sbyte.TryParse(m.Groups[3].Value, out assq.b2);
            int.TryParse(m.Groups[4].Value, out assq.def_action);
            ass.sequences.Add(assq);
            state = 31;
            break;
          case 31:
            m = ASSequenceD0.rx_d0.Match(line);
            if (!m.Success) goto case 32;
            //      return string.Format("d0 {2}: b {0} i {1}\n", b6, n5,j);
            ASSequenceD0 assd0 = new ASSequenceD0();
            byte.TryParse(m.Groups[2].Value, out assd0.b6);
            int.TryParse(m.Groups[3].Value, out assd0.n5);
            assq.d0.Add(assd0);
            break;
          case 32:
            m = ASSequenceD1.rx_d1.Match(line);
            if (!m.Success) goto case 33;
            //      return string.Format("d1 {3}: b {0} i0 {1} i1 {2}\n", b3, i0,i1,j);
            ASSequenceD1 assd1 = new ASSequenceD1();
            byte.TryParse(m.Groups[2].Value, out assd1.action);
            int.TryParse(m.Groups[3].Value, out assd1.anim1h);
            int.TryParse(m.Groups[4].Value, out assd1.anim2h);

            assq.d1.Add(assd1);
            break;
          case 33:
            m = ASSequenceD2.rx_d2.Match(line);
            if (!m.Success) goto case 30;
            //{2} parsed in 2 parts
            //return string.Format("d2 {4}: b {0} b {1} li({3}) {2}\n", b4, b5, string.Join(",", anim), anim.Count, j);
            //    static public Regex r0 = GenRegex.Regex(@"d2  (#d) : b  (#-d)  b  (#-d)  li \( (#-d) \) (#-d)?( , (#-d))*");
            //                                                    1       2         3             4        5     6   7      
            ASSequenceD2 assd2 = new ASSequenceD2();
            sbyte.TryParse(m.Groups[2].Value, out assd2.type);
            sbyte.TryParse(m.Groups[3].Value, out assd2.action);
            //4
            if (m.Groups[5].Success) { int.TryParse(m.Groups[5].Value, out vv_i); assd2.anims.Add(vv_i); }
            for (int n = 0; n < m.Groups[7].Captures.Count; n++) {
              int.TryParse(m.Groups[7].Captures[n].Value, out vv_i);
              assd2.anims.Add(vv_i);
            }
            int.TryParse(m.Groups[4].Value, out vv_i);
            if (vv_i != assd2.anims.Count) Console.WriteLine("anim mismatch {0} {1}", vv_i, assd2.anims.Count);
            assq.d2.Add(assd2);
            break;
          }
        }
        ass.sort();

        return ass;
      }
    }

    private void sort() {
      Replacements.Sort(replcomp);
    }

    private int replcomp(ASReplace x, ASReplace y) {
      return x.oldgroup - y.oldgroup;
    }

    public MemoryStream SaveUOP(int animid) {
      MemoryStream ms = new MemoryStream();
      BinaryWriter bin = new BinaryWriter(ms);

      //Console.WriteLine("as0");
      bin.Write(animid);
      //Console.WriteLine("as1 {0}", unk0.Count);

      for (int k = 0; k < 12; k++) bin.Write(unk0[k]);
      //Console.WriteLine("as2 {0}", Replacements.Count);

      sort(); //replacmenets

      bin.Write((int)Replacements.Count);

      for (int k = 0; k < Replacements.Count; k++) {
        replacements[k].SaveUOP(bin);

      }
      //Console.WriteLine("as3 {0}", sequences.Count);
      bin.Write(sequences.Count);
      for (int k = 0; k < sequences.Count; k++) {
        ASSequence ass = sequences[k];
        bin.Write(ass.mob_mode);
        bin.Write(ass.b2);
        bin.Write(ass.def_action);
        bin.Write((int)ass.d0.Count);
        //Console.WriteLine("as4 {0}", ass.d0.Count);
        for (int l = 0; l < ass.d0.Count; l++) {
          var assd = ass.d0[l];
          bin.Write(assd.b6);
          bin.Write(assd.n5);
        }
        //Console.WriteLine("as5 {0}", ass.d1.Count);
        bin.Write((int)ass.d1.Count);
        for (int l = 0; l < ass.d1.Count; l++) { //3 or 1
          var assd = ass.d1[l];
          bin.Write(assd.action);
          bin.Write(assd.anim1h);
          bin.Write(assd.anim2h);
        }
        //Console.WriteLine("as6 {0}", ass.d2.Count);
        bin.Write((int)ass.d2.Count);
        for (int l = 0; l < ass.d2.Count; l++) {
          var assd = ass.d2[l];
          bin.Write(assd.type);
          bin.Write(assd.action);
          bin.Write((int)assd.anims.Count);
          for (int m = 0; m < assd.anims.Count; m++) bin.Write(assd.anims[m]);
        }
        //Console.WriteLine("as7");
      }
      return ms;
    }
  }
}


