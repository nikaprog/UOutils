#region References
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
#endregion

namespace Ultima {
    public sealed class TileMatrix
    {
		private readonly HuedTile[][][][][] m_StaticTiles;
		private readonly Tile[][][] m_LandTiles;
        private bool[][] m_RemovedStaticBlock;
        private List<StaticTile>[][] m_StaticTiles_ToAdd;

        public static Tile[] InvalidLandBlock { get; private set; }
        public static HuedTile[][][] EmptyStaticBlock { get; private set; }

        //private FileStream m_Map;
        //private BinaryReader m_UOPReader;
        //private FileStream m_Statics;
        //private Entry3D[] m_StaticIndex;

		//public Entry3D[] StaticIndex
		//{
		//	get
		//	{
		//		if (!StaticIndexInit)
		//		{
		//			InitStatics();
		//		}
		//		return m_StaticIndex;
		//	}
		//}

        public bool StaticIndexInit;

        public TileMatrixPatch Patch { get; private set; }

        public int BlockWidth { get; private set; }

        public int BlockHeight { get; private set; }

        public int Width { get; private set; }

        public int Height { get; private set; }

		//private readonly string mapPath;
		//private readonly string indexPath;
		//private readonly string staticsPath;

        FileIndex mapIndex;
        FileIndex staIndex;

       

        public static TileMatrix Open(int width,int height) {
            return new TileMatrix(width, height, -1, null, null, null, null);
        }

        public static TileMatrix Open(int fileIndex, int mapID, int width, int height, string path) {
            string mapmul = Files.GetUOPPath(string.Format("map{0}LegacyMUL.uop", fileIndex),string.Format("map{0}.mul", fileIndex),path);
            string staidx = Files.GetFilePath(string.Format("staidx{0}.mul", fileIndex),path);
            string stamul = Files.GetFilePath(string.Format("statics{0}.mul", fileIndex), path);
    //        Console.WriteLine("open {0},{1},{2}.",mapmul,staidx,stamul);
            return new TileMatrix(width, height, mapID, staidx, mapmul, stamul,path);
        }

        public static TileMatrix Open(int width, int height, int id,string staidx, string mapmul, string stamul) {
            return new TileMatrix(width, height, id, staidx, mapmul, stamul,null);
        }

        HuedTile[][][] AllocEmpty() {
            var r = new HuedTile[8][][];
            for (int i = 0; i < 8; ++i) {
                r[i] = new HuedTile[8][];
                for (int j = 0; j < 8; ++j) r[i][j] = new HuedTile[0];
            }
            return r;
        }


        private TileMatrix( int width, int height,int id,string staidx,string mapmul,string stamul,string path) {
            Width = width;
            Height = height;
            BlockWidth = width >> 3;
            BlockHeight = height >> 3;

 //           Console.WriteLine("TM {0} {1} {2}", mapmul, stamul, path);

  

            EmptyStaticBlock = AllocEmpty();

            InvalidLandBlock = new Tile[196];

            m_LandTiles = new Tile[BlockWidth][][];
            m_StaticTiles = new HuedTile[BlockWidth][][][][];
            //Console.WriteLine("D");

            Patch = new TileMatrixPatch(this, id, path);
            if (String.IsNullOrEmpty(mapmul) &&String.IsNullOrEmpty(stamul)) {
                return;
            }

            if (mapmul.EndsWith(".uop")) {
              //  Console.WriteLine("B");
              IsUOPFormat = true;
              mapIndex = new FileIndex(null, null, mapmul, 100, -1, ".dat", -1);
            } else {
                // Console.WriteLine("C");
                if (File.Exists(mapmul)) {
                    var tmp = new FileStream(mapmul, FileMode.Open, FileAccess.Read, FileShare.Read);
                    mapIndex = new FileIndex(mapmul, tmp.Length, 0xc4000);
                } else {
                    mapIndex = new FileIndex("",0, 0xc4000);
                }
            }
            staIndex = new FileIndex(staidx, stamul, -1);


//            Console.WriteLine("tilematrix: {0}, {1}, {2}.",mapmul, staidx, stamul);

        }



      

