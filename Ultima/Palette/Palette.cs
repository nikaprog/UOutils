using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using SimplePaletteQuantizer.Helpers;
using SimplePaletteQuantizer.Quantizers;
using SimplePaletteQuantizer.Quantizers.DistinctSelection;

namespace Ultima {
  internal class Palette {
    IColorQuantizer icq = new DistinctSelectionQuantizer();
    public List<Color> pal = new List<Color>();
    public List<Bitmap> bmp = new List<Bitmap>();
    public Palette() {
      icq.Prepare(null);
    }
    internal unsafe void Convert() {
      for (int ix = 0; ix < bmp.Count; ix++) {
        Bitmap b = bmp[ix];
        if (b.Height == 0) continue;
        if (b.Width == 0) continue;
        BitmapData bd = b.LockBits(new Rectangle(0, 0, b.Width, b.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
        uint* line = (uint*)bd.Scan0;
        int delta = bd.Stride >> 2;

        for (int y = 0; y < b.Height; y++) {
          int x = 0;
          while (x < b.Width) {
            var idx = x + y * b.Width;
            if (line[idx] == 0) {
              x++;
              continue; //transparent
            }
            int l = 1;
            while (line[idx + l] != 0 && l + x < b.Width) l++; //get the len
            for (int k = 0; k < l; k++) {
              var cc = HueHelper.Color32To32(line[k + x + y * b.Width]);
              var c = Color.FromArgb((int)cc);
              if (!pal.Contains(c)) pal.Add(c);
              icq.AddColor(c, x, y);
            }
            x += l;
          }
        }
        b.UnlockBits(bd);
      }

      if (icq.GetColorCount() <= 256) {
        //use existing palette
      } else {
        Console.WriteLine("Pal colors {0}", pal.Count);
        pal = icq.GetPalette(256);
        for (int x = 0; x < bmp.Count; x++) {
          for (int i = 0; i < bmp[x].Width; i++) {
            for (int j = 0; j < bmp[x].Height; j++) {
              Color c = bmp[x].GetPixel(i, j);
              int k = c.ToArgb();
              k = (int)HueHelper.Color32To32((uint)k);
              c = Color.FromArgb(k);
              int ix = icq.GetPaletteIndex(c, i, j);
              bmp[x].SetPixel(i, j, pal[ix]);
            }
          }
        }
      }
      icq.Finish();
    }

  }
}