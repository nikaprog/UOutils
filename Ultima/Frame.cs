using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
/*
anim[X].mul           Animations 
AnimationFrameX.uop   Animations
BodyConv.def          BodyConverter
Body.def              BodyTable
anim1024.bin          AnimationSequences  not read by classic uo
anim256.bin           AnimationSequences
AnimationSequence.uop AnimationSequences  only (some) frame references are used by classic uo
Anim1.def             maps actions to other actions (read by classic uo)
Anim2.def             maps actions to other actions
Corpse.def
EquipConv.def
mobtype.txt




id <200 monster
id >=200,<400 animal
id >=400 human

if no data in mul still use uop
*/
namespace Ultima {
  public sealed class Frame {
    private const int DoubleXor = (0x200 << 22) | (0x200 << 12);
    public static readonly Frame Empty = new Frame();
    internal UOPfd uopd;

    public Point Center { get; set; }
    public Bitmap Bitmap { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }

   

    //private BinaryReader bin;
    //private bool flip;

    //public static readonly Frame[] EmptyFrames = new Frame[1] { Empty };

    public Frame() {Bitmap = new Bitmap(1, 1);}
    public Frame(Bitmap bmp, Point center, int width, int height) {
      this.Bitmap = bmp;
      Center = center;
      Width = width;
      Height = height;
    }

    public Frame(Bitmap bitmap) : this(bitmap, new Point(0, 0), bitmap.Width, bitmap.Height) { }
    ~Frame() { Bitmap.Dispose(); }

    //mul frame
    static public unsafe Frame ReadMUL(ushort[] palette, BinaryReader bin, bool flip) {
      Frame f = new Frame();
      short xCenter = bin.ReadInt16();
      short yCenter = bin.ReadInt16();
      f.Width = bin.ReadUInt16();
      f.Height = bin.ReadUInt16();
 //    Console.WriteLine("frame m {0} {1} {2} {3}", f.Width, f.Height, xCenter, yCenter);
      if (f.Height == 0 || f.Width == 0) {
        //      Console.WriteLine("empty mul frame!!??");
        return null;
        //f.Bitmap = new Bitmap(1, 1, PixelFormat.Format32bppArgb);

        //return f;
      }
      Bitmap bmp = new Bitmap(f.Width, f.Height, PixelFormat.Format32bppArgb);
      BitmapData bd = bmp.LockBits(new Rectangle(0, 0, f.Width, f.Height), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);

      uint* line = (uint*)bd.Scan0;
      int delta = bd.Stride >> 2;
      for (int i = 0; i < f.Width * f.Height; i++) line[i] = 0;
      int header;

      int xBase = xCenter - 0x200;
      int yBase = (yCenter + f.Height) - 0x200;

      if (!flip) {
        line += xBase;
        line += yBase * delta;

        while ((header = bin.ReadInt32()) != 0x7FFF7FFF) {
          header ^= DoubleXor;

          uint* cur = line + ((((header >> 12) & 0x3FF) * delta) + ((header >> 22) & 0x3FF));
          uint* end = cur + (header & 0xFFF);
          while (cur < end) {
            var b = bin.ReadByte();
            ushort c = palette[b];
            var col = HueHelper.Color16To32(c, true);
            //Console.WriteLine("c {0:X} {1:X} {2:X}",b, c,col);
            *cur++ = col;
          }
        }
      } else {
        line -= xBase - f.Width + 1;
        line += yBase * delta;

        while ((header = bin.ReadInt32()) != 0x7FFF7FFF) {
          header ^= DoubleXor;

          uint* cur = line + ((((header >> 12) & 0x3FF) * delta) - ((header >> 22) & 0x3FF));
          uint* end = cur - (header & 0xFFF);

          while (cur > end)
            *cur-- = HueHelper.Color16To32(palette[bin.ReadByte()], true);
        }

        xCenter = (short)(f.Width - xCenter);
      }

      bmp.UnlockBits(bd);

      f.Center = new Point(xCenter, yCenter);
      f.Bitmap.Dispose();
      f.Bitmap = bmp;
      return f;
    }