        public void SetStaticBlock(int blockx, int y, HuedTile[][][] value)
        {
            if (blockx < 0 || y < 0 || blockx >= BlockWidth || y >= BlockHeight)
			{
                Console.WriteLine("set block out of bounds {0}x{1}", blockx, y);
                return;
			}

            if (m_StaticTiles[blockx] == null)
			{
                m_StaticTiles[blockx] = new HuedTile[BlockHeight][][][];
			}

            m_StaticTiles[blockx][y] = value;
        }



    
        //blockx blocky
        public HuedTile[][][] GetStaticBlock(int x, int y, bool patch=true)
        {
            if (x < 0 || y < 0 || x >= BlockWidth || y >= BlockHeight)
			{
                return EmptyStaticBlock;
			}

            if (m_StaticTiles[x] == null)
			{
                m_StaticTiles[x] = new HuedTile[BlockHeight][][][];
			}

            HuedTile[][][] tiles = m_StaticTiles[x][y];

            if (tiles == null)
			{
                tiles = m_StaticTiles[x][y] = ReadStaticBlock(x, y);
			}

            if ((Map.UseDiff) && (patch)) {
                if (Patch.StaticBlocksCount > 0) {
                    if (Patch.StaticBlocks[x] != null) {
                        if (Patch.StaticBlocks[x][y] != null) {
                            tiles = Patch.StaticBlocks[x][y];
                        }
                    }
                }
            }
            return tiles;
        }

        public HuedTile[] GetStaticTiles(int x, int y, bool patch=true)
        {
            return GetStaticBlock(x >> 3, y >> 3, patch)[x & 0x7][y & 0x7];
        }

        public void SetStaticTiles(int x, int y, bool patch, HuedTile[] tiles) {
          // Console.WriteLine("A {0}", tiles.Length);
            var v = new List<HuedTile>();
         // Console.WriteLine("B {0}", v.Count);
            var s = GetStaticBlock(x >> 3, y >> 3, patch);
            if (s == EmptyStaticBlock) {
       //         Console.WriteLine("E {0} {1}",x,y);
                s = AllocEmpty();
                SetStaticBlock(x>>3, y>>3, s);
            }
            s[x & 0x7][y & 0x7] = v.ToArray();
            foreach (var t in tiles) {
                AddStaticTile(x, y,patch, t);
            }
            //  Console.WriteLine("C {0}", s[x & 0x7][y & 0x7].Length);
            //   Console.WriteLine("D {0}", NumStatics());
        }

        private void AddStaticTile(int x, int y,bool patch, HuedTile t) {
            var s=GetStaticBlock(x >> 3, y >> 3, patch);
            var v = new List<HuedTile>(s[x&0x7][y&0x7]);
            int i = 0;
            while (true) {
                if (i+1 >= v.Count) {
                    v.Add(t);
                    break;
                }
                if (t.Z >= v[i].Z) {
                    i++;
                    continue;
                }
                v.Insert(i, t);
                break;
            }
            s[x & 0x7][y & 0x7] = v.ToArray();
        }

        public void SetLandBlock(int x, int y, Tile[] value)
        {
            if (x < 0 || y < 0 || x >= BlockWidth || y >= BlockHeight)
			{
                return;
			}

            if (m_LandTiles[x] == null)
			{
                m_LandTiles[x] = new Tile[BlockHeight][];
			}

            m_LandTiles[x][y] = value;
        }

        public Tile[] GetLandBlock(int x, int y)
        {
            return GetLandBlock(x, y, true);
        }

