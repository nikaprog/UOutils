using System;
using System.Collections.Generic;
using System.Drawing;
using Ultima;

namespace Region_Editor
{
    public class Cache {
        Dictionary<int, Bitmap> TileCache = new Dictionary<int, Bitmap>();
        private Scaling _scale = Scaling.ScaleP10;


        public Cache(Scaling scale30 = Scaling.ScaleP10) {
            Scale = scale30;
        }

        public Scaling Scale {
            get { return _scale; }
            set {
                if (value == _scale) return;
                _scale = value;
                TileCache.Clear();
            }
        }
        public Bitmap GetTile(int id) {
            if (TileCache.ContainsKey(id))
                return TileCache[id];
            else
                return _GetTile(id);
        }

        private Bitmap _GetTile(int id) {
            Bitmap bmp;
            if (!Art.IsValidLand(id)) bmp = null;
            else bmp = Art.GetLand(id);

            if (bmp == null) {
                bmp = new Bitmap(44, 44);
                Graphics g = Graphics.FromImage(bmp);
                g.Clear(Color.Black);
                g.Dispose();
            }

            bmp = RotateTile(bmp, -45, (int)Scale, (int)Scale);
            TileCache.Add(id, bmp);
            return bmp;
        }

        private Bitmap RotateTile(Bitmap b, float angle, int width, int height) {
            Bitmap bmp = new Bitmap(44, 44);
            Graphics g = Graphics.FromImage(bmp);

            g.TranslateTransform((float)b.Width / 2, (float)b.Height / 2);
            g.RotateTransform(angle);
            g.TranslateTransform(-(float)b.Width / 2, -(float)b.Height / 2);
            g.DrawImage(b, 0, 0, 44, 44);
            g.Dispose();

            Bitmap newBmp = new Bitmap(width, height);
            g = Graphics.FromImage(newBmp);
            g.ScaleTransform((1.0f * width) / 30, (1.0f * height) / 30);

            g.DrawImage(bmp, 0, 0, new RectangleF(6, 7, 30, 30), GraphicsUnit.Pixel);
            g.Dispose();

            return newBmp;
        }

        Dictionary<int, Brush> BrushCache = new Dictionary<int, Brush>();
        public Brush GetBrush(ushort id) {

            if (BrushCache.ContainsKey(id))
                return BrushCache[id];

            short col = Ultima.RadarCol.GetLandColor(id);
            Brush brush = new SolidBrush(Color.FromArgb(((col >> 10) & 0x1f) << 3, ((col >> 5) & 0x1f) << 3, (col & 0x1f) << 3));
            BrushCache[id] = brush;
            return brush;

        }
    }
}