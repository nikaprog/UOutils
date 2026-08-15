#region References
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
#endregion

namespace Ultima
{
  public sealed class Gumps {
    //Caps?
    private static FileIndex m_FileIndex = new FileIndex(
            Files.GetMulPath("gumpidx.mul"), Files.GetMulPath("gumpart.mul"), Files.GetMulPath("gumpartLegacyMUL.uop"), 0xFFFF, 12, ".tga", 0xFFFF);

    private static Dictionary<int,Bitmap> m_Cache=new Dictionary<int, Bitmap>();
    private static HashSet<int> m_Removed=new HashSet<int>();
    private static readonly Hashtable m_patched = new Hashtable();

    private static byte[] m_PixelBuffer;
    private static byte[] m_StreamBuffer;
    private static byte[] m_ColorTable;

    static Gumps() {
    }

    /// <summary>
    /// ReReads gumpart
    /// </summary>
    public static void Reload() {
      try {
        m_FileIndex = new FileIndex(
            Files.GetMulPath("gumpidx.mul"), Files.GetMulPath("gumpart.mul"), Files.GetMulPath("gumpartLegacyMUL.uop"), 0xFFFF, 12, ".tga", 0xFFFF);

      } catch {
        m_FileIndex = null;

      }

      m_PixelBuffer = null;
      m_StreamBuffer = null;
      m_ColorTable = null;
      m_patched.Clear();
    }

    public static int GetCount() {
      if (m_FileIndex != null) {
        return m_FileIndex.Index.Count;
      } else {
        return 0xffff;
      }
    }

    /// <summary>
    /// Replaces Gump <see cref="m_Cache"/>
    /// </summary>
    /// <param name="index"></param>
    /// <param name="bmp"></param>
    public static void ReplaceGump(int index, Bitmap bmp) {
      m_Cache[index] = bmp;
      m_Removed.Remove(index);
      if (m_patched.Contains(index)) {
        m_patched.Remove(index);
      }
    }

    /// <summary>
    /// Removes Gumpindex <see cref="m_Removed"/>
    /// </summary>
    /// <param name="index"></param>
    public static void RemoveGump(int index) {
      m_Removed.Add(index);
    }

    /// <summary>
    /// Tests if index is definied
    /// </summary>
    /// <param name="index"></param>
    /// <returns></returns>
    public static bool IsValidIndex(int index) {
      if (m_FileIndex == null) {
        return false;
      }
      if (index > GetCount() - 1) {
        return false;
      }
      if (m_Removed.Contains(index)){
        return false;
      }
      if (m_Cache.ContainsKey(index)) {
        return true;
      }


      if (!m_FileIndex.Valid(index, out int length, out bool patched)) {
        return false;
      }
      /*
      if (extra == -1) {
        return false;
      }
      int width = (extra >> 16) & 0xFFFF;
      int height = extra & 0xFFFF;

      if (width <= 0 || height <= 0) {
        return false;
      }
      */
      return true;
    }

    public static byte[] GetRawGump(int index, out int width, out int height) {
      width = -1;
      height = -1;
      int length;
      byte[] extra;
      bool patched;
      Stream stream = m_FileIndex.Seek(index, out length, out extra, out patched);
      if (stream == null) {
        return null;
      }
      /*
      if (extra == -1) {
        return null;
      }
      width = (extra >> 16) & 0xFFFF;
      height = extra & 0xFFFF;
      if (width <= 0 || height <= 0) {
        return null;
      }*/
      var buffer = new byte[length];
      stream.Read(buffer, 0, length);
      stream.Close();
      return buffer;
    }