        public Tile[] GetLandBlock(int x, int y, bool patch)
        {
            if (x < 0 || y < 0 || x >= BlockWidth || y >= BlockHeight )
			{
                return InvalidLandBlock;
			}

            if (m_LandTiles[x] == null)
			{
                m_LandTiles[x] = new Tile[BlockHeight][];
			}

            Tile[] tiles = m_LandTiles[x][y];

            if (tiles == null)
			{
                tiles = m_LandTiles[x][y] = ReadLandBlock(x, y);
			}

            if ((Map.UseDiff) && (patch))
            {
                if (Patch.LandBlocksCount > 0)
                {
                    if (Patch.LandBlocks[x] != null)
                    {
                        if (Patch.LandBlocks[x][y] != null)
						{
                            tiles = Patch.LandBlocks[x][y];
                    }
                }
            }
			}
            return tiles;
        }

        public Tile GetLandTile(int x, int y, bool patch)
        {
            if (x < 0) return new Tile();
            if (y < 0) return new Tile();
            return GetLandBlock(x >> 3, y >> 3, patch)[((y & 0x7) << 3) + (x & 0x7)];
        }

        public Tile GetLandTile(int x, int y)
        {
            return GetLandBlock(x >> 3, y >> 3)[((y & 0x7) << 3) + (x & 0x7)];
        }

        public void SetLandTile(int x, int y, Tile t) {
          //  Console.WriteLine("{0}x{1}x{2} id={3:X} ", x, y, t.Z, t.ID);
            GetLandBlock(x >> 3, y >> 3)[((y & 0x7) << 3) + (x & 0x7)] = t;
        }


        private static HuedTileList[][] m_Lists;
        private static byte[] m_Buffer;

        private unsafe HuedTile[][][] ReadStaticBlock(int x, int y)
        {
            try
            {
//                Console.WriteLine("read static {0} {1}", x, y);

                if (staIndex == null)
				{
//                    Console.WriteLine("no statics 1");
                    return EmptyStaticBlock;
				}
                int idx = (x * BlockHeight) + y;

        Stream str = staIndex.Seek(idx, out int length, out byte[] extra, out bool patched);

        //long lookup = staIndex.Index[idx].lookup;

        //Console.WriteLine("o:{0:X5} s:{1:X5}", lookup, length);
        if ( length <= 0)
				{
//                    Console.WriteLine("no statics 2");
                    return AllocEmpty();
                }

                {
                    int count = length / 7;

                   

                    if (m_Buffer == null || m_Buffer.Length < length)
					{
                        m_Buffer = new byte[length];
					}

                    GCHandle gc = GCHandle.Alloc(m_Buffer, GCHandleType.Pinned);
                    try
                    {
                        str.Read(m_Buffer, 0, length);

                        if (m_Lists == null) {
                            m_Lists = new HuedTileList[8][];

                            for (int i = 0; i < 8; ++i) {
                                m_Lists[i] = new HuedTileList[8];

                                for (int j = 0; j < 8; ++j) {
                                    m_Lists[i][j] = new HuedTileList();
                                }
                            }
                        }

                        HuedTileList[][] lists = m_Lists;

                        for (int i = 0; i < count; ++i)
                        {
							var ptr = new IntPtr((long)gc.AddrOfPinnedObject() + i * sizeof(StaticTile));
							var cur = (StaticTile)Marshal.PtrToStructure(ptr, typeof(StaticTile));
                            lists[cur.m_X & 0x7][cur.m_Y & 0x7].Add(Art.GetLegalItemID(cur.m_ID), cur.m_Hue, cur.m_Z);
//                            Console.WriteLine("{0:X2}x{1:X2}x{2:X2} {3:X4} {4:X4} ",cur.m_X,cur.m_Y,cur.m_Z,cur.m_ID,cur.m_Hue);
                        }

                        var tiles = AllocEmpty();

                        for (int i = 0; i < 8; ++i) {
                            for (int j = 0; j < 8; ++j) {
                                tiles[i][j] = lists[i][j].ToArray();
                            }
                        }

                        return tiles;
                    }
                    finally
                    {
                        gc.Free();
                    }
                }
            }
            finally
            {
                //if (m_Statics != null)
                //    m_Statics.Close();
            }
        }


