#region References
using System;
using System.Collections.Generic;

using System.IO;
using System.Text;
#endregion

namespace Ultima
{
  public sealed class StringList {
    private int m_Header1;
    private short m_Header2;

    public List<StringEntry> Entries { get; set; } = new List<StringEntry>();
        public string Language { get; private set; }

    private static byte[] m_Buffer = new byte[1024];

        /// <summary>
        /// Initialize <see cref="StringList"/> of Language
        /// </summary>
        /// <param name="language"></param>
        public StringList(string language)
        {
            Language = language;
            LoadEntry(Files.GetFilePath(String.Format("Cliloc.{0}", language),null));
        }

        /// <summary>
        /// Initialize <see cref="StringList"/> of Language from path
        /// </summary>
        /// <param name="language"></param>
        /// <param name="path"></param>
        public StringList(string language, string path)
        {
            Language = language;
            LoadEntry(path);
        }

    private void LoadEntry(string path) {
      Entries = new List<StringEntry>();
      if (path == null) return;

      using (var bin = new BinaryReader(new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))) {
        m_Header1 = bin.ReadInt32();
        m_Header2 = bin.ReadInt16();
        Profile.Write("LoadEntry {0} {1} {2}", path, m_Header1, m_Header2);
        if (m_Header1 < 0) {
          LoadEntry2(path);
          return;
        }
        while (bin.BaseStream.Length != bin.BaseStream.Position) {
          int number = bin.ReadInt32();
          byte flag = bin.ReadByte();
          int length = bin.ReadInt16();

          if (length > m_Buffer.Length) {
            m_Buffer = new byte[(length + 1023) & ~1023];
          }

          bin.Read(m_Buffer, 0, length);
          string text = Encoding.UTF8.GetString(m_Buffer, 0, length);

          var se = new StringEntry(number, text, flag);
          Entries.Add(se);

        }
      }
    }
    private void LoadEntry2(string path) {
      Entries = new List<StringEntry>();
      if (path == null) return;
      byte[] d;
      using (var bin = new BinaryReader(new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))) {
         d = ClassicUO.Utility.BwtDecompress.Decompress(bin);
      }
      using (var bin = new BinaryReader(new MemoryStream(d))) {
        m_Header1 = bin.ReadInt32();
        m_Header2 = bin.ReadInt16();
        Profile.Write("LoadEntry2 {0} {1} {2}", path, m_Header1, m_Header2);
       
        while (bin.BaseStream.Length != bin.BaseStream.Position) {
          int number = bin.ReadInt32();
          byte flag = bin.ReadByte();
          int length = bin.ReadInt16();

          if (length > m_Buffer.Length) {
            m_Buffer = new byte[(length + 1023) & ~1023];
          }

          bin.Read(m_Buffer, 0, length);
          string text = Encoding.UTF8.GetString(m_Buffer, 0, length);

          var se = new StringEntry(number, text, flag);
          Entries.Add(se);

        }
      }
    }

    /// <summary>
    /// Saves <see cref="SaveStringList"/> to FileName
    /// </summary>
    /// <param name="FileName"></param>
    public void SaveStringList(string FileName)
        {

			using (var fs = new FileStream(FileName, FileMode.Create, FileAccess.Write, FileShare.Write))
            {
				using (var bin = new BinaryWriter(fs))
                {
                    bin.Write(m_Header1);
                    bin.Write(m_Header2);
					
					Entries.Sort(new NumberComparer(false));
                    foreach (StringEntry entry in Entries)
                    {
                        bin.Write(entry.Number);
                        bin.Write((byte)entry.Flag);
                        byte[] utf8String = Encoding.UTF8.GetBytes(entry.Text);
						var length = (ushort)utf8String.Length;
                        bin.Write(length);
                        bin.Write(utf8String);
                    }
                }
            }
		}

    static public int Item2Cliloc(int index) {
      return index < 0x4000 ? (1020000 + index) : (1078872 + index);
    }
		public string GetString(int number)
		{
            StringEntry str = GetEntry(number);
      if (str == null) {
//        Console.WriteLine("cliloc : no entry A {0}",number);
        return null;
      }
      return str.Text;
		}

		public StringEntry GetEntry(int number)
		{

      StringEntry et = null;
            for (int i=0;i< Entries.Count;i++) {
        if (Entries[i].Number == number) { 
        et = Entries[i];
          break;
        }
      }

//      Console.WriteLine("cliloc : get {0} {1}",number,et==null?"<null>":et.Text );

      return et;
        }

        #region SortComparer
        public class NumberComparer : IComparer<StringEntry>
        {
			private readonly bool m_desc;

            public NumberComparer(bool desc)
            {
                m_desc = desc;
            }

            public int Compare(StringEntry objA, StringEntry objB)
            {
                if (objA.Number == objB.Number)
				{
                    return 0;
				}
                else if (m_desc)
				{
                    return (objA.Number < objB.Number) ? 1 : -1;
				}
                else
				{
                    return (objA.Number < objB.Number) ? -1 : 1;
            }
        }
		}

        public class FlagComparer : IComparer<StringEntry>
        {
			private readonly bool m_desc;

            public FlagComparer(bool desc)
            {
                m_desc = desc;
            }

            public int Compare(StringEntry objA, StringEntry objB)
            {
                if ((byte)objA.Flag == (byte)objB.Flag)
                {
                    if (objA.Number == objB.Number)
					{
                        return 0;
					}
                    else if (m_desc)
					{
                        return (objA.Number < objB.Number) ? 1 : -1;
					}
                    else
					{
                        return (objA.Number < objB.Number) ? -1 : 1;
                }
				}
                else if (m_desc)
				{
                    return ((byte)objA.Flag < (byte)objB.Flag) ? 1 : -1;
				}
                else
				{
                    return ((byte)objA.Flag < (byte)objB.Flag) ? -1 : 1;
            }
        }
		}

        public class TextComparer : IComparer<StringEntry>
        {
			private readonly bool m_desc;

            public TextComparer(bool desc)
            {
                m_desc = desc;
            }

            public int Compare(StringEntry objA, StringEntry objB)
            {
                if (m_desc)
				{
                    return String.Compare(objB.Text, objA.Text);
				}
                else
				{
                    return String.Compare(objA.Text, objB.Text);
				}
            }
        }

    public void Remove(int number) {
     
      for (int i = 0; i < Entries.Count; i++) {
        if (Entries[i].Number == number) {
          Entries.RemoveAt(i);
          return;
        }
      }
    }

    public void AddEntry(StringEntry stringEntry) {
      int idx = 0;
      while (idx< Entries.Count) {
        if (Entries[idx].Number==stringEntry.Number) {
          Entries[idx] = stringEntry;
          return;
        }
        if (Entries[idx].Number > stringEntry.Number) {
          Entries.Insert(idx, stringEntry);
          return;
        }
        idx++;
      }
      Entries.Add( stringEntry);
    }
    #endregion
  }
}
