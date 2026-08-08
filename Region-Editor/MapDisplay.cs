using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Ultima;

namespace Region_Editor
{
    public enum Scaling :int
     {
    ScaleM8 = -8,
    ScaleM6 = -6,
    ScaleM4 = -4,
    ScaleM2 = -2,
    ScaleP1 = 1,
        ScaleP2=2,
        ScaleP3=3,
        ScaleP4=4,
        ScaleP5=5,
        ScaleP10=10,
        ScaleP20=20,
        ScaleP30=30
    }

    public static class Scaling_Extensions {

    public static Scaling[] Values() {
      Scaling[] v = (Scaling[])Enum.GetValues(typeof(Scaling));
      return v.OrderBy(x => x).ToArray();
    }

    public static Scaling Next(this Scaling scale) {
     
      Scaling[] v = Values();
     
      int i = Array.IndexOf<Scaling>(v, scale);
      if (i == -1) return v[0]; //not found, return something valid
      if (i == v.Length - 1) return scale; //at last
      Console.WriteLine("Next {0} {1}", scale, v[i + 1]);
      return v[i + 1];
    }
        public static Scaling Prev(this Scaling scale) {
      Scaling[] v = Values();
      int i = Array.IndexOf<Scaling>(v, scale);
            if (i == -1) return v[0]; //not found, return something valid
            if (i == 0) return scale; //at first
            return v[i - 1];
        }
    }

  public class MapDisplay : PictureBox
  {
    private Point _Upper_Coordinate = new Point(0, 0);
    private Point _Hover_Coordinate = new Point(0, 0);

    private Rectangle _HighlightedArea = new Rectangle(0, 0, 0, 0);
    private List<Rectangle> _HighlightedRegion = new List<Rectangle>();

    private Cache cache = new Cache();

    [Bindable(true), Category("Behavior"), DefaultValue(typeof(Point), "0,0"), Description("The coordinate of the UO map in the upper left corner.")]
    public Point Upper_Coordinate
    {
      get { return _Upper_Coordinate; }
      set
      {
        if (_Upper_Coordinate == value) return;
        _Upper_Coordinate = value;
        Invalidate();
      }
    }

    [Category("Action"), Description("Occurs when the user moves the mouse over a new coordinate")]
    public event EventHandler HoverCoordinatedChanged;

    [Bindable(true), Category("Behavior"), DefaultValue(typeof(Point), "0,0"), Description("The coordinate of the UO map that the user is hovering over.")]
    public Point Hover_Coordinate
    {
      get { return _Hover_Coordinate; }
    }

    [Bindable(true), Category("Behavior"), DefaultValue(typeof(Scaling), "Full"), Description("The scale at which the map should be displayed.")]
    public Scaling MapScale
    {
      get { return cache.Scale; }
      set
      {
        if (cache.Scale == value) return;

        cache.Scale = value;
        Invalidate();
      }
    }

    internal void Zoom(int x, int y, Scaling scale) {
      Console.WriteLine("{0} {1}", MapScale, scale);
      var s = (int)MapScale;

      var px = _Upper_Coordinate.X + x / s;
      var py = _Upper_Coordinate.Y + y / s;
      if (s < 0) {
        px = _Upper_Coordinate.X + x * -s;
        py = _Upper_Coordinate.Y + y * -s;

      }
      MapScale = scale;

      // if (delta > 0 && MapScale!=Scaling.Scale30) MapScale++;
      // if (delta < 0 && MapScale!=Scaling.Scale1) MapScale--;
      s = (int)MapScale;
      var nx = _Upper_Coordinate.X + x / s;
      var ny = _Upper_Coordinate.Y + y / s;
      if (s < 0) {
        nx = _Upper_Coordinate.X + x * -s;
        ny = _Upper_Coordinate.Y + y * -s;
      }
      _Upper_Coordinate.X -= nx - px;
      _Upper_Coordinate.Y -= ny - py;

      Invalidate();
    }


    public int TileWidth { get {
        int scale = (int)MapScale;
        if (scale > 0) return Width / scale;
        return  Width * -scale;
      } }

    [Bindable(true), Category("Behavior"), DefaultValue(typeof(Rectangle), "0,0,0,0"), Description("The area of the UO map that the user has highlighted.")]
    public Rectangle HighlightedArea
    {
      get { return _HighlightedArea; }
      set
      {
        _HighlightedArea = value;
        LeftMousePressed = false;
        HighlightBegin = new Point(_HighlightedArea.X, _HighlightedArea.Y);
        HighlightEnd = new Point(_HighlightedArea.X + _HighlightedArea.Width, _HighlightedArea.Y + _HighlightedArea.Height);
      }
    }

