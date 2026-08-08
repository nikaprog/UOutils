using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace Ultima.Helpers
{
    public static class Extensions
    {
        public static byte[] ToArray(this Bitmap bmp, PixelFormat? format = null)
        {
            if (bmp == null)
            {
                throw new ArgumentNullException(nameof(bmp));
            }

            var rect = new Rectangle(0, 0, bmp.Width, bmp.Height);
            var data = bmp.LockBits(rect, ImageLockMode.ReadOnly, format ?? bmp.PixelFormat);
            try
            {
                var size = data.Stride * bmp.Height;
                var buffer = new byte[size];
                Marshal.Copy(data.Scan0, buffer, 0, size);
                return buffer;
            }
            finally
            {
                bmp.UnlockBits(data);
            }
        }



    /**
     * Trim transparent space of the image
     * x and y are left and top trimed off or the position where the new image would be placed in the old
     */
    public static Bitmap Trim(this Bitmap bmp, out int x, out int y) {
      if (bmp == null) { throw new ArgumentNullException(nameof(bmp)); }

      int top = bmp.Height;
      int bottom = 0;
      int left = bmp.Width;
      int right = 0;
      for (int px = 0; px < bmp.Width; px++) {
        for (int py = 0; py < bmp.Height; py++) {
          var pp = bmp.GetPixel(px, py);
          //Console.WriteLine("{0} {1} {2} {3}", px, py, pp,pp.A);
          if (pp.A!=0) {
            if (px > right) right = px;
            if (px < left) left = px;
            if (py > bottom) bottom = py;
            if (py < top) top = py;
          }
        }
      }

      x = left;
      y = top;

      Rectangle ca=new Rectangle(x,y,right-left+1,bottom-top+1);
      return bmp.Clone(ca, bmp.PixelFormat);


    }

    static readonly SHA256Managed Sha256 = new SHA256Managed();
        public static byte[] ToSha256(this byte[] buffer)
        {
            return Sha256.ComputeHash(buffer);
        }
    }
}
