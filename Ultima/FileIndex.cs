#region References
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
#endregion

namespace Ultima {
  public sealed class FileIndex {
    //arbitrary big numbers
    public const int  UNKNOWN = 0x70000000;
    public const int ASSETMAP = 0x70000004;
    public const int HOUSING = 0x70000001;
    public const int WEARABLES = 0x70000002;
    public const int SPEECH = 0x70000003;
    class HashEntry {
      public readonly string name;
      public readonly int idx = 0x70000000;
      public HashEntry(string n, int i) { name = n; idx = i; }
    }
    public Dictionary<int,Entry3D> Index { get; private set; }=new Dictionary<int,Entry3D>();
    public Stream Stream { get; private set; }
    public long IdxLength { get; private set; }
    private readonly string MulPath;

    public bool IsUOP { get { return MulPath.EndsWith(".uop"); } }

    public bool DoExport(string file) {
      var args = Environment.GetCommandLineArgs();
      var ff = Path.GetFileName(file);

      for (int aa = 0; aa < args.Length - 1; aa++) if (args[aa] == "-export" && args[aa + 1] == ff) return true;
      Console.WriteLine("no export {0}", ff);
      return false;
    }
  public Stream SeekRaw(int index, out int length, out byte[] header, out bool patched) {
      Profile.Write("Seek {0}", index);
      //Profile.Trace();
      header = new byte[] { };
      length = 0;
      patched = false;
      if (!Index.ContainsKey(index)) {
        //Console.WriteLine("seek outside index {0} {1}", index, Index.Length);
        return null;
      }

      Entry3D e = Index[index];

      if (e.lookup < 0) //0 is legal !!!
{
        Console.WriteLine("file index {0}: {1} no offset", MulPath, index);
        return null;
      }

      if (e.length == -1) {
        //    Console.WriteLine("file index: no data");
        return null;
      }

      length = e.length & 0x7FFFFFFF;
      header = e.extra;

      if ((e.length & (1 << 31)) != 0) //or e.length<0....
      {
        Console.WriteLine("patched {0}", index);
        patched = true;
        Verdata.Seek(e.lookup);
        return Verdata.Stream;
      }

      if (e.length <= 0) {
        length = 0;
        //    Console.WriteLine("file index: no data");
        return null;
      }

      if ((Stream == null) || (!Stream.CanRead) || (!Stream.CanSeek)) {
        if (MulPath == null) {
          Stream = null;
        } else {
          //   Console.WriteLine("re-opened {0}", MulPath);
          Stream = new FileStream(MulPath, FileMode.Open, FileAccess.Read, FileShare.Read);
        }
      }

      if (Stream == null) {
        length = 0;
        return null;
      } else if (Stream.Length < e.lookup) {
        length = 0;
        return null;
      }

      patched = false;
      Console.WriteLine("offset to {0} {1}", e.lookup, e.flags);

      Stream.Seek(e.lookup, SeekOrigin.Begin);
      if (e.headerLength > 0) {
        header = new byte[e.headerLength];
        for (int i = 0; i < e.headerLength; i++) header[i] = (byte)Stream.ReadByte();
      }

      //length = e.origlength;
      length = e.length;
      return Stream;

    }

