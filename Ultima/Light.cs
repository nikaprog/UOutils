#region References
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
#endregion

namespace Ultima
{
    public sealed class Light
    {
        private static FileIndex m_FileIndex = new FileIndex(Files.GetMulPath("lightidx.mul"), Files.GetMulPath("light.mul"), 100, -1);
        private static Bitmap[] m_Cache = new Bitmap[100];
        private static bool[] m_Removed = new bool[100];
        private static byte[] m_StreamBuffer;

        /// <summary>
        /// ReReads light.mul
        /// </summary>
        public static void Reload()
        {
            m_FileIndex = new FileIndex(Files.GetMulPath("lightidx.mul"), Files.GetMulPath("light.mul"), 100, -1);
            m_Cache = new Bitmap[100];
            m_Removed = new bool[100];
        }

        /// <summary>
        /// Gets count of definied lights
        /// </summary>
        /// <returns></returns>
        public static int GetCount()
        {
            string idxPath = Files.GetFilePath("lightidx.mul",null);
            if (idxPath == null)
			{
                return 0;
			}
			using (var index = new FileStream(idxPath, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                return (int)(index.Length / 12);
            }
        }

    /// <summary>
    /// Tests if given index is valid
    /// </summary>
    /// <param name="index"></param>
    /// <returns></returns>
    public static bool TestLight(int index) {
      if (m_Removed[index]) {
        return false;
      }
      if (m_Cache[index] != null) {
        return true;
      }

      int length;
      byte[] extra;
      bool patched;

      Stream stream = m_FileIndex.Seek(index, out length, out extra, out patched);

      if (stream == null) {
        return false;
      }
      stream.Close();
      if (extra.Length != 4) return false;
      int width = extra[0] + extra[1] << 8;
      int height = extra[2]+ extra[3]<<8;
      if ((width > 0) && (height > 0)) {
        return true;
      }

      return false;
    }

        /// <summary>
        /// Removes Light <see cref="m_Removed"/>
        /// </summary>
        /// <param name="index"></param>
        public static void Remove(int index)
        {
            m_Removed[index] = true;
        }

        /// <summary>
        /// Replaces Light
        /// </summary>
        /// <param name="index"></param>
        /// <param name="bmp"></param>
        public static void Replace(int index, Bitmap bmp)
        {
            m_Cache[index] = bmp;
            m_Removed[index] = false;
        }

		public static byte[] GetRawLight(int index, out int width, out int height)
        {
            width = 0;
            height = 0;
            if (m_Removed[index])
			{
                return null;
			}
      int length;
      byte[] extra;
      bool patched;

            Stream stream = m_FileIndex.Seek(index, out length, out extra, out patched);

            if (stream == null)
			{
                return null;
			}
      //if (extra.Length != 4) return false;
      width = extra[0] + extra[1] << 8;
      height = extra[2] + extra[3] << 8;
			var buffer = new byte[length];
            stream.Read(buffer, 0, length);
            stream.Close();
            return buffer;
        }

    /// <summary>
    /// Returns Bitmap of given index
    /// </summary>
    /// <param name="index"></param>
    /// <returns></returns>
    public static unsafe Bitmap GetLight(int index) {
      //System.Console.WriteLine("#129 {0}", index);
      if (m_Removed[index]) {
        return null;
      }
      if (m_Cache[index] != null) {
        return m_Cache[index];
      }

      int length;
      byte[] extra;
      bool patched;

      Stream stream = m_FileIndex.Seek(index, out length, out extra, out patched);

      if (stream == null) {
        return null;
      }
      //System.Console.WriteLine("#146 {0} {1:X} {2:X} {3:X} {4:X}", length,extra[0], extra[1], extra[2], extra[3]);
      int width = extra[0] + (extra[1] << 8);
      int height = extra[2] + (extra[3] << 8);

      if (m_StreamBuffer == null || m_StreamBuffer.Length < length) {
        m_StreamBuffer = new byte[length];
      }
      stream.Read(m_StreamBuffer, 0, length);

      //System.Console.WriteLine("#155 {0} {1}", width, height);
      var bmp = new Bitmap(width, height, PixelFormat.Format32bppArgb);
      BitmapData bd = bmp.LockBits(
        new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);

      var line = (uint*)bd.Scan0;
      int delta = bd.Stride >> 2;

      fixed (byte* data = m_StreamBuffer) {
        var bindat = (sbyte*)data;
        for (int y = 0; y < height; ++y, line += delta) {
          uint* cur = line;
          uint* end = cur + width;

          while (cur < end) {
            sbyte value = *bindat++;
            *cur++ = HueHelper.Color16To32((ushort)(((0x1f + value) << 10) + ((0x1F + value) << 5) + (0x1F + value)),true);
          }
        }
      }

      bmp.UnlockBits(bd);
      stream.Close();
      if (!Files.CacheData) {
        //System.Console.WriteLine("#178 {0} {1}", bmp.Width,bmp.Height);
        return m_Cache[index] = bmp;
      } else {
        //System.Console.WriteLine("#181 {0} {1}", bmp.Width,bmp.Height);
        return bmp;
      }
    }

		public static unsafe void Save(string path)
        {
            string idx = Path.Combine(path, "lightidx.mul");
            string mul = Path.Combine(path, "light.mul");
			using (
				FileStream fsidx = new FileStream(idx, FileMode.Create, FileAccess.Write, FileShare.Write),
                              fsmul = new FileStream(mul, FileMode.Create, FileAccess.Write, FileShare.Write))
            {
				using (BinaryWriter binidx = new BinaryWriter(fsidx), binmul = new BinaryWriter(fsmul))
                {
                    for (int index = 0; index < m_Cache.Length; index++)
                    {
                        if (m_Cache[index] == null)
						{
                            m_Cache[index] = GetLight(index);
						}
                        Bitmap bmp = m_Cache[index];

                        if ((bmp == null) || (m_Removed[index]))
                        {
                            binidx.Write((int)-1); // lookup
                            //binidx.Write((int)-1); // length
                            //binidx.Write((int)-1); // extra
                            binidx.Write((int)0); // length
                            binidx.Write((int)0); // extra
                        }
                        else
                        {
							BitmapData bd = bmp.LockBits(
								new Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
							var line = (uint*)bd.Scan0;
                            int delta = bd.Stride >> 2;

                            binidx.Write((int)fsmul.Position); //lookup
							var length = (int)fsmul.Position;

                            for (int Y = 0; Y < bmp.Height; ++Y, line += delta)
                            {
                                uint* cur = line;
                uint* end = cur + bmp.Width;
                                while (cur < end)
                                {
                                    ushort ccur = HueHelper.Color32To16(*cur++);
                                    sbyte value = 0;
                                    
                                    if (ccur > 0) // Zero should stay zero cause it means transparence
                                        value = (sbyte)(((ccur >> 10) & 0xffff) - 0x1f);
                                    if (value > 0) // wtf? but it works...
                                        --value;
                                    binmul.Write(value);
                                }
                            }
                            length = (int)fsmul.Position - length;
                            binidx.Write(length);
							binidx.Write((bmp.Width << 16) + bmp.Height);
                            bmp.UnlockBits(bd);
                        }
                    }
                }
            }
        }
    }
}