        internal void SaveLand(string fname) {
            using (var fh = new FileStream(fname, FileMode.Create, FileAccess.Write, FileShare.Write)) {
                var buf = new byte[192];
                var head = new byte[4];
                BinaryWriter bw = new BinaryWriter(fh);
                for (int x = 0; x < BlockWidth; x++) for (int y = 0; y < BlockHeight; y++) {

                        head[0] = (byte)x;
                        head[1] = (byte)y;
                        var tiles = GetLandBlock(x, y);
                        GCHandle gc = GCHandle.Alloc(tiles, GCHandleType.Pinned);
                        try {
                            Marshal.Copy(gc.AddrOfPinnedObject(), buf, 0, 192);

                        } finally {
                            gc.Free();
                        }
                        bw.Write((x<<16)+y); //some programs think this indicates the order
                        //fh.Write(head, 0, 4);
                        fh.Write(buf, 0, 192);
                    }
            }
        }
        public void SaveStatics(string fidx, string fmul, bool patch) {
            int blockx = Width >> 3;
            int blocky = Height >> 3;

           // xxxxxxxx does not take pending stuff into account? check defrag thing

            using (
                FileStream fsidx = new FileStream(fidx, FileMode.Create, FileAccess.Write, FileShare.Write),
                              fsmul = new FileStream(fmul, FileMode.Create, FileAccess.Write, FileShare.Write)) {
                using (BinaryWriter binidx = new BinaryWriter(fsidx), binmul = new BinaryWriter(fsmul)) {
                    for (int x = 0; x < blockx; ++x) {
                        for (int y = 0; y < blocky; ++y) {
                            long start = fsmul.Position;
                            binidx.Write((int)fsmul.Position);

                            for (int i = 0; i < 8; i++) {
                                for (int j = 0; j < 8; j++) {
                                    var a = GetStaticTiles(x * 8 + i, y * 8 + j, patch);
                                    for (int k = 0; k < a.Length; k++) {
                                        binmul.Write(a[k].ID);
                                        binmul.Write((byte)i);
                                        binmul.Write((byte)j);
                                        binmul.Write((byte)a[k].Z);
                                        binmul.Write((short)a[k].Hue);
                                    }
                                }
                            }
                            binidx.Write((int)(fsmul.Position - start));
                            binidx.Write((int)0);

                        }
                    }
                }
            }
        }

        public int NumStatics() {
            int n = 0;
            int blockx = Width >> 3;
            int blocky = Height >> 3;
            for (int x = 0; x < blockx; ++x) {
                for (int y = 0; y < blocky; ++y) {
                   

                    for (int i = 0; i < 8; i++) {
                        for (int j = 0; j < 8; j++) {
                            var a = GetStaticTiles(x * 8 + i, y * 8 + j, false);
                            n += a.Length;
                        }
                    }


                }
            }
            return n;
        }
        /* UOP map files support code, written by Wyatt (c) www.ruosi.org
         * It's not possible if some entry has unknown hash. Throwed exception
         * means that EA changed maps UOPs again.
         */

        #region UOP
        public bool IsUOPFormat { get; set; }
        public bool IsUOPAlreadyRead { get; set; }

        private struct UOPFile
        {
			public readonly long Offset;
			public readonly int Length;

            public UOPFile(long offset, int length)
            {
                Offset = offset;
                Length = length;
            }
        }

