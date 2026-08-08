// // Nika 7/2/2019
// //
// //
using System;
using System.Drawing;
using System.Drawing.Imaging;
using Ultima.Helpers;

namespace Ultima {
    public class BitmapHash {
        Bitmap bm;
        int hash;
        public BitmapHash(Bitmap b) {
            bm = b;
            genhash();
        }
        public override bool Equals(object obj) {
            var item = obj as BitmapHash;
            //Console.//WriteLine("e");            
            if (item.hash != hash) return false;
            //Console.//WriteLine("1");            
            if (item.bm.Width != bm.Width) return false;
            //Console.//WriteLine("2");            
            if (item.bm.Height != bm.Height) return false;
            //Console.//WriteLine("3");            
            var a = item.bm.ToArray(PixelFormat.Format32bppArgb);//System.Drawing.Imaging.PixelFormat.Format32bppArgb
      var b = bm.ToArray(PixelFormat.Format32bppArgb);
            if (a.Length != b.Length) return false;
            //Console.//WriteLine("4");            
            for (int i = 0; i < a.Length; i++) if (a[i] != b[i]) return false;
            //Console.//WriteLine("5");            
            return true;
        }
        void genhash() {
            var r = bm.ToArray(PixelFormat.Format32bppArgb);
            unchecked {
                hash = 17;
                foreach (var element in r) {
                    hash = hash * 31 + element;
                }
            }
            hash += bm.Width * bm.Height;
        }
        public override int GetHashCode() {
            return hash;
        }
    }
}