    public Stream Seek(int index, out int length, out byte[] header, out bool patched) {
      Profile.Write("Seek {0}", index);
      //Profile.Trace();
      header = new byte[] { };
      length = 0;
      patched = false;
      if (!Index.ContainsKey(index)) {
        //Console.WriteLine("seek outside index {0} {1}", index, Index.Length);
        return null;
      }

      Entry3D e = Index[index];

      if (e.lookup < 0) //0 is legal !!!
{
        Console.WriteLine("file index {0}: {1} no offset", MulPath, index);
        return null;
      }

      if (e.length == -1) {
        //    Console.WriteLine("file index: no data");
        return null;
      }

      length = e.length & 0x7FFFFFFF;
      header = e.extra;

      if ((e.length & (1 << 31)) != 0) //or e.length<0....
      {
        Console.WriteLine("patched {0}", index);
        patched = true;
        Verdata.Seek(e.lookup);
        return Verdata.Stream;
      }

      if (e.length <= 0) {
        length = 0;
        //    Console.WriteLine("file index: no data");
        return null;
      }

      if ((Stream == null) || (!Stream.CanRead) || (!Stream.CanSeek)) {
        if (MulPath == null) {
          Stream = null;
        } else {
          //   Console.WriteLine("re-opened {0}", MulPath);
          Stream = new FileStream(MulPath, FileMode.Open, FileAccess.Read, FileShare.Read);
        }
      }

      if (Stream == null) {
        length = 0;
        return null;
      } else if (Stream.Length < e.lookup) {
        length = 0;
        return null;
      }

      patched = false;
      Console.WriteLine("offset to {0} {1}", e.lookup, e.flags);

      Stream.Seek(e.lookup, SeekOrigin.Begin);
      if (e.headerLength > 0) {
        header = new byte[e.headerLength];
        for (int i = 0; i < e.headerLength; i++) header[i] = (byte)Stream.ReadByte();
      }

      length = e.origlength;
      if (e.flags == 0) {
        return Stream;
      }

      if (e.flags == 0x1) { //zlib

        var src = new BinaryReader(Stream);

        byte[] inp = src.ReadBytes(e.length);
        //byte[] outp = new byte[e.origlength+100];
        int len = e.origlength;
        var xxx = ZlibNative.DecompressStream(ref len, inp, e.length);
        Console.WriteLine("decompress {0} {1} act:{2}", e.origlength, e.length, len);
        if (xxx == null) return null;
        //var xxx = new MemoryStream(outp);
        xxx.Seek(0, SeekOrigin.Begin);
        return xxx;
      }
      if (e.flags == 0x3) { //zlib/bwt

        var src = new BinaryReader(Stream);

        byte[] inp = src.ReadBytes(e.length);

        if (false) {
          Console.WriteLine("writing data{0}", index);
          using (var fileStream = File.Create(string.Format("data{0}.bin", index))) {
            fileStream.Write(inp, 0, e.length);
          }
        }

        //byte[] outp = new byte[e.origlength+100];
        int len = e.origlength;
        byte[] yyy;
        using (var xxx = ZlibNative.DecompressStream(ref len, inp, e.length)) {
          if (xxx == null) {
            Console.WriteLine("decompress {0} {1} act:{2}", e.origlength, e.length, len);
            return null;
          }
          xxx.Seek(0, SeekOrigin.Begin);

          if (false) {
            Console.WriteLine("writing data z{0}", index);
            using (var fileStream = File.Create(string.Format("data_z{0}.bin", index))) {
              xxx.Seek(0, SeekOrigin.Begin);
              xxx.CopyTo(fileStream);
              xxx.Seek(0, SeekOrigin.Begin);
            }
          }

          yyy = ClassicUO.Utility.BwtDecompress.Decompress(new BinaryReader(xxx));
          Console.WriteLine("decompress {0} {1} act:{2} {3}", e.origlength, e.length, len, yyy.Length);
          length = yyy.Length;

          if (false) {
            Console.WriteLine("writing data bwt{0}", index);
            using (var fileStream = File.Create(string.Format("data_bwt{0}.bin", index))) {
              fileStream.Write(yyy, 0, yyy.Length);
            }
          }
        }
        //var xxx = new MemoryStream(outp);
        return new MemoryStream(yyy);
      }
      Console.WriteLine("unknown FLAGS {0}", e.flags);
      return null;
    }

    public bool Valid(int index, out int length,  out bool patched) {
      if (!Index.ContainsKey(index)) {
        length =  0;
        patched = false;
        return false;
      }

      Entry3D e = Index[index];

      if (e.lookup < 0) {
        length =  0;
        patched = false;
        return false;
      }

      length = e.length & 0x7FFFFFFF;


      if ((e.length & (1 << 31)) != 0) {
        Console.WriteLine("patched {0}", index);

        patched = true;
        return true;
      }

      if (e.length < 0) {
        length =  0;
        patched = false;
        return false;
      }

      if ((MulPath == null) || !File.Exists(MulPath)) {
        length =  0;
        patched = false;
        return false;
      }

      if ((Stream == null) || (!Stream.CanRead) || (!Stream.CanSeek)) {
        Stream = new FileStream(MulPath, FileMode.Open, FileAccess.Read, FileShare.Read);
      }

      if (Stream.Length < e.lookup) {
        length =  0;
        patched = false;
        return false;
      }

      patched = false;

      return true;
    }


