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
using System.IO;

namespace FiddlerControls {
  internal class Tiff {
    /*not available in mono
    internal static void Write(string FileName, Bitmap bit) {
      if (bit != null)
        bit.Save(FileName, ImageFormat.Tiff);

      var stream = new FileStream(FileName, FileMode.Create);
      var encoder = new System.Windows.Media.Imaging.TiffBitmapEncoder();
      var myTextBlock = new TextBlock();
      myTextBlock.Text = "created by UOfiddler";
      encoder.Compression = TiffCompressOption.Zip;
      encoder.Frames.Add(BitmapFrame.Create(image));
      encoder.Save(stream);
    }*/
    internal static void Write(string FileName, Bitmap bit) {
      if (bit != null)
        bit.Save(FileName, ImageFormat.Tiff);
    }
  }
}