    public List<Rectangle> HighlightedRegion
    {
      get { return _HighlightedRegion; }
      set
      {
        _HighlightedRegion = value;
      }
    }

    //private Dictionary<Rectangle,Point> MapCoordinates = new Dictionary<Rectangle,Point>();

    private bool LeftMousePressed = false;
    private Point HighlightBegin = new Point(-1, -1);
    private Point HighlightEnd = new Point(-1, -1);
    private Point LastClicked = new Point(-1, -1);




    private Point doScroll;
    private Point scrollStart;
    private short _step = 1;

    //number of tiles on screen
    //public int TileWidth { get { return _TileWidth; } }

    public MapDisplay()
    {
      SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
      SetStyle(ControlStyles.UserMouse, true);
      SetStyle(ControlStyles.UserPaint, true);
      SetStyle(ControlStyles.SupportsTransparentBackColor, false);

      TabStop = false;
    }

    Point ScreenToMap(Point p)
    {
      Point r;
      int scale = (int)MapScale;
      if (Parameters.CurrentMap == null) return new Point(-1, -1);
      r.X = p.X / scale + _Upper_Coordinate.X;
      r.Y = p.Y / scale + _Upper_Coordinate.Y;
      if (scale < 0) {
        r.X= p.X * -scale + _Upper_Coordinate.X;
        r.Y = p.Y * -scale + _Upper_Coordinate.Y;
      }
      if (r.X < 0) return new Point(-1, -1);
      if (r.Y < 0) return new Point(-1, -1);
      if (r.X >= Parameters.CurrentMap.Width) return new Point(-1, -1);
      if (r.Y >= Parameters.CurrentMap.Height) return new Point(-1, -1);
      return r;
    }