    /// <summary>
    /// Returns Bitmap of index and applies Hue
    /// </summary>
    /// <param name="index"></param>
    /// <param name="hue"></param>
    /// <param name="onlyHueGrayPixels"></param>
    /// <returns></returns>
    public static unsafe Bitmap GetGump(int index, Hue hue, bool onlyHueGrayPixels, out bool patched) {
      int length;
      byte[] extra;
      Stream stream = m_FileIndex.Seek(index, out length, out extra, out patched);

      if (stream == null) {
        return null;
      }
      if (extra.Length != 4) {
        stream.Close();
        return null;
      }

      int width = extra[0] + extra[1] << 8;
      int height = extra[2] + extra[3] << 8;

      if (width <= 0 || height <= 0) {
        stream.Close();
        return null;
      }

      int bytesPerLine = width << 1;
      int bytesPerStride = (bytesPerLine + 3) & ~3;
      int bytesForImage = height * bytesPerStride;

      int pixelsPerStride = (width + 1) & ~1;
      int pixelsPerStrideDelta = pixelsPerStride - width;

      byte[] pixelBuffer = m_PixelBuffer;

      if (pixelBuffer == null || pixelBuffer.Length < bytesForImage) {
        m_PixelBuffer = pixelBuffer = new byte[(bytesForImage + 2047) & ~2047];
      }

      byte[] streamBuffer = m_StreamBuffer;

      if (streamBuffer == null || streamBuffer.Length < length) {
        m_StreamBuffer = streamBuffer = new byte[(length + 2047) & ~2047];
      }

      byte[] colorTable = m_ColorTable;

      if (colorTable == null) {
        m_ColorTable = colorTable = new byte[128];
      }

      stream.Read(streamBuffer, 0, length);

      fixed (short* psHueColors = hue.Colors) {
        fixed (byte* pbStream = streamBuffer) {
          fixed (byte* pbPixels = pixelBuffer) {
            fixed (byte* pbColorTable = colorTable) {
              var pHueColors = (ushort*)psHueColors;
              ushort* pHueColorsEnd = pHueColors + 32;

              var pColorTable = (ushort*)pbColorTable;

              ushort* pColorTableOpaque = pColorTable;

              while (pHueColors < pHueColorsEnd) {
                *pColorTableOpaque++ = *pHueColors++;
              }

              var pPixelDataStart = (ushort*)pbPixels;

              var pLookup = (int*)pbStream;
              int* pLookupEnd = pLookup + height;
              int* pPixelRleStart = pLookup;
              int* pPixelRle;

              ushort* pPixel = pPixelDataStart;
              ushort* pRleEnd = pPixel;
              ushort* pPixelEnd = pPixel + width;

              ushort color, count;

              if (onlyHueGrayPixels) {
                while (pLookup < pLookupEnd) {
                  pPixelRle = pPixelRleStart + *pLookup++;
                  pRleEnd = pPixel;

                  while (pPixel < pPixelEnd) {
                    color = *(ushort*)pPixelRle;
                    count = *(1 + (ushort*)pPixelRle);
                    ++pPixelRle;

                    pRleEnd += count;

                    if (color != 0 && (color & 0x1F) == ((color >> 5) & 0x1F) && (color & 0x1F) == ((color >> 10) & 0x1F)) {
                      color = pColorTable[color >> 10];
                    } else if (color != 0) {
                      color ^= 0x8000;
                    }

                    while (pPixel < pRleEnd) {
                      *pPixel++ = color;
                    }
                  }

                  pPixel += pixelsPerStrideDelta;
                  pPixelEnd += pixelsPerStride;
                }
              } else {
                while (pLookup < pLookupEnd) {
                  pPixelRle = pPixelRleStart + *pLookup++;
                  pRleEnd = pPixel;

                  while (pPixel < pPixelEnd) {
                    color = *(ushort*)pPixelRle;
                    count = *(1 + (ushort*)pPixelRle);
                    ++pPixelRle;

                    pRleEnd += count;

                    if (color != 0) {
                      color = pColorTable[color >> 10];
                    }

                    while (pPixel < pRleEnd) {
                      *pPixel++ = color;
                    }
                  }

                  pPixel += pixelsPerStrideDelta;
                  pPixelEnd += pixelsPerStride;
                }
              }
              stream.Close();
              uint* rgb = stackalloc uint[width * height];
              for (int x = 0; x < width * height; x++) rgb[x] = HueHelper.Color16To32(pPixelDataStart[x]);
              return new Bitmap(width, height, bytesPerStride * 2, PixelFormat.Format32bppArgb, (IntPtr)rgb);
            }
          }
        }
      }
    }

    /// <summary>
    /// Returns Bitmap of index
    /// </summary>
    /// <param name="index"></param>
    /// <returns></returns>
    public static unsafe Bitmap GetGump(int index) {
      bool patched;
      return GetGump(index, out patched);
    }

    /// <summary>
    /// Returns Bitmap of index and if verdata patched
    /// </summary>
    /// <param name="index"></param>
    /// <param name="patched"></param>
    /// <returns></returns>
    public static Bitmap GetGump(int index, out bool patched) {
      if (m_patched.Contains(index)) {
        patched = (bool)m_patched[index];
      } else {
        patched = false;
      }
     // if (index > m_Cache.Length - 1) {
     //   return null;
     // }
      if (m_Removed.Contains(index)) {
        return null;
      }
      if (m_Cache.ContainsKey(index)) {
        return m_Cache[index];
      }
      int length;
      byte[] extra;

      Stream stream = m_FileIndex.Seek(index, out length, out extra, out patched);
      if (stream == null) {
        Console.WriteLine("not found");
        return null;
      }
     // if (extra.Length==0) {
     //   Console.WriteLine("no extra");
     //   stream.Close();
     //   return null;
     // }
      if (patched) {
        m_patched[index] = true;
      }

      if (false) {
        using (var fileStream = File.Create(string.Format("gump{0}.bin", index))) {
          var pos = stream.Position;
          stream.CopyTo(fileStream,length);
          stream.Seek(pos, SeekOrigin.Begin);
        }
      }

      var bmp = LoadGump(stream, length, extra);

      if (Files.CacheData) {
        return m_Cache[index] = bmp;
      } else {
        return bmp;
      }
    }

