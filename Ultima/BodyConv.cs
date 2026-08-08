using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;

namespace Ultima {

  public class Body { //defines hued alaises (instead of anim X use anim hued Y) 
    public List<int> alias = new List<int>(); //from body.def
    public int hue = -1;   //from body.def
    public int Alias {
      get =>
alias.Count == 0 ? -1 :
alias.Count >= 3 ? alias[1] :
alias[0];
    }

    public string ToTxt(int original) {
      return String.Format("{0}\t{{ {1} }} \t{2}", original, string.Join(",", alias), hue);
    }

    static public Dictionary<int,Body> ReadBody(string filePath) {
      Dictionary<int, Body> res = new Dictionary<int, Body>();
      //62 {60, 61} 1810
      Regex r = new Regex(@"(\d+)\s*{\s*(\d+)(\s*,\s*(\d+))*\s*}\s*(\d+)"); //tab seperated

      if (filePath == null) return null;
      Console.WriteLine("reading {0}", filePath);
      using (StreamReader def = new StreamReader(filePath)) {
        string line;

        while ((line = def.ReadLine()) != null) {
          if ((line = line.Trim()).Length == 0 || line.StartsWith("#"))
            continue;

          try {
            Match m = r.Match(line);
            if (!m.Success) {
              Console.WriteLine("Body.def cannot parse {0}", line);
              continue;
            }

            string param2 = m.Groups[2].Value;
            string param3 = m.Groups[5].Value;

            int original;
            if (!int.TryParse(m.Groups[1].Value, out original)) {
              Console.WriteLine("Body.def cannot parse animid {0}", line);
              continue;
            }

            Body body = new Body();
            int num;
            if (int.TryParse(m.Groups[2].Value, out num)) body.alias.Add(num);
            if (m.Groups[4].Success) {
              for (int i = 0; i < m.Groups[4].Captures.Count; i++) {
                if (int.TryParse(m.Groups[4].Captures[i].Value, out num)) body.alias.Add(num);
              }
            }
            if (int.TryParse(m.Groups[5].Value, out num)) body.hue = num;
            if (res.ContainsKey(original)) Console.WriteLine("overwriting body id {0}", original);
            res[original] = body;
          } catch(Exception e) {
            Console.WriteLine("crash {0}", e);
          }
        }
        return res;
      }
    }
  }
  public class BodyConv { //defines in which animX and under which index an anim is stored
    public int anim2 = -1; //from bodyconv.def or if mul has un mapped data
    public int anim3 = -1; //from bodyconv.def or if mul has un mapped data
    public int anim4 = -1; //from bodyconv.def or if mul has un mapped data
    public int anim5 = -1; //from bodyconv.def or if mul has un mapped data
    public int anim6 = -1; //latest client has this one...
    public string comment = "";
    public bool generated; //used to flag conv was generated for anim found in mul but not in bodyconv

    public BodyConv(bool v = false) {
      this.generated = v;
    }

    public string ToTxt( int original,bool do6=true) {
      string cmt = comment.Trim();
      if (cmt.Length>0 ) cmt = "#"+cmt;
      if (do6) return string.Format("{0}\t{1}\t{2}\t{3}\t{4}\t{5}\t{6} ", original, anim2, anim3, anim4, anim5,anim6, cmt);
      else return string.Format("{0}\t{1}\t{2}\t{3}\t{4}\t{5} ", original, anim2, anim3, anim4, anim5,  cmt);
    }

