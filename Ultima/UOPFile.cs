using System;
using System.Collections.Generic;
using System.IO;

namespace Ultima {
  internal class UOPFile {
    List<UOPData> data = new List<UOPData>();
    private bool compress;
    int version;
    bool fulltables = true; //assumed by Mythic
    bool mapheader = true;  //assumed by runuo (including some data in the map header)
    private int tableSize = 0x3E8; //1000

    public UOPFile(int ver, bool comp) {
      version = ver;
      compress = comp;
    }

    public long FirstTable { get; set; } = 0x200;
    public int TableSize { get => tableSize; set => tableSize = value; }

    public void Add(string str, MemoryStream header, MemoryStream data) {
      UOPData ud = new UOPData();
      ud.name = str;
      ud.OSize = (uint)data.Length;
      var xx = data.ToArray();
      //Console.WriteLine("xx1 {0:X} {1:X} {2:X} {3:x}", xx[0], xx[1], xx[2], xx[3]);
      if (compress) {
        data.Seek(0, SeekOrigin.Begin);
        
        var res = ZlibNative.Compress(data);
        ud.data = res.ToArray();
        ud.CMethod = 1; //
      } else {
        ud.data = data.ToArray();
        ud.CMethod = 0;
      }
      xx = ud.data;
     //Console.WriteLine("xx2 {0:X} {1:X} {2:X} {3:x}", xx[0], xx[1], xx[2], xx[3]);
      if (header != null) ud.header = header.ToArray(); else ud.header = new byte[0];
      this.data.Add(ud);
    }
    public void AddRaw(string str, MemoryStream header, MemoryStream data, uint osize,short cmethod) {
      UOPData ud = new UOPData();
      ud.name = str;
      ud.OSize = osize;
      ud.data = data.ToArray();
      ud.CMethod = cmethod;
      if (header != null) ud.header = header.ToArray(); else ud.header = new byte[0];
      this.data.Add(ud);
    }
      public void Save(string f) {

      // Sanity, in case firstTable is customized by you!
      if (FirstTable < 0x28)
        throw new Exception("At least 0x28 bytes are needed for the header.");

      Console.WriteLine("uop: {0}", f);
      using (BinaryWriter writer = new BinaryWriter(new FileStream(f, FileMode.Create, FileAccess.Write, FileShare.None))) {
        // File header
        writer.Write(0x50594D); // MYP
        writer.Write(version); // version
        writer.Write(0xFD23EC43); // format timestamp?
        writer.Write(FirstTable); // first table
        writer.Write(TableSize); // table size
        writer.Write(data.Count); // file count
        writer.Write(1); // modified count?
        writer.Write(1); // ?
        writer.Write(0); // ?

        // Padding
        for (int i = 0x28; i < FirstTable; ++i) writer.Write((byte)0);

        int tableCount = (int)Math.Ceiling((double)data.Count / TableSize);
        //so we are at "firstTable"
        //we are going to do 
        //(entries ==34) * idxEntries.Count + (table header==12) tableCount


        //string hashFormat = GetHashFormat(type, typeIndex, out maxId);
        byte bb = 0;
        //to be filled later
        if (fulltables) for (int i = 0; i < 34 * TableSize * tableCount + 12 * tableCount; i++) writer.Write(bb);
        else for (int i = 0; i < 34 * data.Count + 12 * tableCount; i++) writer.Write(bb);

        Console.WriteLine("data blocks {0} @ {1}", data.Count, writer.BaseStream.Position);
        for (int j = 0; j < data.Count; j++) {
          UOPData ud = data[j];
          writer.Flush();
          ud.Offset = writer.BaseStream.Position;
          ud.Identifier = LegacyMULConverter.HashLittle2(ud.name);

          ud.Hash = LegacyMULConverter.HashAdler32(ud.data);
          writer.Write(ud.header);
          writer.Write(ud.data);
        }

        writer.BaseStream.Seek(FirstTable, SeekOrigin.Begin); //back to tables
        //int idx = 0;
        for (int i = 0; i < tableCount; ++i) {
          writer.Flush();
          long thisTable = writer.BaseStream.Position;

          int idxStart = i * TableSize;
          int idxEnd = (i + 1) * TableSize;
          if (idxEnd > data.Count) idxEnd = data.Count;

          int num = idxEnd - idxStart;
          long tableNxt = 0;
          if (i + 1 != tableCount) {
            tableNxt = 12 + 34 * num + thisTable;
          }

          if (fulltables)
            writer.Write(TableSize); //4 int
          else
            writer.Write(num); //4 int
          writer.Write(tableNxt); //8 next table

          for (int j = 0; j < num; j++) {
            UOPData ud = data[idxStart + j];
            Console.WriteLine("offset {0} {1} {2}", j, ud.Offset, ud.CSize);
            writer.Write(ud.Offset); //8
            writer.Write(ud.header.Length); //4
            writer.Write(ud.CSize); //4 compressed size
            writer.Write(ud.OSize); //4 decompressed size
            writer.Write(ud.Identifier); //8
            writer.Write(ud.Hash); //4
            writer.Write(ud.CMethod); //2 compression method, none
          }
          if (fulltables) for (int j = num; j < TableSize; j++) {
              writer.Write((ulong)0); //8
              writer.Write((uint)0);
              writer.Write((uint)0);
              writer.Write((uint)0);
              writer.Write((ulong)0); //8
              writer.Write((uint)0);
              writer.Write((ushort)0);
            }
        }
        writer.Close();
        Console.WriteLine("uop: done");
      }
    }

    internal void Copy(FileIndex fileIndex, int index, string entryName) {
      MemoryStream xx = new MemoryStream();
      var str = fileIndex.SeekRaw(index, out int GetAnimLength, out byte[] extra, out bool patched);
      if (str==null) {
        Console.WriteLine("UOP copy failed {0}", entryName);
        return;
      }
      var fl = fileIndex.Index[index].flags;
      int ll = fileIndex.Index[index].origlength;
      int llc = fileIndex.Index[index].length;
      while (llc > 0) {
        byte[] buf = new byte[4096];
        int len = llc > 4096 ? 4096 : llc;
        str.Read(buf, 0, len);
        xx.Write(buf, 0, len);
        llc -= len;
      }
      var xxx = new MemoryStream(extra);
      AddRaw(entryName, xxx, xx, (uint)ll, fl);
    }
  }

  internal class UOPData {
    internal byte[] data = new byte[0];
    internal uint Hash;
    internal string name;
    internal byte[] header = new byte[0];

    internal uint OSize;
    internal short CMethod;
    public long Offset { get; internal set; }
    public ulong Identifier { get; internal set; }
    internal uint CSize { get => (uint)data.Length; }
    internal uint HSize { get => (uint)header.Length; }
  }
}