        //private UOPFile[] UOPFiles { get; set; }
        //private long UOPLength { get { return m_Map.Length; } }
        /*
        private void ReadUOPFiles(string pattern)
        {
            m_UOPReader = new BinaryReader(m_Map);

            m_UOPReader.BaseStream.Seek(0, SeekOrigin.Begin);

            if (m_UOPReader.ReadInt32() != 0x50594D)
			{
                throw new ArgumentException("Bad UOP file.");
			}

            m_UOPReader.ReadInt64(); // version + signature
            long nextBlock = m_UOPReader.ReadInt64();
            m_UOPReader.ReadInt32(); // block capacity
            int count = m_UOPReader.ReadInt32();

            UOPFiles = new UOPFile[count];

			var hashes = new Dictionary<ulong, int>();

            for (int i = 0; i < count; i++)
            {
                string file = string.Format("build/{0}/{1:D8}.dat", pattern, i);
                ulong hash = FileIndex.HashFileName(file);

                if (!hashes.ContainsKey(hash))
				{
                    hashes.Add(hash, i);
            }
			}

            m_UOPReader.BaseStream.Seek(nextBlock, SeekOrigin.Begin);

            do
            {
                int filesCount = m_UOPReader.ReadInt32();
                nextBlock = m_UOPReader.ReadInt64();

                for (int i = 0; i < filesCount; i++)
                {
                    long offset = m_UOPReader.ReadInt64();
                    int headerLength = m_UOPReader.ReadInt32();
                    int compressedLength = m_UOPReader.ReadInt32();
                    int decompressedLength = m_UOPReader.ReadInt32();
                    ulong hash = m_UOPReader.ReadUInt64();
                    m_UOPReader.ReadUInt32(); // Adler32
                    short flag = m_UOPReader.ReadInt16();

                    int length = flag == 1 ? compressedLength : decompressedLength;

                    if (offset == 0)
					{
                        continue;
					}

                    int idx;
                    if (hashes.TryGetValue(hash, out idx))
                    {
                        if (idx < 0 || idx > UOPFiles.Length)
						{
                            throw new IndexOutOfRangeException("hashes dictionary and files collection have different count of entries!");
						}

                        UOPFiles[idx] = new UOPFile(offset + headerLength, length);
                    }
                    else
                    {
						throw new ArgumentException(
							string.Format("File with hash 0x{0:X8} was not found in hashes dictionary! EA Mythic changed UOP format!", hash));
                    }
                }
            }
            while (m_UOPReader.BaseStream.Seek(nextBlock, SeekOrigin.Begin) != 0);
        }
        */
        /*
        private long CalculateOffsetFromUOP(long offset)
        {
            long pos = 0;

            foreach (UOPFile t in UOPFiles)
            {
                long currPos = pos + t.Length;

                if (offset < currPos)
				{
                    return t.Offset + (offset - pos);
				}

                pos = currPos;
            }

            return UOPLength;
        }*/
        #endregion

        private unsafe Tile[] ReadLandBlock(int x, int y)
        {

          //  Console.WriteLine("a");
            var tiles = new Tile[64];
          //  Console.WriteLine("b");
            if (mapIndex != null)
            {
            //    Console.WriteLine("c");
                long offset = ((x * BlockHeight) + y) * 196 + 4;
            //    Console.WriteLine("d");
                mapIndex.Seek(offset);
            //    Console.WriteLine("e");


                GCHandle gc = GCHandle.Alloc(tiles, GCHandleType.Pinned);
             //   Console.WriteLine("f");
                try {
               //     Console.WriteLine("g");
                    if (m_Buffer == null || m_Buffer.Length < 192)
					{
                        m_Buffer = new byte[192];
					}
              //      Console.WriteLine("h");
                    var a = mapIndex.Stream;
              //      Console.WriteLine("k {0}",a.Length);

                    mapIndex.Stream.Read(m_Buffer, 0, 192);
              //      Console.WriteLine("i");

                    Marshal.Copy(m_Buffer, 0, gc.AddrOfPinnedObject(), 192);
              //      Console.WriteLine("j");
                } finally
                {
                    gc.Free();
                }
                //m_Map.Close();
            }
            //Console.WriteLine("k");

            return tiles;
        }