    static public Dictionary<int,BodyConv> ReadBodyConv(string path) {
      Dictionary<int, BodyConv> res = new Dictionary<int, BodyConv>();
      //          string path = Files.GetFilePath("Bodyconv.def", null);
      //256 -1  -1  -1  15  #Chief Paroxysmus
      //256 -1  -1  -1  15  -1  #Chief Paroxysmus

      Regex r = new Regex(@"(\d+)\s+(-?\d+)(\s+-?\d+)?(\s+-?\d+)?(\s+-?\d+)?(\s+-?\d+)?\s*(#.*)?"); //tab seperated?

      if (path == null) return null;
      Console.WriteLine("reading {0}", path);

      using (StreamReader ip = new StreamReader(path)) {
        string line;

        while ((line = ip.ReadLine()) != null) {
          if ((line = line.Trim()).Length == 0 || line.StartsWith("#"))
            continue;

          try {
            Match m = r.Match(line);
            if (!m.Success) {
              Console.WriteLine("Bodyconv.def cannot parse {0}", line);
              continue;
            }
            //Console.WriteLine("m={0}", m);
            int original;
            if (!int.TryParse(m.Groups[1].Value, out original)) {
              Console.WriteLine("Bodyconv.def cannot parse animid {0}", line);
              continue;
            }
            //if (!data.ContainsKey(original)) { data[original] = new AnimInfo(original); }
            //AnimInfo d = data[original];
            //if (d.bodyConv != null) Console.WriteLine("overwriting bodyconv {0}", original);
            BodyConv bodyConv = new BodyConv();

            int num;
            if (m.Groups[2].Success && int.TryParse(m.Groups[2].Value.Trim(), out num)) bodyConv.anim2 = num;
            if (m.Groups[3].Success && int.TryParse(m.Groups[3].Value.Trim(), out num)) bodyConv.anim3 = num;
            if (m.Groups[4].Success && int.TryParse(m.Groups[4].Value.Trim(), out num)) bodyConv.anim4 = num;
            if (m.Groups[5].Success && int.TryParse(m.Groups[5].Value.Trim(), out num)) bodyConv.anim5 = num;
            if (m.Groups[6].Success && int.TryParse(m.Groups[6].Value.Trim(), out num)) bodyConv.anim6 = num;
            bodyConv.comment = m.Groups[7].Value.Trim();
            if (bodyConv.comment!="") bodyConv.comment = bodyConv.comment.Substring(1).Trim();
            if (res.ContainsKey(original)) Console.WriteLine("overwriting bodyconv body {0}", original);
            res[original] = bodyConv;
          } catch (Exception e){
            Console.WriteLine("crash {0}", e);
            }
        }
      }
      return res;
    }
  }
  public class MobTypes {
    [Flags]
    public enum MobTypeFlags : uint {
      unk0 = 0x000001,
      Use2IfHitWhileRunning = 0x00002,
      IdleAt8 = 0x00004,
      CanFly = 0x00008,
      unk4 = 0x10,    //anim987,988
      CalcOffsetLowGroupExtended = 0x20,
      CalcOffsetLowGroup = 0x40,
      unk7 = 0x80,       //anim782,806
      unk8 = 0x100,
      unk9 = 0x200,
      CalcOffsetByPeopleGroup = 0x400,
      unk11 = 0x800,
      unk12 = 0x1000,
      unk13 = 0x2000,//13 anim 1068,1433,1440,1479
      unk14 = 0x4000,//14 anim 791 
      unk15 = 0x8000, //alias to human?
      UOP = 0x10000,
      unk17 = 0x20000,//17 human/elf/...?
      unk18 = 0x40000,
      unk19 = 0x80000,
      unk20 = 0x100000,
      unk21 = 0x200000,
      unk22 = 0x400000,
      unk23 = 0x800000,
      unk24 = 0x1000000,
      unk25 = 0x2000000,
      unk26 = 0x4000000,
      unk27 = 0x8000000,
      unk28 = 0x10000000,
      unk29 = 0x20000000,
      unk30 = 0x40000000,
      unk31 = 0x80000000

    };
    public enum MobType : int {
      MONSTER = 0,
      SEA_MONSTER = 1,
      ANIMAL = 2,
      HUMAN = 3,
      EQUIPMENT = 4,
      UOP_MONSTER = 5,
      UNKNOWN = -1,
      UNRECOGNIZED = -2
    }
    public MobType type = MobType.UNKNOWN; //from mobtype.txt 

    public MobTypeFlags flags; //from mobtype.txt

    public uint xtra = 0; //from mobtype.txt
    public bool hasXtra;
    public string comment = "";

    public bool IsUOP {
      get => (flags.HasFlag(MobTypeFlags.UOP)); set {
        if (value) flags |= MobTypeFlags.UOP;
        else flags &= ~(MobTypeFlags.UOP);
      }
    }
    public string type2str() {
      return type.ToString();
    }
    public int GetAnimCount() {
      //Console.WriteLine("gac0 {0} {1}", type, flags);
      if (IsUOP) return 78;

      switch (type) {
      case MobType.MONSTER:
        if (flags.HasFlag(MobTypeFlags.CalcOffsetByPeopleGroup)) return 35;
        if (flags.HasFlag(MobTypeFlags.CalcOffsetLowGroup)) return 13;
        return 22;//"MONSTER";
      case MobType.SEA_MONSTER: 
        return 9; // "SEA_MONSTER";
      case MobType.ANIMAL:
        if (flags.HasFlag(MobTypeFlags.CalcOffsetLowGroupExtended)) {
          if (flags.HasFlag(MobTypeFlags.CalcOffsetByPeopleGroup)) return 35;
          if (flags.HasFlag(MobTypeFlags.CalcOffsetLowGroup)) return 13;
          return 22;
        } 
        return 13; // "ANIMAL";
      case MobType.HUMAN: 
        return 35;  //"HUMAN";
      case MobType.EQUIPMENT: 
        return 35; //"EQUIPMENT";
      }
      return 35;
    }

    static public MobType GetType(int cnt) {
      if (cnt == 22) return MobType.MONSTER;
      if (cnt == 9) return MobType.SEA_MONSTER;
      if (cnt == 13) return MobType.ANIMAL;
      if (cnt == 35) return MobType.HUMAN;
      return MobType.UNKNOWN;
    }