    static public unsafe Bitmap LoadGump(Stream stream, int length, byte[] extra) {
      int width = 0;
      int height = 0;


      if (m_StreamBuffer == null || m_StreamBuffer.Length < length) m_StreamBuffer = new byte[length];

      Console.WriteLine("gump read1 {0} {1} {2} {3}", length,width,height,extra.Length);
      var ss = new BinaryReader(stream);
      if (extra.Length == 4) { //mul
        width = extra[0] + extra[1] << 8;
        height = extra[2] + extra[3] << 8;

      }
      if (extra.Length == 0) { //older UOP variant
        width = ss.ReadInt32();
        height = ss.ReadInt32();
      }
        if (extra.Length == 12 ) { //latest UOP variant
        width = ss.ReadInt32();
        height = ss.ReadInt32();
      }
      if (width <= 0 || height <= 0) {
        Console.WriteLine("abort {0} {1} {2}", length, width, height);
        return null;
      }
      Console.WriteLine("gump read2 {0} {1}", width, height);

      var bmp = new Bitmap(width, height, PixelFormat.Format32bppArgb);
      BitmapData bd = bmp.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);

      stream.Read(m_StreamBuffer, 0, length);

      fixed (byte* data = m_StreamBuffer) {
        var lookup = (int*)data;
        var dat = (ushort*)data;

        var line = (uint*)bd.Scan0;
        int delta = bd.Stride >> 2;
        int count = 0;
        for (int i = 0; i < width * height; i++) line[i] = 0;
        for (int y = 0; y < height; ++y, line += delta) {
          count = (*lookup++ * 2);

          uint* cur = line;
          uint* end = line + bd.Width;

          while (cur < end) {
            ushort color = dat[count++];
            uint* next = cur + dat[count++];

            if (color == 0) {
              cur = next;
            } else {
              while (cur < next) {
                *cur++ = HueHelper.Color16To32(color, true);
              }
            }
          }
        }
      }

      bmp.UnlockBits(bd);
      return bmp;
    }

    public static unsafe void Save(string path) {
      string idx = Path.Combine(path, "Gumpidx.mul");
      string mul = Path.Combine(path, "Gumpart.mul");

      using (
        FileStream fsidx = new FileStream(idx, FileMode.Create, FileAccess.Write, FileShare.Write),
                              fsmul = new FileStream(mul, FileMode.Create, FileAccess.Write, FileShare.Write)) {
        using (BinaryWriter binidx = new BinaryWriter(fsidx), binmul = new BinaryWriter(fsmul)) {
          for (int index = 0; index < 65536; index++) {
            Bitmap bmp = null;
            if (!m_Cache.ContainsKey(index)) {           
               bmp = GetGump(index);
               if (bmp != null) {
                 m_Cache[index] = bmp;
               }               
            } else {
              bmp = m_Cache[index];
            }
            
            if ((bmp == null) || (m_Removed.Contains(index))) {
              binidx.Write(-1); // lookup
              binidx.Write(-1); // length
              binidx.Write(-1); // extra
            } else {
              BitmapData bd = bmp.LockBits(
                new Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
              var line = (uint*)bd.Scan0;
              int delta = bd.Stride >> 2;

              binidx.Write((int)fsmul.Position); //lookup
              var length = (int)fsmul.Position;
              int fill = 0;
              for (int i = 0; i < bmp.Height; ++i) {
                binmul.Write(fill);
              }
              for (int Y = 0; Y < bmp.Height; ++Y, line += delta) {
                uint* cur = line;

                int X = 0;
                var current = (int)fsmul.Position;
                fsmul.Seek(length + Y * 4, SeekOrigin.Begin);
                int offset = (current - length) / 4;
                binmul.Write(offset);
                fsmul.Seek(length + offset * 4, SeekOrigin.Begin);

                while (X < bd.Width) {
                  int Run = 1;
                  ushort c = HueHelper.Color32To16(cur[X]);
                  while ((X + Run) < bd.Width) {
                    if (c != HueHelper.Color32To16(cur[X + Run])) {
                      break;
                    }
                    ++Run;
                  }
                  if (c == 0) {
                    binmul.Write(c); //0x8000? fixme
                  } else {
                    binmul.Write(c);
                  }
                  binmul.Write((short)Run);
                  X += Run;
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
      if (m_FileIndex.IsUOP) {
        string uop = Path.Combine(path, "gumpartLegacyMUL.uop");
        LegacyMULConverter converter = new LegacyMULConverter();
        converter.ToUOP(mul, idx, uop, FileType.GumpartLegacyMUL, 0);
      }
    }
  }
}