        public void RemoveStaticBlock(int blockx, int blocky)
        {
            if (m_RemovedStaticBlock == null)
			{
                m_RemovedStaticBlock = new bool[BlockWidth][];
			}
            if (m_RemovedStaticBlock[blockx] == null)
			{
                m_RemovedStaticBlock[blockx] = new bool[BlockHeight];
			}
            m_RemovedStaticBlock[blockx][blocky] = true;
            if (m_StaticTiles[blockx] == null)
			{
                m_StaticTiles[blockx] = new HuedTile[BlockHeight][][][];
			}
            m_StaticTiles[blockx][blocky] = AllocEmpty();
        }

        public bool IsStaticBlockRemoved(int blockx, int blocky)
        {
            if (m_RemovedStaticBlock == null)
			{
                return false;
			}
            if (m_RemovedStaticBlock[blockx] == null)
			{
                return false;
			}
            return m_RemovedStaticBlock[blockx][blocky];
        }

        public bool PendingStatic(int blockx, int blocky)
        {
            if (m_StaticTiles_ToAdd == null)
			{
                return false;
			}
            if (m_StaticTiles_ToAdd[blocky] == null)
			{
                return false;
			}
            if (m_StaticTiles_ToAdd[blocky][blockx] == null)
			{
                return false;
			}
            return true;
        }

        public void AddPendingStatic(int blockx, int blocky, StaticTile toadd)
        {
            if (m_StaticTiles_ToAdd == null)
			{
                m_StaticTiles_ToAdd = new List<StaticTile>[BlockHeight][];
			}
            if (m_StaticTiles_ToAdd[blocky] == null)
			{
                m_StaticTiles_ToAdd[blocky] = new List<StaticTile>[BlockWidth];
			}
            if (m_StaticTiles_ToAdd[blocky][blockx] == null)
			{
                m_StaticTiles_ToAdd[blocky][blockx] = new List<StaticTile>();
			}
            m_StaticTiles_ToAdd[blocky][blockx].Add(toadd);
        }

        public StaticTile[] GetPendingStatics(int blockx, int blocky)
        {
            if (m_StaticTiles_ToAdd == null)
			{
                return null;
			}
            if (m_StaticTiles_ToAdd[blocky] == null)
			{
                return null;
			}
            if (m_StaticTiles_ToAdd[blocky][blockx] == null)
			{
                return null;
			}

            return m_StaticTiles_ToAdd[blocky][blockx].ToArray();
        }

        public void Dispose()
        {
            if (mapIndex!=null) mapIndex.Dispose();
            if (staIndex != null) staIndex.Dispose();
            mapIndex = null;
            staIndex = null;
           
    }
	}