    public string flags2str() {
      return flags.ToString();
    }

    internal string ToTxt(int original) {
      string cmt = comment.Trim();
      if (cmt.Length > 0 ) cmt = "#"+cmt;
      string sx = hasXtra ? string.Format("{0:X}", xtra) : "";
      string type_str = type.ToString();
      if (type == MobType.UOP_MONSTER) type_str = "MONSTER";


      return string.Format("{0}\t{1}\t{2:X}\t{3}\t{4} ", original, type_str, (uint)flags, sx, cmt);
    }
    static public Dictionary<int,MobTypes>  ReadMobTypes(string filePath) {
      if (filePath == null) return null;
      Console.WriteLine("reading {0}", filePath);
      Dictionary<int, MobTypes> res = new Dictionary<int, MobTypes>();
      using (StreamReader def = new StreamReader(filePath)) {
        string line;

        //753 MONSTER 10000 0 # Gargoyle Slave  //tab or space seperated?
        Regex r = new Regex(@"(\d+)\s+(\S+)\s+([A-F0-9]+)?(\s+[A-F0-9]+)?\s*(#.*)?");
        int graphic;

        while ((line = def.ReadLine()) != null) {
          if ((line = line.Trim()).Length == 0 || line.StartsWith("#"))
            continue;
          try {
            Match m = r.Match(line);
            if (!m.Success) {
              Console.WriteLine("mobtypes.txt cannot parse {0}", line);
              continue;
            }
            if (!int.TryParse(m.Groups[1].Value, out graphic)) {
              Console.WriteLine("mobtypes.txt cannot parse animid {0}", line);
              continue;
            }
            var d = new MobTypes();

            if (!Enum.TryParse<MobTypes.MobType>(m.Groups[2].Value, out d.type)) {
              d.type = MobTypes.MobType.UNRECOGNIZED;
            }

            uint flags;
            if (m.Groups[3].Success && uint.TryParse(m.Groups[3].Value.Trim(), NumberStyles.HexNumber, CultureInfo.CurrentCulture, out flags)) d.flags = (Ultima.MobTypes.MobTypeFlags)flags;
            if (m.Groups[4].Success && uint.TryParse(m.Groups[4].Value.Trim(), NumberStyles.HexNumber, CultureInfo.CurrentCulture, out flags)) { d.xtra = flags; d.hasXtra = true; }
            d.comment = m.Groups[5].Value.Trim();
            if (d.comment!="") d.comment = d.comment.Substring(1).Trim(); 
            if (res.ContainsKey(graphic)) { Console.WriteLine("overwriting mobtype {0}", graphic); }
            res[graphic] = d;
          } catch(Exception e) {
            Console.WriteLine("crash {0}", e);
            }
        }
      }
      return res;
    }
  }






  public class Equipconv { //defines replacements for different bodies
    public int body = -1;
    public int anim1 = -1; 
    public int anim2 = -1; 
    public int gump = -1; 
    public int hue =   -1;
    public string comment = "";


    public Equipconv() {
     
    }

    public string ToTxt(int original) {
      string cmt = comment.Trim();
      if (cmt.Length > 0 && cmt.Substring(0, 1) != "#") cmt = "#" + cmt.Substring(1);
      return string.Format("{0}\t{1}\t{2}\t{3}\t{4}\t{5} ", body, anim1, anim2, gump, hue, cmt);
    }

    static public List< Equipconv> ReadEquipconv(string path) {
      List< Equipconv> res = new List<Equipconv>();
      //256 -1  -1  -1  15  #Chief Paroxysmus
      Regex r = new Regex(@"(\d+)\s+(-?\d+)(\s+-?\d+)?(\s+-?\d+)?(\s+-?\d+)?\s*(#.*)?"); //tab seperated?

      if (path == null) return null;
      using (StreamReader ip = new StreamReader(path)) {
        string line;

        while ((line = ip.ReadLine()) != null) {
          if ((line = line.Trim()).Length == 0 || line.StartsWith("#"))
            continue;
        
          try {
            Equipconv ec = new Equipconv();
            Match m = r.Match(line);
            if (!m.Success) {
              Console.WriteLine("Equipconv.def cannot parse {0}", line);
              continue;
            }
            int.TryParse(m.Groups[1].Value, out ec.body);
            int.TryParse(m.Groups[2].Value, out ec.anim1);
            int.TryParse(m.Groups[3].Value, out ec.anim2);
            int.TryParse(m.Groups[4].Value, out ec.gump);
            int.TryParse(m.Groups[5].Value, out ec.hue);
            ec.comment = m.Groups[6].Value;
            res.Add(ec);
          } catch { }
        }
      }
      return res;
    }
  }

}