    public FileIndex(string idxFile, string mulFile, int length, int file)
       :this(idxFile, mulFile,null,length,file,".dat",-1) { }


      public FileIndex(
        string idxFile,
        string mulFile,
        string uopFile,
        int length,
        int file,
        string uopEntryExtension,
        int idxLength
        ) {

      string idxPath = idxFile;
      MulPath = mulFile;
      string uopPath = uopFile;
      Profile.Write("looking for {0}, {1}, {2}. len {3}", idxFile, mulFile, uopFile, length);
      //Index = new Entry3D[length];
      Index = new Dictionary<int, Entry3D>();
      /*



      string idxPath = null;
      MulPath = null;
      string uopPath = null;

     // if (Files.MulPath == null){ Files.LoadMulPath();}


      {
          idxPath = Files.GetMulPath(idxFile);
          MulPath = Files.GetMulPath(mulFile);
          uopPath= Files.GetMulPath(uopFile);
          Console.WriteLine("Z0 {0}", uopPath);
          if (String.IsNullOrEmpty(idxPath)) {
              idxPath = null;
          } else {
              if (String.IsNullOrEmpty(Path.GetDirectoryName(idxPath))) {
                  idxPath = Path.Combine(Files.RootDir, idxPath);
              }

              if (!File.Exists(idxPath)) {
                  idxPath = null;
              }
          }

          if (String.IsNullOrEmpty(MulPath)) {
              MulPath = null;
          } else {
              if (String.IsNullOrEmpty(Path.GetDirectoryName(MulPath))) {
                  MulPath = Path.Combine(Files.RootDir, MulPath);
              }

              if (!File.Exists(MulPath)) {
                  MulPath = null;
              }
          }

          if (String.IsNullOrEmpty(uopPath)) {
              uopPath = null;
          } else {
              if (String.IsNullOrEmpty(Path.GetDirectoryName(uopPath))) {
                  uopPath = Path.Combine(Files.RootDir, uopPath);
              }

              if (!File.Exists(uopPath)) {
                  uopPath = null;
              } else {
                  MulPath = uopPath;
              }
          }
      }

      Console.WriteLine("path? {0}, {1}, {2}.", idxPath, MulPath, uopPath);
      Files.SetMulPath(mulFile,MulPath);
      Files.SetMulPath(uopFile,uopPath);
      Files.SetMulPath(idxFile,idxPath );
      */
      /* UOP files support code, written by Wyatt (c) www.ruosi.org
       * idxLength variable was added for compatibility with legacy code for art (see art.cs)
       * At the moment the only UOP file having entries with extra field is gumpartlegacy.uop,
       * and it's two dwords in the beginning of the entry.
       * It's possible that UOP can include some entries with unknown hash: not really unknown for me, but
       * not useful for reading legacy entries. That's why i removed unknown hash exception throwing from this code
       */


      if (uopPath != "" && uopPath != null) {
        MulPath = uopPath;
        Console.WriteLine("using uop {0}", uopPath);

        using (var index = new FileStream(uopPath, FileMode.Open, FileAccess.Read, FileShare.Read)) {
          Stream = new FileStream(uopPath, FileMode.Open, FileAccess.Read, FileShare.Read);

          var fi = new FileInfo(uopPath);
          string uopPattern = fi.Name.Replace(fi.Extension, "").ToLowerInvariant();

          var br = new BinaryReader(Stream);
          {
            br.BaseStream.Seek(0, SeekOrigin.Begin);

            if (br.ReadInt32() != 0x50594D) //'MYP '
            {
              throw new ArgumentException("Bad UOP file.");
            }

            int version = br.ReadInt32(); // version
            int signature=br.ReadInt32(); // signature (timestamp?)
            long nextBlock = br.ReadInt64();
            int capacity=br.ReadInt32(); // block capacity
            int count = br.ReadInt32();

            if (idxLength > 0) {
              IdxLength = idxLength * 12;
              length = idxLength;
              //Index = new Entry3D[length];
              Index = new Dictionary<int, Entry3D>();
            }
            if (count > idxLength) {
              IdxLength = count * 12;
              length = count;
              //Index = new Entry3D[count];
              Index = new Dictionary<int, Entry3D>();
            }
            for (int i = 0; i < length; i++) {
              Index[i]=new Entry3D();
              Index[i].lookup = -1;
            } 
            var hashes = new Dictionary<ulong, HashEntry>();

            string format = "";
            Console.WriteLine("#430 version: {0} signature: 0x{1:X} firstblock: 0x{2:X} cap: 0x{3:X}  cnt: {4}", version, signature, nextBlock, capacity, count);
            {
              string format1 = "build/{0}/{1:D8}{2}";
              string format2 = "build/{0}/{1:000000}{2}";
              format = format2;
              if (version != 4) format = format1;
              if (uopPattern == "soundlegacymul") format = format1;
              if (uopPattern == "gumpartlegacymul") format = format1;

            }
            //return "build/artlegacymul/{0:00000000}.tga";
            //return "build/gumpartlegacymul/{0:00000000}.tga";
            //return "build/soundlegacymul/{0:00000000}.dat";
            //return String.Concat( "build/map", typeIndex, "legacymul/{0:00000000}.dat" );
            //build/?/housing.bin (runuo/Server/MultiData.cs  0x126D1E99DDEDEE0A
            /*
            for (int i = 0; i < 0; i++) {
                string entryName;
                ulong hash;
                entryName = string.Format(format, uopPattern, i, uopEntryExtension);
                hash = HashFileName(entryName);
                if (!hashes.ContainsKey(hash)) hashes.Add(hash, i);

                Console.WriteLine("{0}", entryName);
            }

//0xffff00 //dir
//0xff     //entrie?
            */
            switch (uopPattern) {
            case "animationframe1":
            case "animationframe2":

            case "animationframe3":
            case "animationframe4":
            case "animationframe5":
            case "animationframe6": {
                for (int i = 0; i < Animations.NUM_ANIM; i++) { //animation id
                  for (int j = 0; j < Animations.NUM_ACTION; j++) { //action/group


                    //derived from assetmap.xml
                    string entryName = string.Format("build/{2}/{0:000000}/{1:00}.bin", i, j, "animationlegacyframe");
                    ulong hash = HashFileName(entryName);
                    if (!hashes.ContainsKey(hash)) {
                      //  hashes.Add(hash, i * 0x200 + j);
                      hashes.Add(hash, new HashEntry(entryName,Animations.UOPIndex(i, j)));
                      //Console.WriteLine("{0} {1:X} animid {2} group {3}", entryName, hash,i,j);
                    }

                  }
                }
              }
              break;

            case "mainmisc": {
                hashes.Add(HashFileName("data/assetmap.xml"), new HashEntry("data/assetmap.xml", ASSETMAP));
                hashes.Add(HashFileName("data/speech.csv"), new HashEntry("data/speech.csv", SPEECH));
                hashes.Add(HashFileName("data/wearables.xml"), new HashEntry("data/wearables.xml", WEARABLES));
              }
              break;
            case "multicollection": {
                hashes.Add(HashFileName("build/multicollection/housing.bin"), new HashEntry("build/multicollection/housing.bin",HOUSING));
                goto default;
              }
            case "animationsequence": {

                format = "build/{0}/{1:D8}{2}";
                goto default;
              }
            default: {
                for (int i = 0; i < length; i++) {
                  string entryName;
                  ulong hash;
                  entryName = string.Format(format, uopPattern, i, uopEntryExtension);
                  hash = HashFileName(entryName);
                  if (!hashes.ContainsKey(hash)) {
                    hashes.Add(hash, new HashEntry (entryName, i));
                    //     Console.WriteLine("#508 {0} {1:X}", entryName, hash);
                  }
                }
              }
              break;
            }





            Console.WriteLine("#519 build hashes");
            br.BaseStream.Seek(nextBlock, SeekOrigin.Begin);

            do {
              int filesCount = br.ReadInt32();
              nextBlock = br.ReadInt64();

              IProfile lp = new NoProfile();
              for (int i = 0; i < filesCount; i++) {
                lp.LWrite("start {0}", i);
                //Console.WriteLine("idx {0}", i);
                long offset = br.ReadInt64();
                int headerLength = br.ReadInt32(); //DataBlockLength in the mythic code
                int compressedLength = br.ReadInt32();
                int decompressedLength = br.ReadInt32();
                ulong hash = br.ReadUInt64();
                br.ReadUInt32(); // Adler32
                short flag = br.ReadInt16();
                //Console.WriteLine("#520 {0} c:{1} o:{2}",flag,compressedLength,decompressedLength);
             

                if (offset == 0) continue;

                Entry3D e = new Entry3D();

                e.lookup = (int)(offset);
                e.headerLength = headerLength;
                e.length = (flag == 3 || flag == 1) ? compressedLength : decompressedLength;
                e.origlength = decompressedLength;
                e.flags = flag;
                e.extra = new byte[] { };

                //Console.WriteLine("Y1");
                /*
                if (hasExtra) //move out of index read?
                {

                  long curPos = br.BaseStream.Position;

                  //br.BaseStream.Seek(offset + headerLength, SeekOrigin.Begin);
                  br.BaseStream.Seek(offset, SeekOrigin.Begin);
                  byte[] extra = br.ReadBytes(8);

                  short extra1 = (short)((extra[3] << 24) | (extra[2] << 16) | (extra[1] << 8) | extra[0]);
                  short extra2 = (short)((extra[7] << 24) | (extra[6] << 16) | (extra[5] << 8) | extra[4]);

                  //e.lookup += 8;
                  e.extra = extra1 << 16 | extra2;

                  br.BaseStream.Seek(curPos, SeekOrigin.Begin);
                }
                */
                //Console.WriteLine("idx l {0} o {1} f {2}", headerLength, offset, flag);

                HashEntry idx;
                if (hashes.TryGetValue(hash, out idx)) {
                  // Console.WriteLine("hash hit {0:X}",hash);
                  // if (!Index.ContainsKey(idx.idx)) { 
                  //   throw new IndexOutOfRangeException(string.Format("index {0} {1} not in uop", idx.idx,idx.name));
                  //  } 
                  //   Console.WriteLine("Y0 {0} {1:X}", i, idx);
                  Index[idx.idx] = e;
                } else {
                  Console.WriteLine("#582 no hash hit {0:X} {1:X}", i, hash);
                }

                IProfile lpe = new NoProfile();
                if (DoExport(uopFile)) {
                  lpe.LWrite("export 1");
                  //if (true) { 
                  //there seem to be atleast 2 versions
                  // first short is version 3 or 4
                  //second is length 8 for version 3, 0x85/0x86 for version 4
                  //in v3 the next 32bit word is changing, the last is nearly the same for all entries
                  //in v4 no clue what is in 
                  string name;
                  long curPos = br.BaseStream.Position;
                  try {
                    Directory.CreateDirectory("export_uop");
                    if (hashes.TryGetValue(hash, out HashEntry ix)) {
                      name = ix.name;
                    } else {
                      name = string.Format(format, uopPattern, hash, uopEntryExtension);
                    }

                    name = name.Replace("/", "_");
                    name = Path.Combine("export_uop", name);
                    name += "_header";
                    br.BaseStream.Seek(offset, SeekOrigin.Begin);
                    FileStream str = new FileStream(name, FileMode.Create, FileAccess.Write, FileShare.None);
                    byte[] inp = br.ReadBytes(headerLength);
                    str.Write(inp, 0, headerLength);
                    str.Close();
                    lpe.LWrite("header: {0} {1}", name,headerLength);
                    foreach (var bb in inp) lp.LWrite(" {0:X}", bb);
                    lpe.LWrite(".");
                  } catch (Exception ex) {
                    lpe.LWrite("oops reading header: {0} {1}", ex.Message,ex.StackTrace);
                  }
                  br.BaseStream.Seek(curPos, SeekOrigin.Begin);

                  lpe.LWrite("export 2");
                  curPos = br.BaseStream.Position;
                  try {
                    HashEntry ix;

                    Directory.CreateDirectory("export_uop");
                    if (hashes.TryGetValue(hash, out ix)) {
                      name = ix.name;
                    } else {
                      name = string.Format(format, uopPattern, hash, uopEntryExtension);
                    }

                    name = name.Replace("/", "_");
                    name = Path.Combine("export_uop", name);

                    br.BaseStream.Seek(e.lookup + e.headerLength, SeekOrigin.Begin);
                    //var src = new BinaryReader(br.BaseStream);

                    byte[] inp = br.ReadBytes(e.length);
                    byte[] outp;
                    int len = e.origlength;



                    lpe.LWrite("export {0} f: {1}", name, flag);
                    if (flag == 1) { //compressed
                      outp = new byte[e.origlength + 100];
                      ZlibNative.Decompress(outp, ref len, inp, e.length);
                      lpe.LWrite("decompress  {0} {1} act:{2}", e.origlength, e.length, len);
                    } else if (flag == 3) {
                      outp = new byte[e.origlength + 100];
                      ZlibNative.Decompress(outp, ref len, inp, e.length);
                      lpe.LWrite("decompress  {0} {1} act:{2}", e.origlength, e.length, len);
                      var str = new BinaryReader(new MemoryStream(outp));
                      Profile.Write(".");
                      var yyy = ClassicUO.Utility.BwtDecompress.Decompress(str);
                      lpe.LWrite("bwt  {0} ", yyy.Length);
                      outp = yyy;
                    } else {
                      outp = inp;
                      lpe.LWrite("export {3} {0} {1} act:{2}", e.origlength, e.length, len, name);
                    }
                    //if (len != 0) {
                    if (true) { 
                      FileStream str = new FileStream(name, FileMode.Create, FileAccess.Write, FileShare.None);
                      str.Write(outp, 0, len);
                      str.Close();
                    }
                  } catch(Exception ex) {
                    lpe.LWrite("oops reading data: {0} {1}", ex.Message,ex.StackTrace);
                  }
                  br.BaseStream.Seek(curPos, SeekOrigin.Begin);

                }

              }
              //Console.WriteLine("read block");
              lp.LWrite("next");
            }
            while (br.BaseStream.Seek(nextBlock, SeekOrigin.Begin) != 0);
          }

          //read extra here?
        }
        //Console.WriteLine("read index");
      } else if ((idxPath != "") && (MulPath != "") && (idxPath != null) && (MulPath != null)) {


        //Console.WriteLine("#688 mul idx {0} {1}", MulPath, idxPath);
        using (var index = new FileStream(idxPath, FileMode.Open, FileAccess.Read, FileShare.Read)) {
          using (var br = new BinaryReader(index)) {
            Stream = new FileStream(MulPath, FileMode.Open, FileAccess.Read, FileShare.Read);


            var count = (int)(index.Length / 12);
            if (count > length) {
              length = count;
              //Index = new Entry3D[length];

            }

            for (int i=0;i<length;i++) {
              Index.Add(i,new Entry3D());
              Index[i].lookup = -1;
              Index[i].length = -1;
              Index[i].origlength = 0;
              Index[i].extra = new byte[] { };
              Index[i].headerLength = 0;
              Index[i].flags = 0;
            }
            //Console.WriteLine("#709 mul idx 100 {0} {1}", count, length);

            for (int i = 0; i < count; i++) {
              Index[i] = new Entry3D();
              Index[i].lookup = br.ReadInt32();
              Index[i].length = br.ReadInt32();
              Index[i].origlength = Index[i].length;
              Index[i].extra = br.ReadBytes(4);
              Index[i].headerLength = 0;
              Index[i].flags = 0;
              //Console.WriteLine("#720 mul {0} {1}  {2:X} {3:X} {4:X} {5:X}", Index[i].lookup, Index[i].length,
              // Index[i].extra[0], Index[i].extra[1], Index[i].extra[2], Index[i].extra[3]);
            }
            IdxLength = index.Length;



            //Console.WriteLine("#724 mul idx 300");
          }
        }
        IProfile lp = new NoProfile();
        if (DoExport(MulPath)) {
          lp.LWrite("export 1");
          //if (true) { 
          //there seem to be atleast 2 versions
          // first short is version 3 or 4
          //second is length 8 for version 3, 0x85/0x86 for version 4
          //in v3 the next 32bit word is changing, the last is nearly the same for all entries
          //in v4 no clue what is in 
          string name;
          //long curPos = br.BaseStream.Position;
          try {
            Directory.CreateDirectory("export_mul");
            name = Path.GetFileNameWithoutExtension(MulPath);
            name = Path.Combine("export_mul", name);

            // FileStream str = new FileStream(name, FileMode.Create, FileAccess.Write, FileShare.None);
            for (int i = 0; i < length; i++) {
              var e = Index[i];
              string fname = "";
              FileStream str = null;
              fname = string.Format("{0}_{1}_xtra.bin", name, i);
              str = new FileStream(fname, FileMode.Create, FileAccess.Write, FileShare.None);
              str.Write(e.extra, 0, e.extra.Length);
              str.Close();

              int ofs = 0;
              if (e.lookup < 0) continue;
              Stream.Seek(e.lookup, SeekOrigin.Begin);
              if (e.headerLength > 0) {
                fname = string.Format("{0}_{1}_head.bin", name, i);
                str = new FileStream(fname, FileMode.Create, FileAccess.Write, FileShare.None);
                var header = new Byte[e.headerLength];
                Stream.Read(header, 0, e.headerLength);
                str.Write(header, 0, e.headerLength);
                str.Close();
                ofs = e.headerLength;
              }
              if (e.length > 0) {
                fname = string.Format("{0}_{1}_data.bin", name, i);
                str = new FileStream(fname, FileMode.Create, FileAccess.Write, FileShare.None);
                var header = new Byte[e.length];
                Stream.Read(header, 0, e.length);
                str.Write(header, 0, e.length);
                str.Close();
              }
            }
          } catch(Exception e) {
            Console.WriteLine("mul export {0}",e);
          }
        }
      } else {
        if (Stream == null) Console.WriteLine("failed to find client data");
        Stream = null;
        return;
      }
      if (Stream == null) Console.WriteLine("failed to open client data");
      Entry5D[] patches = Verdata.Patches;

      if (file > -1) {
        for (int i = 0; i < patches.Length; ++i) {
          Entry5D patch = patches[i];

          if (patch.file == file && patch.index >= 0 && patch.index < length) {
            Index[patch.index].lookup = patch.lookup;
            Index[patch.index].length = patch.length | (1 << 31);
            Index[patch.index].extra = patch.extra;
            Index[patch.index].flags = 0;
          }
        }
      }
    }