    //mul/vd
    unsafe public void SaveMul(ushort[] palette, BinaryWriter bin) {
      bin.Write((short)Center.X);
      bin.Write((short)Center.Y);
      bin.Write((ushort)Width);
      bin.Write((ushort)Height);
      //Console.WriteLine("savemul frame {0} {1} {2}", Bitmap,Width,Height);
      Dictionary<ushort, byte> pal = new Dictionary<ushort, byte>();
      for (int i = 0; i < 256; i++) {
        pal[palette[i]] = (byte)i;
       // Console.WriteLine("c: {0:X} -> {1:X}", palette[i], i);
      }
      if (Height==0 || Width == 0) {
   //    Console.WriteLine("empty frame");
        bin.Write(0x7FFF7FFF);
        return;
      }
      // offx<<22+offy<<12+len ;
      BitmapData bd = Bitmap.LockBits(new Rectangle(0, 0, Width, Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
      uint* line = (uint*)bd.Scan0;
      int delta = bd.Stride >> 2;

      for (int y = 0; y < Height; y++) {
        int x = 0;
        while (x < Width) {
          var idx = x + y * Width;
          if (line[idx] == 0) {
            x++;
            continue; //transparent
          }
          int l = 1;
          while (line[idx + l] != 0 && l + x < Width) l++; //get the len
          int tx = x - Center.X + 0x200; // 0 --> Center.X -0x200
          int ty = y - Center.Y - Height + 0x200;
          int header = (((tx & 0x3ff) << 22) | ((ty & 0x3ff) << 12) | (l & 0xfff));
          header ^= DoubleXor;
          bin.Write(header);

          for (int k = 0; k < l; k++) {
            var c = HueHelper.Color32To16(line[k + x + y * Width]);
            byte b = 0;
            if (pal.ContainsKey(c)) {
              b = pal[c];
            } else {
              Console.WriteLine("{0}x{1} col {2:X} {3:X} not in palette ", x + k, y, c, line[k + x + y * Width]);
            }

            bin.Write(b);
          }
          x += l;
        }
      }
      Bitmap.UnlockBits(bd);
      bin.Write(0x7FFF7FFF);
    }

    internal Rectangle Bounds() {
      Point location = new Point();
      Size size = new Size();
      location.X = 0;
      location.Y = 0;
      location.X += -Center.X;
      location.Y += -Center.Y - Height;
      size.Height = Height;
      size.Width = Width;
      return  new Rectangle(location, size);
     
    }

    //uop frame
    static public unsafe Frame ReadUOP(BinaryReader bin, bool flip) {
      Frame f = new Frame();
      ushort[] palette = new ushort[0x100];
      for (int j = 0; j < 0x100; ++j) palette[j] = (ushort)(bin.ReadUInt16() | 0x8000);
      //string[] pal = palette.Select(x => String.Format("{0:X}", x)).ToArray();
      //Console.WriteLine("palette {0}", string.Join(",", pal));
      short xCenter = bin.ReadInt16();
      short yCenter = bin.ReadInt16();
      f.Width = bin.ReadUInt16();
      f.Height = bin.ReadUInt16();
      //Console.WriteLine("frame u {0} {1} {2} {3}", f.Width, f.Height, xCenter, yCenter);

      if (f.Height == 0 || f.Width == 0 || f.Height>2000) {
     //   Console.WriteLine("empty frame!!??");
        f.Bitmap = new Bitmap(1, 1, PixelFormat.Format32bppArgb);

        return f;
      }
      Bitmap bmp = new Bitmap(f.Width, f.Height, PixelFormat.Format32bppArgb);
      BitmapData bd = bmp.LockBits(new Rectangle(0, 0, f.Width, f.Height), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);

      uint* line = (uint*)bd.Scan0;
      int delta = bd.Stride >> 2;
      for (int i = 0; i < f.Width * f.Height; i++) line[i] = 0;
      int header;

      int xBase = xCenter - 0x200;
      int yBase = (yCenter + f.Height) - 0x200;

      if (!flip) {
        line += xBase;
        line += yBase * delta;

        while ((header = bin.ReadInt32()) != 0x7FFF7FFF) {
          header ^= DoubleXor;

          uint* cur = line + ((((header >> 12) & 0x3FF) * delta) + ((header >> 22) & 0x3FF));
          uint* end = cur + (header & 0xFFF);
          while (cur < end)
            *cur++ = HueHelper.Color16To32(palette[bin.ReadByte()]);
        }
      } else {
        line -= xBase - f.Width + 1;
        line += yBase * delta;

        while ((header = bin.ReadInt32()) != 0x7FFF7FFF) {
          header ^= DoubleXor;

          uint* cur = line + ((((header >> 12) & 0x3FF) * delta) - ((header >> 22) & 0x3FF));
          uint* end = cur - (header & 0xFFF);

          while (cur > end)
            *cur-- = HueHelper.Color16To32(palette[bin.ReadByte()], true);
        }

        xCenter = (short)(f.Width - xCenter);
      }

      bmp.UnlockBits(bd);

      f.Center = new Point(xCenter, yCenter);
      f.Bitmap.Dispose();
      f.Bitmap = bmp;
      return f;
    }

    unsafe internal void SaveUOP(BinaryWriter bin) {
      Palette pp = new Palette();
      pp.bmp.Add(Bitmap);
      pp.Convert();
      Dictionary<ushort, ushort> pal = new Dictionary<ushort, ushort>();
      for (ushort i = 0; i < pp.pal.Count; i++) {
        var v=HueHelper.Color32To16((uint)pp.pal[i].ToArgb());
        bin.Write(v);
        //Console.WriteLine("pal: {0:X} {1:X}", v, (uint)pp.pal[i].ToArgb());
        pal[v] = i;
      }
      for (int i = pp.pal.Count; i < 256; i++) {
        bin.Write((short)0);
      }
      Bitmap = pp.bmp[0];
      bin.Write((short)Center.X);
      bin.Write((short)Center.Y);
      bin.Write((ushort)Width);
      bin.Write((ushort)Height);
      if (Width==0 || Height == 0) {
     //   Console.WriteLine("empty frame");
        bin.Write(0x7FFF7FFF);
        return;
      }
      BitmapData bd = Bitmap.LockBits(new Rectangle(0, 0, Width, Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
      uint* line = (uint*)bd.Scan0;
      int delta = bd.Stride >> 2;

      // offx<<22+offy<<12+len ;

      for (int y = 0; y < Height; y++) {
        int x = 0;
        while (x < Width) {
          var idx = x + y * Width;
          if (line[idx] == 0) {
            x++;
            continue; //transparent
          }
          int l = 1;
          while (line[idx + l] != 0 && l + x < Width) l++; //get the len
          int tx = x - Center.X + 0x200; // 0 --> Center.X -0x200
          int ty = y - Center.Y - Height + 0x200;
          int header = (((tx & 0x3ff) << 22) | ((ty & 0x3ff) << 12) | (l & 0xfff));
          header ^= DoubleXor;
          bin.Write(header);
          for (int k = 0; k < l; k++) {
            var c = HueHelper.Color32To16(line[k + x + y * Width]);
            byte b = 0;
            if (pal.ContainsKey(c)) {
              b = (byte)pal[c];
            } else {
              Console.WriteLine("{0}x{1} col {2:X} {3:X} not in palette ", x + k, y, c, line[k + x + y * Width]);
              return;
            }
            bin.Write(b);
          }
          x += l;
        }
      }
      Bitmap.UnlockBits(bd);
      bin.Write(0x7FFF7FFF);
    }



  }


}
