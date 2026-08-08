#region References
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
#endregion

namespace Ultima {
  public sealed class MultiMap {
    private static byte[] m_StreamBuffer;

    /// <summary>
    /// Returns Bitmap
    /// </summary>
    /// <returns></returns>
    public static unsafe Bitmap GetMultiMap() {
      string path = Files.GetFilePath("Multimap.rle", null);
      if (path == null) return null;
      using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read)) {
        using (var bin = new BinaryReader(fs)) {
          int width, height;
          byte pixel;
          int count;
          int x, i;
          x = 0;
          ushort c = 0;
          width = bin.ReadInt32();
          height = bin.ReadInt32();
          var multimap = new Bitmap(width, height, PixelFormat.Format32bppArgb);
          BitmapData bd = multimap.LockBits(
            new Rectangle(0, 0, multimap.Width, multimap.Height), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
          var line = (uint*)bd.Scan0;
          int delta = bd.Stride >> 2;

          uint* cur = line;
          var len = (int)(bin.BaseStream.Length - bin.BaseStream.Position);
          if (m_StreamBuffer == null || m_StreamBuffer.Length < len) {
            m_StreamBuffer = new byte[len];
          }
          bin.Read(m_StreamBuffer, 0, len);
          int j = 0;
          while (j != len) {
            pixel = m_StreamBuffer[j++];
            count = (pixel & 0x7f);

            if ((pixel & 0x80) != 0) {
              c = 0x8000;//Color.Black;
            } else {
              c = 0xffff;//Color.White;
            }
            for (i = 0; i < count; ++i) {
              cur[x++] = HueHelper.Color16To32(c,true);
              if (x >= width) {
                cur += delta;
                x = 0;
              }
            }
          }
          multimap.UnlockBits(bd);
          return multimap;
        }
      }
     
    }

    /// <summary>
    /// Saves Bitmap to rle Format
    /// </summary>
    /// <param name="image"></param>
    /// <param name="bin"></param>
    public static unsafe void SaveMultiMap(Bitmap image, BinaryWriter bin) {
      bin.Write(2560); // width
      bin.Write(2048); // height
      byte data = 1;
      byte mask = 0x0;
      uint curcolor = 0;
      BitmapData bd = image.LockBits(
        new Rectangle(0, 0, image.Width, image.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
      var line = (uint*)bd.Scan0;
      int delta = bd.Stride >> 2;
      uint* cur = line;
      curcolor = cur[0]; //init
      for (int y = 0; y < image.Height; ++y, line += delta) {
        cur = line;
        for (int x = 0; x < image.Width; ++x) {
          uint c = cur[x];

          if (c == curcolor) {
            ++data;
            if (data == 0x7f) {
              if (curcolor == HueHelper.Color16To32(0xffff)) {
                mask = 0x0;
              } else {
                mask = 0x80;
              }
              data |= mask;
              bin.Write(data);
              data = 1;
            }
          } else {
            if (curcolor == HueHelper.Color16To32(0xffff)) {
              mask = 0x0;
            } else {
              mask = 0x80;
            }
            data |= mask;
            bin.Write(data);
            curcolor = c;
            data = 1;
          }
        }
      }
      if (curcolor == HueHelper.Color16To32(0xffff)) {
        mask = 0x0;
      } else {
        mask = 0x80;
      }
      data |= mask;
      bin.Write(data);
      image.UnlockBits(bd);
    }

    /// <summary>
    /// reads facet0*.mul into Bitmap
    /// </summary>
    /// <param name="id">facet id</param>
    /// <returns>Bitmap</returns>
    public static unsafe Bitmap GetFacetImage(int id) {
      Bitmap bmp;
      string path = Files.GetFilePath(String.Format("facet0{0}.mul", id), null);
      if (path != null) {
        using (var reader = new BinaryReader(new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))) {
          int width = reader.ReadInt16();
          int height = reader.ReadInt16();

          bmp = new Bitmap(width, height);
          BitmapData bd = bmp.LockBits(
            new Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
          var line = (uint*)bd.Scan0;
          int delta = bd.Stride >> 2;

          for (int y = 0; y < height; y++, line += delta) {
            int colorsCount = reader.ReadInt32() / 3;
            uint* endline = line + delta;
            uint* cur = line;
            uint* end;
            for (int c = 0; c < colorsCount; c++) {
              byte count = reader.ReadByte();
              short color = reader.ReadInt16();
              end = cur + count;
              while (cur < end) {
                if (cur > endline) {
                  break;
                }
                *cur++ = HueHelper.Color16To32((ushort)color,true);
              }
            }
          }
          bmp.UnlockBits(bd);
        }
        return bmp;
      }
      return null;
    }

    /// <summary>
    /// Stores Image into facet.mul format
    /// </summary>
    /// <param name="path"></param>
    /// <param name="sourceBitmap"></param>
    public static unsafe void SaveFacetImage(string path, Bitmap sourceBitmap) {
      int width = sourceBitmap.Width;
      int height = sourceBitmap.Height;

      using (
      var writer = new BinaryWriter(new FileStream(path, FileMode.Create, FileAccess.ReadWrite, FileShare.ReadWrite))) {
        writer.Write((short)width);
        writer.Write((short)height);
        BitmapData bd = sourceBitmap.LockBits(
          new Rectangle(0, 0, width, height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
        var line = (uint*)bd.Scan0;
        int delta = bd.Stride >> 2;
        for (int y = 0; y < height; y++, line += delta) {
          long pos = writer.BaseStream.Position;
          writer.Write(0);//bytes count for current line

          int colorsAtLine = 0;
          int colorsCount = 0;
          int x = 0;

          while (x < width) {
            ushort hue = HueHelper.Color32To16(line[x]);
            while (x < width && colorsCount < byte.MaxValue && hue == HueHelper.Color32To16(line[x])) {
              ++colorsCount;
              ++x;
            }
            writer.Write((byte)colorsCount);
            writer.Write(hue);

            colorsAtLine++;
            colorsCount = 0;
          }
          long currpos = writer.BaseStream.Position;
          writer.BaseStream.Seek(pos, SeekOrigin.Begin);
          writer.Write(colorsAtLine * 3); //byte count
          writer.BaseStream.Seek(currpos, SeekOrigin.Begin);
        }
      }
    }
    public static unsafe void SaveFacet(string path, Map map) {
      int width = map.Width;
      int height = map.Height;
      Bitmap bmp = map.GetImage(0, 0, width >> 3, height >> 3, true);
      SaveFacetImage(path, bmp);
    }
  }
}
