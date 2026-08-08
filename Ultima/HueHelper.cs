// // Nika 1/3/2021
// //
// // The alpha is not used by classic uo it seems, i'll will use it to be able to keep transparant images while transfering between 16 and 32 bit
using System;
namespace Ultima {
  public class HueHelper {
    //from classicuo hueshelper
    private static readonly byte[] _table = new byte[32]
{
            0x00, 0x08, 0x10, 0x18, 0x20,
            0x29, 0x31, 0x39, 0x41,
            0x4A, 0x52, 0x5A, 0x62, 0x6A,
            0x73, 0x7B, 0x83, 0x8B,
            0x94, 0x9C, 0xA4, 0xAC, 0xB4,
            0xBD, 0xC5, 0xCD, 0xD5,
            0xDE, 0xE6, 0xEE, 0xF6, 0xFF
};

    //based on classicuo artloader
    //translate uo color to rgb
    public static uint Color16To32(ushort c, bool noAlpha = false) {
      //top bit alpha?
      uint res = 0;
      res |= (uint)(_table[(c >> 10) & 0x1F] << 16);
      res |= (uint)(_table[(c >> 5) & 0x1F] << 8);
      res |= _table[c & 0x1F];
      if (noAlpha) res |= 0xff000000;
      else res |= (((c & 0x8000) != 0) ? 0xff_00_00_00 : 0);
      return res;
    }
    //translate rgb to uo color
    public static ushort Color32To16(uint c, bool noAlpha = false) {

      var b = (c >> 3) & 0x1f;
      var g = (c >> 11) & 0x1f;
      var r = (c >> 19) & 0x1f;
      var a = (c >> 31) != 0;
      if (noAlpha) a = true;
      return (ushort)((r << 10) + (g << 5) + b + (a ?  0x8000:0));
    }
    //round rgb to uo color
    public static uint Color32To32(uint c) {
      return Color16To32(Color32To16(c));
    }

    public static uint HueToColorR(uint hue) {
      return ((hue >> 16) & 0xff);
    }

    public static uint HueToColorG(uint hue) {
      return ((hue >> 8) & 0xff);
    }

    public static uint HueToColorB(uint hue) {
      return ((hue >> 0) & 0xff);
    }

  }
}