    public FileIndex(string idxFile, string mulFile, int patchidx) {
      string idxPath = idxFile;
      MulPath = mulFile;



      if ((idxPath != null) && (MulPath != null)) {
        using (var index = new FileStream(idxPath, FileMode.Open, FileAccess.Read, FileShare.Read)) {
          using (var br = new BinaryReader(index)) {
            Stream = new FileStream(MulPath, FileMode.Open, FileAccess.Read, FileShare.Read);

            var count = (int)(index.Length / 12);
            Index = new Dictionary<int, Entry3D>();
            for (int i = 0; i < count; i++) {
              Index[i] = new Entry3D();
              Index[i].lookup = br.ReadInt32();
              Index[i].length = br.ReadInt32();
              Index[i].origlength = Index[i].length;
              Index[i].extra = br.ReadBytes(4);
              Index[i].flags = 0;
            }
            IdxLength = index.Length;
            //GCHandle gc = GCHandle.Alloc(Index, GCHandleType.Pinned);
            //var buffer = new byte[index.Length];
            //index.Read(buffer, 0, (int)index.Length);
            //Marshal.Copy(buffer, 0, gc.AddrOfPinnedObject(), (int)index.Length);
            //gc.Free();
          }
        }
      } else {
        Stream = null;
        Index = new Dictionary<int, Entry3D>();
        //Marshal.Copy(buffer, 0, gc.AddrOfPinnedObject(), (int)index.Length);
        //gc.Free();
      }


      Entry5D[] patches = Verdata.Patches;

      if (patchidx > -1) {
        for (int i = 0; i < patches.Length; ++i) {
          Entry5D patch = patches[i];

          if (patch.file == patchidx && patch.index >= 0 && patch.index < Index.Count) {
            Index[patch.index].lookup = patch.lookup;
            Index[patch.index].length = patch.length | (1 << 31);
            Index[patch.index].extra = patch.extra;
          }
        }
      }
    }

