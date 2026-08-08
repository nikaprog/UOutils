/***************************************************************************
 *
 * $Author: Turley
 * 
 * "THE BEER-WARE LICENSE"
 * As long as you retain this notice you can do whatever you want with 
 * this stuff. If we meet some day, and you think this stuff is worth it,
 * you can buy me a beer in return.
 *
 ***************************************************************************/

using System;
using System.Drawing;
using System.Drawing.Imaging;

namespace WinControls
{
  public static class Utils {

    public static Font FontLabel  = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0))); //Label
    public static Font FontToolStripStatusLabel = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0))); //ToolStripStatusLabel
    public static Font FontToolStripLabel = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0))); //ToolStripLabel



    /// <summary>
    /// Converts string to int with Hex recognition
    /// </summary>
    /// <param name="text">string to parse</param>
    /// <param name="result">out result</param>
    /// <param name="min">minvalue</param>
    /// <param name="max">maxvalue</param>
    /// <returns>bool could convert and between min/max</returns>
    public static bool ConvertStringToInt(string text, out int result, int min, int max) {
      bool candone;
      if (text.Contains("0x")) {
        string convert = text.Replace("0x", "");
        candone = int.TryParse(convert, System.Globalization.NumberStyles.HexNumber, null, out result);
      } else
        candone = int.TryParse(text, System.Globalization.NumberStyles.Integer, null, out result);

      if ((result > max) || (result < min))
        candone = false;

      return candone;
    }

    /// <summary>
    /// Converts string to int with Hex recognition
    /// </summary>
    /// <param name="text">string to parse</param>
    /// <param name="result">out result</param>
    /// <returns>bool could convert</returns>
    public static bool ConvertStringToInt(string text, out int result) {
      bool candone;
      if (text.Contains("0x")) {
        string convert = text.Replace("0x", "");
        candone = int.TryParse(convert, System.Globalization.NumberStyles.HexNumber, null, out result);
      } else
        candone = int.TryParse(text, System.Globalization.NumberStyles.Integer, null, out result);
      return candone;
    }

    //convert bmp to alpha variant full black and full white are considered transparent
    public static unsafe Bitmap ConvertBmp(Bitmap bmp) {
      BitmapData bd = bmp.LockBits(new Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
      uint* line = (uint*)bd.Scan0;
      int delta = bd.Stride >> 2;

      Bitmap bmpnew = new Bitmap(bmp.Width, bmp.Height, PixelFormat.Format32bppArgb);
      BitmapData bdnew = bmpnew.LockBits(new Rectangle(0, 0, bmpnew.Width, bmpnew.Height), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);

      uint* linenew = (uint*)bdnew.Scan0;
      int deltanew = bdnew.Stride >> 2;
      for (int i = 0; i < bmpnew.Width * bmpnew.Height; i++) linenew[i] = 0;
      for (int Y = 0; Y < bmp.Height; ++Y, line += delta, linenew += deltanew) {
        uint* cur = line;
        uint* curnew = linenew;
        for (int X = 0; X < bmp.Width; ++X) {
          if ((cur[X] != 0xff_00_00_00) && (cur[X] != 0xff_ff_ff_ff)) //True Black/White
            curnew[X] = cur[X];
        }
      }
      bmp.UnlockBits(bd);
      bmpnew.UnlockBits(bdnew);
      return bmpnew;
    }


    //white as background, and an extra color, black seems to not work
    public static unsafe Bitmap ConvertBmpAnim(Bitmap bmp, int Red, int Green, int Blue) {
      //Extra background
      int ExtraBack;
      ExtraBack = (int)((Red) * 0x10000 + (Green) * 0x100 + (Blue) + 0xff_00_00_00);
      //
      BitmapData bd = bmp.LockBits(new Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
      uint* line = (uint*)bd.Scan0;
      int delta = bd.Stride >> 2;

      Bitmap bmpnew = new Bitmap(bmp.Width, bmp.Height, PixelFormat.Format32bppArgb);
      BitmapData bdnew = bmpnew.LockBits(new Rectangle(0, 0, bmpnew.Width, bmpnew.Height), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);

      uint* linenew = (uint*)bdnew.Scan0;
      int deltanew = bdnew.Stride >> 2;
      for (int i = 0; i < bmpnew.Width * bmpnew.Height; i++) linenew[i] = 0;
      for (int Y = 0; Y < bmp.Height; ++Y, line += delta, linenew += deltanew) {
        uint* cur = line;
        uint* curnew = linenew;
        for (int X = 0; X < bmp.Width; ++X) {
          //My Soulblighter Modification
          // Convert color 0,0,0 to 0,0,8
          if ((cur[X] == 0xff_00_00_00)) curnew[X] = 0xff_00_00_08;
          if ((cur[X] != 0xff_ff_ff_ff && cur[X] != ExtraBack && cur[X] > 0xff_00_00_00)) //True White == BackGround
            curnew[X] = cur[X];
          //End of Soulblighter Modification
        }
      }
      bmp.UnlockBits(bd);
      bmpnew.UnlockBits(bdnew);
      return bmpnew;
    }

    //white is transparent plus extra color plus 0xff_a8_a8_a8(?)
    public static unsafe Bitmap ConvertBmpAnimCV5(Bitmap bmp, int Red, int Green, int Blue) {
      //Extra background
      int ExtraBack;
      ExtraBack = (Red) * 1024 + (Green) * 32 + (Blue) + 32768;
      //
      BitmapData bd = bmp.LockBits(new Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
      uint* line = (uint*)bd.Scan0;
      int delta = bd.Stride >> 2;

      Bitmap bmpnew = new Bitmap(bmp.Width, bmp.Height, PixelFormat.Format32bppArgb);
      BitmapData bdnew = bmpnew.LockBits(new Rectangle(0, 0, bmpnew.Width, bmpnew.Height), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);

      uint* linenew = (uint*)bdnew.Scan0;
      int deltanew = bdnew.Stride >> 2;
      for (int i = 0; i < bmpnew.Width * bmpnew.Height; i++) linenew[i] = 0; //initialize to transparent
      for (int Y = 0; Y < bmp.Height; ++Y, line += delta, linenew += deltanew) {
        uint* cur = line;
        uint* curnew = linenew;
        for (int X = 0; X < bmp.Width; ++X) {
          //My Soulblighter Modification
          // Convert color 0,0,0 to 0,0,8
          if ((cur[X] == 0xff_00_00_00))
            curnew[X] = 0xff_00_00_08;
          //extra color 54965==0xd6b5 1 0x15 0x15 0x15 -> assume it is 0xff_a8_a8_a8
          if ((cur[X] != 0xff_ff_ff_ff && cur[X] != 0xff_a8_a8_a8 && cur[X] != ExtraBack & cur[X] > 0xff_00_00_00)) //True White == BackGround
            curnew[X] = cur[X];
          //End of Soulblighter Modification
        }
      }
      bmp.UnlockBits(bd);
      bmpnew.UnlockBits(bdnew);
      return bmpnew;
    }

    public static unsafe Bitmap ConvertBmpAnimKR(Bitmap bmp, int Red, int Green, int Blue) {
      //Extra background
      int ExtraBack;
      ExtraBack = (Red / 8) * 1024 + (Green / 8) * 32 + (Blue / 8) + 32768;
      //
      BitmapData bd = bmp.LockBits(new Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
      uint* line = (uint*)bd.Scan0;
      int delta = bd.Stride >> 2;

      Bitmap bmpnew = new Bitmap(bmp.Width, bmp.Height, PixelFormat.Format32bppArgb);
      BitmapData bdnew = bmpnew.LockBits(new Rectangle(0, 0, bmpnew.Width, bmpnew.Height), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);

      uint* linenew = (uint*)bdnew.Scan0;
      int deltanew = bdnew.Stride >> 2;
      for (int i = 0; i < bmpnew.Width * bmpnew.Height; i++) linenew[i] = 0; //initialize to transparent
      for (int Y = 0; Y < bmp.Height; ++Y, line += delta, linenew += deltanew) {
        uint* cur = line;
        uint* curnew = linenew;
        for (int X = 0; X < bmp.Width; ++X) {
          //if (cur[X] != 53235)
          //{
          // Convert back to RGB
          uint BlueTemp = cur[X] & 0xff;
          uint GreenTemp = (cur[X] >> 8) & 0xff;
          uint RedTemp = (cur[X] >> 16) & 0xff;
          // remove green colors
          if (GreenTemp > BlueTemp && GreenTemp > RedTemp && GreenTemp > 80)
            cur[X] = 0xff_ff_ff_ff;
          //}

          //My Soulblighter Modification
          // Convert color 0,0,0 to 0,0,8
          if ((cur[X] == 0xff_00_00_00))
            curnew[X] = 0xff_00_00_08;
          if ((cur[X] != 0xff_ff_ff_ff && cur[X] != 0xff_a8_a8_a8 && cur[X] != ExtraBack & cur[X] > 0xff_00_00_00)) //True White == BackGround
            curnew[X] = cur[X];
          //End of Soulblighter Modification
        }
      }
      bmp.UnlockBits(bd);
      bmpnew.UnlockBits(bdnew);
      return bmpnew;
    }
  }

    public class MyEventArgs : EventArgs
    {
        public enum TYPES
        {
            COMMON = 0,
            FORCERELOAD
        }
        public TYPES Type { get; private set; }
        public MyEventArgs() { Type = TYPES.COMMON; }
        public MyEventArgs(TYPES type) { Type = type; }
    }
}