    readonly Brush region_brush = new SolidBrush(Color.FromArgb(100, Color.LightBlue));
    readonly Brush select_highlight = new SolidBrush(Color.FromArgb(100, Color.Yellow));
    readonly Brush region_highlight = new SolidBrush(Color.FromArgb(100, Color.Red));
    protected override void OnPaint(PaintEventArgs pe)
    {
      base.OnPaint(pe);
      RegionEditor re = Parent as RegionEditor;
      if (Parameters.CurrentMap == null) return;

      TileMatrix matrix = Parameters.CurrentMap.Tiles;

      int ScaledSize = (int)MapScale;
      pe.Graphics.Clear(Color.Black);

      Tile reftile = matrix.GetLandTile(_Upper_Coordinate.X + TileWidth / 2, _Upper_Coordinate.Y + TileWidth / 2);
    
        var font = DefaultFont;
      if (ScaledSize<20)  font=new Font(font.FontFamily, font.Size-2.0f,font.Style, font.Unit);

      int step = 1;
      if (ScaledSize < 0) step = -ScaledSize;
      for (int x = 0; x < TileWidth; x+=step)
      {
        for (int y = 0; y < TileWidth; y+=step)
        {
          int upperX = x * ScaledSize;
          int upperY = y * ScaledSize;
          Rectangle area = new Rectangle(upperX, upperY, ScaledSize, ScaledSize);
          if (ScaledSize<0) {
            upperX = x / -ScaledSize;
            upperY = y / -ScaledSize;
            area = new Rectangle(upperX, upperY, 1, 1);
          } 

          Tile lt = matrix.GetLandTile(_Upper_Coordinate.X + x, _Upper_Coordinate.Y + y);
          if (re.ShowHeigth )
          { /*
            int dz = reftile.Z - lt.Z;
            int r = dz * 5;
            int gr = (256 * 20 + dz * 20) % 256;
            int b = 255 - dz * 5;
            if (r > 255) r = 255;
            if (r < 0) r = 0;

            if (b > 255) b = 255;
            if (b < 0) b = 0;
            */
            int r = 0;
            int gr = 0;
            int b = 0;
            int z = lt.Z + 128;
            z = ((z >> 1) ^ z);
            /*
            if ((z & 0x01) !=0) r += 32;
            if ((z & 0x02) ==0) b += 32;
            if ((z & 0x04) == 0) gr += 64;
            if ((z & 0x08) != 0) r += 64;
            if ((z & 0x10) == 0) b += 64;
            if ((z & 0x20) == 0) gr += 128;
            if ((z & 0x40) != 0) r += 128;
            if ((z & 0x80) == 0) b += 128; 
            */
            r = ((z >> 4) & 0xf) * 16;
            //r = ((z >> 5) & 0x7) * 16;

            if ((z & 0x40) == 0) b = ((z >> 2) & 0xf) * 16;
            else b = (15 - ((z >> 2) & 0xf)) * 16;

            if ((z & 0x4) == 0) gr = (z & 0x3) * 16;
            else gr = (3 - (z & 0x3)) * 16;
            r += 0;
            b += 0;
            gr += 96;

            var cc = Color.FromArgb(r, gr, b);
            using (Brush brush = new SolidBrush(cc)) { pe.Graphics.FillRectangle(brush, area); }
            if (ScaledSize > 5) pe.Graphics.DrawString(String.Format("{0}", lt.Z), font, Brushes.Black, area);

          }
          else
          {
            if (ScaledSize > 5)
            {
              Bitmap bmp = cache.GetTile(lt.ID);
              if (bmp != null)
              {
                pe.Graphics.DrawImage(bmp, upperX, upperY);
              }
            }
            else
            {
              Brush brush = cache.GetBrush(lt.ID);
              pe.Graphics.FillRectangle(brush, area);
            }

          }
        }
      }


      int w1 = 0;
      int w2 = 0;
      if (ScaledSize >= 4) w1 = 1;
      if (ScaledSize > 10) w1 = 3;
      if (ScaledSize > 10) w2 = 1;
      if (w1>0)
      {
        for (int x = 0; x < TileWidth; x++)
        {
          for (int y = 0; y < TileWidth; y++)
          {
            int upperX = x * ScaledSize;
            int upperY = y * ScaledSize;
            Rectangle area = new Rectangle(upperX, upperY, ScaledSize, ScaledSize);
            if (ScaledSize < 0) {
               upperX =  x / -ScaledSize;
               upperY =  y / -ScaledSize;
               area = new Rectangle(upperX, upperY, 1, 1);

            }
            Tile lt = matrix.GetLandTile(_Upper_Coordinate.X + x, _Upper_Coordinate.Y + y);
            Tile tt;


            if (re.FoldLines)
              using (var p1 = new Pen(Color.FromArgb(255, Color.YellowGreen)))
              {
                var p2 = new Pen(Color.FromArgb(255, Color.Yellow));
                p1.Width = w1;
                if (w2>0) p2.Width = w2;
                var t00 = matrix.GetLandTile(_Upper_Coordinate.X + x - 1, _Upper_Coordinate.Y + y - 1);
                var t01 = matrix.GetLandTile(_Upper_Coordinate.X + x - 1, _Upper_Coordinate.Y + y - 0);
                var t02 = matrix.GetLandTile(_Upper_Coordinate.X + x - 1, _Upper_Coordinate.Y + y + 1);
                var t10 = matrix.GetLandTile(_Upper_Coordinate.X + x - 0, _Upper_Coordinate.Y + y - 1);
                var t11 = matrix.GetLandTile(_Upper_Coordinate.X + x - 0, _Upper_Coordinate.Y + y - 0);
                var t12 = matrix.GetLandTile(_Upper_Coordinate.X + x - 0, _Upper_Coordinate.Y + y + 1);
                var t20 = matrix.GetLandTile(_Upper_Coordinate.X + x + 1, _Upper_Coordinate.Y + y - 1);
                var t21 = matrix.GetLandTile(_Upper_Coordinate.X + x + 1, _Upper_Coordinate.Y + y - 0);
                var t22 = matrix.GetLandTile(_Upper_Coordinate.X + x + 1, _Upper_Coordinate.Y + y + 1);

                //only draw in your own square
                //  0000  
                //  0330
                //  0330
                //  0000
                //left side "band" flat strip 
                //if (t01.Z == t02.Z && t11.Z == t12.Z && t01.Z != t11.Z) {
                //   pe.Graphics.DrawLine(p1, upperX, upperY, upperX + 0, upperY + ScaledSize);
                //}
                if (t21.Z == t12.Z && (t11.Z != t12.Z || t22.Z != t12.Z))
                {
                  pe.Graphics.DrawLine(p1, upperX + ScaledSize, upperY, upperX + 0, upperY + ScaledSize);
                }
                if (t11.Z == t12.Z && (t11.Z != t21.Z || t11.Z != t02.Z))
                {
                  pe.Graphics.DrawLine(p1, upperX, upperY, upperX + 0, upperY + ScaledSize);
                }
                if (t11.Z == t21.Z && (t11.Z != t20.Z || t11.Z != t12.Z))
                {
                  pe.Graphics.DrawLine(p1, upperX, upperY, upperX + ScaledSize, upperY);
                }

                if (w2 > 0) if (t11.Z != t12.Z)
                {
                  if (t02.Z - t12.Z != t11.Z - t21.Z)
                  {
                    pe.Graphics.DrawLine(p2, upperX, upperY, upperX, upperY + ScaledSize);
                  }
                }

                if (w2 > 0) if (t12.Z != t21.Z)
                {
                  if (t12.Z - t11.Z != t22.Z - t21.Z)
                  {
                    pe.Graphics.DrawLine(p2, upperX + ScaledSize, upperY, upperX + 0, upperY + ScaledSize);
                  }
                }

                if (w2 > 0) if (t11.Z != t21.Z)
                {
                  if (t11.Z - t12.Z != t20.Z - t21.Z)
                  {
                    pe.Graphics.DrawLine(p2, upperX, upperY, upperX + ScaledSize, upperY);
                  }
                }

                /*
                if ( t11.Z == t12.Z && t11.Z != t01.Z && t11.Z!=t02.Z) {
                  pe.Graphics.DrawLine(p1, upperX, upperY, upperX + 0, upperY + ScaledSize);
                }
                if (t11.Z == t12.Z && t11.Z != t21.Z && t11.Z != t22.Z){
                  pe.Graphics.DrawLine(p1, upperX, upperY, upperX + 0, upperY + ScaledSize);
                }
                //top border 
                if (t11.Z == t21.Z && t11.Z != t20.Z && t11.Z != t10.Z) {
                   pe.Graphics.DrawLine(p1, upperX, upperY, upperX + ScaledSize, upperY + 0);
                }
                if (t11.Z == t21.Z && t11.Z != t22.Z && t11.Z != t12.Z)
                {
                   pe.Graphics.DrawLine(p1, upperX, upperY, upperX + ScaledSize, upperY + 0);
                }
                // flat going up/down
                if (t11.Z == t21.Z && t11.Z == t12.Z && t11.Z != t22.Z) {
                  pe.Graphics.DrawLine(p1, upperX + ScaledSize, upperY, upperX, upperY + ScaledSize);
                  pe.Graphics.DrawLine(p2, upperX + ScaledSize, upperY, upperX + ScaledSize, upperY + ScaledSize);
                  pe.Graphics.DrawLine(p2, upperX, upperY + ScaledSize, upperX + ScaledSize, upperY + ScaledSize);
                }
                if (t22.Z == t21.Z && t22.Z == t12.Z && t11.Z != t22.Z) {
                  pe.Graphics.DrawLine(p1, upperX + ScaledSize, upperY, upperX, upperY + ScaledSize);
                  pe.Graphics.DrawLine(p2, upperX , upperY, upperX, upperY + ScaledSize);
                  pe.Graphics.DrawLine(p2, upperX, upperY, upperX + ScaledSize, upperY );
                }
                //fold the other way  y is vertical!
                // xxx 
                // x01
                // x00
                if (t11.Z == t12.Z && t11.Z == t22.Z && t11.Z != t21.Z)
                {
                  pe.Graphics.DrawLine(p1, upperX, upperY, upperX, upperY + ScaledSize);
                  pe.Graphics.DrawLine(p1, upperX, upperY + ScaledSize, upperX + ScaledSize, upperY + ScaledSize);
                  pe.Graphics.DrawLine(p2, upperX, upperY + ScaledSize, upperX + ScaledSize, upperY);
                }
                // xxx
                // x00
                // x10
                if (t11.Z == t21.Z && t11.Z == t22.Z && t11.Z != t12.Z) {
                    pe.Graphics.DrawLine(p1, upperX, upperY, upperX + ScaledSize, upperY);
                    pe.Graphics.DrawLine(p1, upperX + ScaledSize, upperY, upperX + ScaledSize, upperY + ScaledSize);
                    pe.Graphics.DrawLine(p2, upperX + ScaledSize, upperY, upperX , upperY + ScaledSize);
                }
                */
              }
            if (re.HeightLines)
              using (var p1 = new Pen(Color.FromArgb(255, Color.Purple)))
              {
                p1.Width = w1;
                tt = matrix.GetLandTile(_Upper_Coordinate.X + x, _Upper_Coordinate.Y + y - 1);
                if (lt.Z - tt.Z >= Step || tt.Z - lt.Z >= Step) pe.Graphics.DrawLine(p1, area.Left, area.Top, area.Right, area.Top);

                tt = matrix.GetLandTile(_Upper_Coordinate.X + x, _Upper_Coordinate.Y + y + 1);
                if (lt.Z - tt.Z >= Step || tt.Z - lt.Z >= Step) pe.Graphics.DrawLine(p1, area.Left, area.Bottom, area.Right, area.Bottom);

                tt = matrix.GetLandTile(_Upper_Coordinate.X + x - 1, _Upper_Coordinate.Y + y);
                if (lt.Z - tt.Z >= Step || tt.Z - lt.Z >= Step) pe.Graphics.DrawLine(p1, area.Left, area.Top, area.Left, area.Bottom);

                tt = matrix.GetLandTile(_Upper_Coordinate.X + x + 1, _Upper_Coordinate.Y + y);
                if (lt.Z - tt.Z >= Step || tt.Z - lt.Z >= Step) pe.Graphics.DrawLine(p1, area.Right, area.Top, area.Right, area.Bottom);
              }

          }
        }

      }

      // foreach ()

      if (re.ShowRegions) if (Parameters.CurrentFacet != null) foreach (Region r in Parameters.CurrentFacet.Regions) {
          PaintRegion(r,pe);
        }



      foreach (Rectangle rect in _HighlightedRegion)
      {
        if (ScaledSize > 0) {
          int x = (rect.X - Upper_Coordinate.X) * ScaledSize;
          int y = (rect.Y - Upper_Coordinate.Y) * ScaledSize;
          pe.Graphics.FillRectangle(region_highlight, x, y, rect.Width * ScaledSize, rect.Height * ScaledSize);
        } else {
          int x = (rect.X - Upper_Coordinate.X) / -ScaledSize;
          int y = (rect.Y - Upper_Coordinate.Y) / -ScaledSize;
          pe.Graphics.FillRectangle(region_highlight, x, y, rect.Width /-ScaledSize, rect.Height /-ScaledSize);
        }
      }

      if (ScaledSize > 0) {
        pe.Graphics.FillRectangle(select_highlight,
        (HighlightedArea.X - Upper_Coordinate.X) * ScaledSize,
            (HighlightedArea.Y - Upper_Coordinate.Y) * ScaledSize,
        HighlightedArea.Width * ScaledSize,
            HighlightedArea.Height * ScaledSize);
      } else {
        pe.Graphics.FillRectangle(select_highlight,
        (HighlightedArea.X - Upper_Coordinate.X) / -ScaledSize,
            (HighlightedArea.Y - Upper_Coordinate.Y) / -ScaledSize,
        HighlightedArea.Width / -ScaledSize,
            HighlightedArea.Height / -ScaledSize);
      }
    }