    //for map mul create an index
    public FileIndex(string mulFile, long length, int size) {
      //Index = new Entry3D[(int)Math.Ceiling((double)length / size)];
      Index = new Dictionary<int, Entry3D>();
      MulPath = mulFile;


      long position = 0;
      IdxLength = (int)Math.Ceiling((double)length / size);

      int i = 0;
      while (true) {
        Entry3D e = new Entry3D();
        e.length = size;
        e.lookup = position;
        e.headerLength = 0;
        e.extra = new byte[] { };
        e.flags = 0;
        e.origlength = 0;

        if (position + size > length) {
          e.length = (int)(length - position);
          break;
        }
        Index[i] = e;
        position += size;
        i++;
      }
      if (File.Exists(MulPath)) Stream = new FileStream(MulPath, FileMode.Open, FileAccess.Read, FileShare.Read);
      else Stream = null;

      //mapdif?
    }

    //for map mul/uop
    public void Seek(long offset) {
      long pos = 0;
      foreach (var k in Index) {
        var npos = pos + k.Value.length;
        if (offset < npos) {
          var x = offset - pos;
          Stream.Seek(k.Value.lookup + x+k.Value.headerLength, SeekOrigin.Begin);
          return;
        }
        pos = npos;
      }
    }

    public void Dispose() {
      if (Stream != null) Stream.Close();
      Stream = null;
      Index = null;

    }