	[StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct StaticTile
    {
        public ushort m_ID;
        public byte m_X;
        public byte m_Y;
        public sbyte m_Z;
        public short m_Hue;
    }

	[StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct HuedTile
    {
        internal sbyte m_Z;
        internal ushort m_ID;
        internal int m_Hue;

        public ushort ID { get { return m_ID; } set { m_ID = value; } }
        public int Hue { get { return m_Hue; } set { m_Hue = value; } }
        public int Z { get { return m_Z; } set { m_Z = (sbyte)value; } }

        public HuedTile(ushort id, short hue, sbyte z)
        {
            m_ID = id;
            m_Hue = hue;
            m_Z = z;
        }

        public void Set(ushort id, short hue, sbyte z)
        {
            m_ID = id;
            m_Hue = hue;
            m_Z = z;
        }
    }

    public struct MTile : IComparable
    {
        internal ushort m_ID;
        internal sbyte m_Z;
        internal TileFlag m_Flag;
        internal int m_Solver;

        public ushort ID { get { return m_ID; } }
        public int Z { get { return m_Z; } set { m_Z = (sbyte)value; } }

        public TileFlag Flag { get { return m_Flag; } set { m_Flag = value; } }
        public int Solver { get { return m_Solver; } set { m_Solver = value; } }

        public MTile(ushort id, sbyte z)
        {
            m_ID = Art.GetLegalItemID(id);
            m_Z = z;
            m_Flag = TileFlag.Background;
            m_Solver = 0;
           // m_Unk1 = 0;
        }

        public MTile(ushort id, sbyte z, TileFlag flag)
        {
            m_ID = Art.GetLegalItemID(id);
            m_Z = z;
            m_Flag = flag;
            m_Solver = 0;
      //      m_Unk1 = 0;
        }

     //   public MTile(ushort id, sbyte z, sbyte flag, int unk1)
     //   {
     //       m_ID = Art.GetLegalItemID(id);
     //       m_Z = z;
     //       m_Flag = flag;
     //       m_Solver = 0;
     //       m_Unk1 = unk1;
     //   }

        public void Set(ushort id, sbyte z)
        {
            m_ID = Art.GetLegalItemID(id);
            m_Z = z;
        }

        public void Set(ushort id, sbyte z, TileFlag flag)
        {
            m_ID = Art.GetLegalItemID(id);
            m_Z = z;
            m_Flag = flag;
        }

       // public void Set(ushort id, sbyte z, sbyte flag, int unk1)
       // {
       //     m_ID = Art.GetLegalItemID(id);
       //     m_Z = z;
       //     m_Flag = flag;
       //     m_Unk1 = unk1;
       // }

        public int CompareTo(object x)
        {
            if (x == null)
			{
                return 1;
			}

            if (!(x is MTile))
			{
                throw new ArgumentNullException();
			}

			var a = (MTile)x;

            ItemData ourData = TileData.ItemTable[m_ID];
            ItemData theirData = TileData.ItemTable[a.ID];

            int ourTreshold = 0;
            if (ourData.Height > 0)
			{
                ++ourTreshold;
			}
            if (!ourData.Background)
			{
                ++ourTreshold;
			}
            int ourZ = Z;
            int theirTreshold = 0;
            if (theirData.Height > 0)
			{
                ++theirTreshold;
			}
            if (!theirData.Background)
			{
                ++theirTreshold;
			}
            int theirZ = a.Z;

            ourZ += ourTreshold;
            theirZ += theirTreshold;
            int res = ourZ - theirZ;
            if (res == 0)
			{
                res = ourTreshold - theirTreshold;
			}
            if (res == 0)
			{
                res = m_Solver - a.Solver;
			}
            return res;
        }
    }

	[StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct Tile : IComparable
    {
        internal ushort m_ID;
        internal sbyte m_Z;

        public ushort ID { get { return m_ID; } }
        public int Z { get { return m_Z; } set { m_Z = (sbyte)value; } }

        public Tile(ushort id, sbyte z)
        {
            m_ID = id;
            m_Z = z;
        }

        public Tile(ushort id, sbyte z, sbyte flag)
        {
            m_ID = id;
            m_Z = z;
        }

        public void Set(ushort id, sbyte z)
        {
            m_ID = id;
            m_Z = z;
        }

        public void Set(ushort id, sbyte z, sbyte flag)
        {
            m_ID = id;
            m_Z = z;
        }

        public int CompareTo(object x)
        {
            if (x == null)
			{
                return 1;
			}

            if (!(x is Tile))
			{
                throw new ArgumentNullException();
			}

			var a = (Tile)x;

            if (m_Z > a.m_Z)
			{
                return 1;
			}
            else if (a.m_Z > m_Z)
			{
                return -1;
			}

            ItemData ourData = TileData.ItemTable[m_ID];
            ItemData theirData = TileData.ItemTable[a.m_ID];

            if (ourData.Height > theirData.Height)
			{
                return 1;
			}
            else if (theirData.Height > ourData.Height)
			{
                return -1;
			}

            if (ourData.Background && !theirData.Background)
			{
                return -1;
			}
            else if (theirData.Background && !ourData.Background)
			{
                return 1;
			}

            return 0;
        }
    }
}