    private void PaintRegion(Region r, PaintEventArgs pe) {
      int scaled = (int)MapScale;
        foreach (RegionArea ra in r.Area) {
        Rectangle rect = ra.Area;
        if (_HighlightedRegion.Contains(rect)) continue;
        if (HighlightedArea == rect) continue;
        if (scaled > 0) {
          int x = (rect.X - Upper_Coordinate.X) * scaled;
          int y = (rect.Y - Upper_Coordinate.Y) * scaled;
          pe.Graphics.FillRectangle(region_brush, x, y, rect.Width * scaled, rect.Height * scaled);
        } else {
          int x = (rect.X - Upper_Coordinate.X) / -scaled;
          int y = (rect.Y - Upper_Coordinate.Y) / -scaled;
          pe.Graphics.FillRectangle(region_brush, x, y, rect.Width / -scaled, rect.Height / -scaled);

        }
      }
      foreach (Region ri in r.Regions) PaintRegion(ri, pe);
     
    }






    protected override void OnDoubleClick(EventArgs e)
    {
      base.OnDoubleClick(e);

      if (Parent is RegionEditor)
        ((RegionEditor)Parent).GotoLocation(LastClicked.X, LastClicked.Y);
    }

    private bool isCtrl { get { return ModifierKeys == Keys.Control; } }
    private bool isShift { get { return ModifierKeys == Keys.Control; } }

   
    public short Step { get => _step; set { if (value < 1) _step = 1; else _step = value; } }
    protected override void OnMouseDown(MouseEventArgs e)
    {
      Point coord = new Point(-1, -1);

      //x  foreach(KeyValuePair<Rectangle,Point> kvp in MapCoordinates)
      //x  {
      //x      if(kvp.Key.Contains(e.Location))
      //x          coord = kvp.Value;
      //x  }
      coord = ScreenToMap(e.Location);

      LastClicked = coord;

      if (e.Button == System.Windows.Forms.MouseButtons.Left)
      {

        if (!isCtrl)
        {
          LeftMousePressed = true;

          if (HighlightBegin.X != -1 && isShift && coord.X != -1)
          {
            HighlightEnd = coord;
          }
          else
          {
            if (HighlightBegin.X != -1)
            {
              HighlightBegin = new Point(-1, -1);
              HighlightEnd = new Point(-1, -1);
              _HighlightedArea = new Rectangle(0, 0, 0, 0);
              Invalidate();
            }

            if (coord.X != -1)
            {
              HighlightBegin = coord;
            }
          }
        }
        else
        {
          doScroll = e.Location;
          scrollStart = Upper_Coordinate;
        }
      }

      if (HighlightBegin.X != -1 && HighlightEnd.X != -1)
      {
        Point start = new Point(HighlightBegin.X, HighlightBegin.Y);
        Point end = new Point(HighlightEnd.X, HighlightEnd.Y);
        FixPoints(ref start, ref end);
        _HighlightedArea = new Rectangle(start.X, start.Y, end.X - start.X + 1, end.Y - start.Y + 1);

        Invalidate();
      }
      if (e.Button == System.Windows.Forms.MouseButtons.Right) {
        if (Parent is RegionEditor re ) {
          re.SelectRegions(LastClicked.X, LastClicked.Y);
        }
      }
      base.OnMouseDown(e);
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
      LeftMousePressed = false;
      doScroll = new Point(-1, -1);
      base.OnMouseUp(e);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
      int scale = (int)MapScale;
      if (isCtrl && e.Button == System.Windows.Forms.MouseButtons.Left)
      {
        if (doScroll.X != -1)
        {
          var dx = e.Location.X - doScroll.X;
          var dy = e.Location.Y - doScroll.Y;
          if (scale > 0) {
            dx = dx / scale;
            dy = dy / scale;
          } else {
            dx = dx * -scale;
            dy = dy * -scale;
          }
          var p = scrollStart; //to avoid scaling problems
          p.X -= dx;
          p.Y -= dy;
          var kx = p.X - Upper_Coordinate.X;
          var ky = p.Y - Upper_Coordinate.Y;
          if (scale > 0) {
            kx = kx * scale;
            ky = ky * scale;
          } else {
            kx = kx / -scale;
            ky = ky / -scale;
          }
          if (kx < 30 && kx > -30 && ky < 30 && ky > -30) {/*not worth it*/ }
          else
          {
            Upper_Coordinate = p;
          }
        }
      }
      else
      {
        //x foreach (KeyValuePair<Rectangle, Point> kvp in MapCoordinates) {
        //x     if (kvp.Key.Contains(e.Location)) {
        //x         Point coord = kvp.Value;
        Point coord = ScreenToMap(e.Location);
        if (coord.X != -1 && coord.Y != -1)
        { //s
          if (coord != _Hover_Coordinate)
          {
            _Hover_Coordinate = coord;

            if (HoverCoordinatedChanged != null)
              HoverCoordinatedChanged(this, new EventArgs());
          }

          if (LeftMousePressed)
          {
            if (HighlightBegin.X == -1)
              HighlightBegin = coord;

            HighlightEnd = coord;

            Point start = new Point(HighlightBegin.X, HighlightBegin.Y);
            Point end = new Point(HighlightEnd.X, HighlightEnd.Y);
            FixPoints(ref start, ref end);
            _HighlightedArea = new Rectangle(start.X, start.Y, end.X - start.X + 1, end.Y - start.Y + 1);

            Invalidate();
          }
        } //s
          //x      }
          //x  }
      }
      base.OnMouseMove(e);
    }

    private void FixPoints(ref Point top, ref Point bottom)
    {
      if (bottom.X < top.X)
      {
        int swap = top.X;
        top.X = bottom.X;
        bottom.X = swap;
      }

      if (bottom.Y < top.Y)
      {
        int swap = top.Y;
        top.Y = bottom.Y;
        bottom.Y = swap;
      }
    }
  }
}