    /// <summary>
    /// Method for calculating entry hash by it's name.
    /// Taken from Mythic.Package.dll
    /// </summary>
    /// <param name="s"></param>
    /// <returns></returns>
    public static ulong HashFileName(string s) {
      uint eax, ecx, edx, ebx, esi, edi;

      eax = ecx = edx = ebx = esi = edi = 0;
      ebx = edi = esi = (uint)s.Length + 0xDEADBEEF;

      int i = 0;

      for (i = 0; i + 12 < s.Length; i += 12) {
        edi = (uint)((s[i + 7] << 24) | (s[i + 6] << 16) | (s[i + 5] << 8) | s[i + 4]) + edi;
        esi = (uint)((s[i + 11] << 24) | (s[i + 10] << 16) | (s[i + 9] << 8) | s[i + 8]) + esi;
        edx = (uint)((s[i + 3] << 24) | (s[i + 2] << 16) | (s[i + 1] << 8) | s[i]) - esi;

        edx = (edx + ebx) ^ (esi >> 28) ^ (esi << 4);
        esi += edi;
        edi = (edi - edx) ^ (edx >> 26) ^ (edx << 6);
        edx += esi;
        esi = (esi - edi) ^ (edi >> 24) ^ (edi << 8);
        edi += edx;
        ebx = (edx - esi) ^ (esi >> 16) ^ (esi << 16);
        esi += edi;
        edi = (edi - ebx) ^ (ebx >> 13) ^ (ebx << 19);
        ebx += esi;
        esi = (esi - edi) ^ (edi >> 28) ^ (edi << 4);
        edi += ebx;
      }

      if (s.Length - i > 0) {
        switch (s.Length - i) {
        case 12:
          esi += (uint)s[i + 11] << 24;
          goto case 11;
        case 11:
          esi += (uint)s[i + 10] << 16;
          goto case 10;
        case 10:
          esi += (uint)s[i + 9] << 8;
          goto case 9;
        case 9:
          esi += (uint)s[i + 8];
          goto case 8;
        case 8:
          edi += (uint)s[i + 7] << 24;
          goto case 7;
        case 7:
          edi += (uint)s[i + 6] << 16;
          goto case 6;
        case 6:
          edi += (uint)s[i + 5] << 8;
          goto case 5;
        case 5:
          edi += (uint)s[i + 4];
          goto case 4;
        case 4:
          ebx += (uint)s[i + 3] << 24;
          goto case 3;
        case 3:
          ebx += (uint)s[i + 2] << 16;
          goto case 2;
        case 2:
          ebx += (uint)s[i + 1] << 8;
          goto case 1;
        case 1:
          ebx += (uint)s[i];
          break;
        }

        esi = (esi ^ edi) - ((edi >> 18) ^ (edi << 14));
        ecx = (esi ^ ebx) - ((esi >> 21) ^ (esi << 11));
        edi = (edi ^ ecx) - ((ecx >> 7) ^ (ecx << 25));
        esi = (esi ^ edi) - ((edi >> 16) ^ (edi << 16));
        edx = (esi ^ ecx) - ((esi >> 28) ^ (esi << 4));
        edi = (edi ^ edx) - ((edx >> 18) ^ (edx << 14));
        eax = (esi ^ edi) - ((edi >> 8) ^ (edi << 24));

        return ((ulong)edi << 32) | eax;
      }

      return ((ulong)esi << 32) | eax;
    }
  }



  //[StructLayout(LayoutKind.Sequential, Pack = 1)]
  public class Entry3D {
    public long lookup;
    public int length;
    public int origlength;
    public byte[] extra;
    public short flags;
    internal int headerLength;
  }
}
