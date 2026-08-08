using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
/*
There are issues with unicode fonts and displaying those... Some characters(?) cause crashes
Currently the Thumb.Text is cleared if the text is "empty" but that only works because "Fonts" sets the text to a single char.


*/
namespace WinControls {
  public class Thumbs3<T> : Panel {
    private VScrollBar vScrollBar;
    private Panel pictureBox;
    private List<Thumb<T>> thumbs = new List<Thumb<T>>();
    public List<int> SelectedItems=new List<int>();
    //public Font FontLabel = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0))); //Label

    bool updating = false;
    bool relayout = false;
    public delegate void paintd(int idx, Graphics g);
    public paintd paint;

    public EventHandler SelectedIndexChanged { get;  set; }
    public bool Border { get; set; } = true;

    public Thumbs3() {
      Font = Utils.FontToolStripLabel;
      vScrollBar = new VScrollBar();
      pictureBox = new Panel();
      //this.FlowDirection = FlowDirection.LeftToRight;

      Controls.Add(pictureBox);
      Controls.Add(vScrollBar);

      vScrollBar.Dock = DockStyle.Right; //right?
      vScrollBar.Location = new Point(443, 0);
      vScrollBar.Margin = new Padding(3, 0, 0, 0);
      vScrollBar.Name = "vScrollBar";
      vScrollBar.Size = new Size(17, 269);
      //vScrollBar.Size
      vScrollBar.TabIndex = 0;
      vScrollBar.Scroll += this.OnScroll;

      //pictureBox.ContextMenuStrip = this.contextMenuStrip1;
      pictureBox.Dock = DockStyle.Fill;
      pictureBox.Location = new Point(0, 0);
      pictureBox.Margin = new Padding(0);
      pictureBox.Name = "pictureBox";
      //pictureBox.Size = new Size(460, 269);
     // pictureBox.SizeMode = PictureBoxSizeMode.AutoSize;
      pictureBox.TabIndex = 1;
      pictureBox.TabStop = false;
      pictureBox.MouseDoubleClick += this.OnMouseDoubleClick;
      pictureBox.MouseClick += this.OnMouseClick;
      pictureBox.Paint += this.OnPaint;
      pictureBox.SizeChanged += this.OnResize;
    }

    public Thumb<T> GetThumb(int i) {
      return thumbs[i];
    }

    public void BeginUpdate() {
      updating = true;
      SelectedItems.Clear();
      relayout = true;
    }

    public void Clear() {
      //Controls.Clear();
      SelectedItems.Clear();
      thumbs.Clear();
    }

    public void EndUpdate() {
      updating = false;
      pictureBox.Invalidate();
      vScrollBar.Invalidate();
    }

    public void Add(int w, int h, T tag, string text) {
      Thumb<T> t = new Thumb<T>();
      t.Tag = tag;
      t.Width = w;
      t.Height = h;
      t.Text = text;
      thumbs.Add(t);
      relayout = true;
    }

    
    List<int> row_idx = new List<int>();//first item on that row
    List<int> row_y = new List<int>(); //cumulative!
    void Relayout() {
      row_idx.Clear();
      row_y.Clear();
      int height = 0;
      int idx = 0;
      int width = 0;
      int num = 0;
      row_idx.Add(0);
      row_y.Add(0);
      int _y = 0;
      Graphics g = CreateGraphics();

      //set the size of each thumb
      foreach (var t in thumbs) {
        //var v = TextRenderer.MeasureText(t.Text, Font);
        //var v= g.MeasureText(t.Text,Font);
        var v=g.MeasureString(t.Text, Font);
        if (v.Width<1) t.Text="";
        t._w = Math.Max((int)Math.Ceiling(  v.Width), t.Width);
        
        t._h = t.Height + FontHeight;
        if (Border) {
          t._w += 6;
          t._h += 6;
        }
      }

      Console.WriteLine("relayout1 {0} {1}", thumbs.Count, pictureBox.Width);
      while (true) {
        if (idx == thumbs.Count) break;
        if (thumbs[idx]._w + width <= pictureBox.Width) { //still fits
          height = Math.Max(height, thumbs[idx]._h);
          width += thumbs[idx]._w;
          num++;
         // Console.WriteLine("relayout2 {0} {1} {2} {3} {4}", idx, thumbs[idx].Width, thumbs[idx].Height, thumbs[idx]._w, thumbs[idx]._h);
          idx++;
          continue;
        }
        if (num == 0) { //so this does not fit the width of the picture box...
          //row_height.Add(thumbs[idx].Height);
          idx++;
          _y += height;
          row_y.Add(_y);
          row_idx.Add(idx);
          Console.WriteLine("relayout3 {0}", idx);
          continue;
        }
        Console.WriteLine("relayout4 {0}", idx);
        //idx does not fit anymore in this row
        _y += height;
        width = 0;
        height = 0;
        row_y.Add(_y);
        row_idx.Add(idx);
        //row_height.Add(height);
        num = 0;
      }
      row_idx.Add(thumbs.Count);
      row_y.Add(_y + height);
     // Console.WriteLine("relayout5 {0} {1} {2} {3}", row_idx.Count,thumbs.Count,row_y.Count,_y+height);

      vScrollBar.Maximum = Math.Max(_y + height, 0);
      vScrollBar.LargeChange = pictureBox.Height;
      relayout = false;
    }

    private void OnScroll(object sender, ScrollEventArgs e) {
      pictureBox.Invalidate();
    }

    public void OnMouseDoubleClick(object sender, MouseEventArgs e) {
      //   Point m = PointToClient(Control.MousePosition);
      //    int x = m.X / (Options.ArtItemSizeWidth - 1);
      //    int y = m.Y / (Options.ArtItemSizeHeight - 1);
      int index = GetIndex(e.X, e.Y);
      //?
    }

    private void OnMouseClick(object sender, MouseEventArgs e) {
      pictureBox.Focus();
      //  int x = e.X / (Options.ArtItemSizeWidth - 1);
      //  int y = e.Y / (Options.ArtItemSizeHeight - 1);
      int index = GetIndex(e.X, e.Y);
      SelectedItems.Clear();
      if (index != -1) SelectedItems.Add(index);
      //  if (index >= 0) Selected = index;
      SelectedIndexChanged.Invoke(sender, e);
      pictureBox.Invalidate();
    }


    private int GetIndex(int x, int y) {
      //scrollbar indicates pixel of top
      //int height = 0;
      int ypos = vScrollBar.Value + y;
      int xpos = x;
      int idx = -1;
      int row;
      if (thumbs.Count == 0) return -1;
      //Console.WriteLine("getindex 1 {0},{1}", x, y);
      for (row = 0; row < row_y.Count; row++) {
      //  Console.WriteLine("getindex 2 {0}", row);
        if (row_y[row] > ypos) break;
        idx = row_idx[row];
      }
      //Console.WriteLine("getindex 3 {0}", idx);
      if (row == row_y.Count) return -1;

      int width = 0;
      int idx2 = -1;
      //Console.WriteLine("getindex 4 {0}", row);
      for (int i = idx; i < row_idx[row]; i++) {
        if (width + thumbs[i]._w > xpos) { idx2 = i; break; }
        width += thumbs[i]._w;
      }
      //Console.WriteLine("getindex 5 {0}", idx2);
      if (idx2 == -1) idx2 = row_idx[row] - 1;

      return idx2;
    }

    private void OnPaint(object sender, PaintEventArgs e) {
      if (updating) return;
      if (thumbs.Count == 0) return;
      if (relayout) Relayout();
      int start = GetIndex(0, 0);
      if (start >= thumbs.Count) return;

      Graphics g = e.Graphics;
      g.Clear(Color.White);
      int x = 0;
      int y = 0;
      int row = 0;
      Console.WriteLine("onpaint1 {0}", start);
      while (row_idx[row] < start) row++;
      Console.WriteLine("onpaint2 {0}", row);
      y = row_y[row];
      Console.WriteLine("onpaint3 {0}", y);
      int y_start = y;
      GraphicsContainer gc0 = g.BeginContainer();
      int y_offset = vScrollBar.Value;
      Console.WriteLine("onpaint3b {0}", y_offset);
      //      g.TranslateTransform(0, -vScrollBar.Value);
      int bx = 0; //border x offset
      int by = 0;
      //int bh = 0;
      //int bw = 0;
      if (Border) {
        bx = 3; by = 3;
        //bh = -6; bw = 6; 
      }


      int rowh = row_y[row + 1] - y; //height of current row
      while (true) {
        GraphicsContainer gc1 = g.BeginContainer(); //trying to resolve a crash...
        Console.WriteLine("onpaint4 {0} {1} {2}", start,x,y-y_offset);
        Thumb<T> t = thumbs[start];

        if (Border) {
          g.DrawRectangle(Pens.White, new Rectangle(x + 0, y + 0 - y_offset, t._w, rowh));
          if (SelectedItems.Contains(start)) {
            g.DrawRectangle(Pens.Red, new Rectangle(x + 1, y + 1 - y_offset, t._w - 2, rowh - 2));
          } else {
            g.DrawRectangle(Pens.Black, new Rectangle(x + 1, y + 1 - y_offset, t._w - 2, rowh - 2));
          }
          g.DrawRectangle(Pens.White, new Rectangle(x + 2, y + 2 - y_offset, t._w - 4, rowh - 4));
        } else {
          if (SelectedItems.Contains(start)) {
            Console.WriteLine("onpaint5 {0}", start);
            g.FillRectangle(Brushes.Blue, new Rectangle(x,  y - y_offset, t._w,  t._h));
          }
        }
        //TextRenderer.DrawText(g, t.Text, Font, new Point(bx+x, by+y - y_offset), Color.Black); //causes crashes with gdi+
        //var v=g.MeasureString(t.Text,Font);
        //Console.WriteLine("v {0}",v);
        //Console.WriteLine("text: {0}",t.Text);
        //if (v.Width>=1) {  
          g.DrawString(t.Text, Font, Brushes.Black, new PointF(bx + x, by + y - y_offset));
          GraphicsContainer gc = g.BeginContainer();
          Console.WriteLine("onpaint6 {0} {1} {2} {3} {4}", by + y + FontHeight - y_offset,by,y,FontHeight,y_offset);
          g.TranslateTransform(bx+x,by+ y + FontHeight-y_offset);
          g.SetClip(new Rectangle(0, 0, t.Width, t.Height));
          paint(start, g);
          g.EndContainer(gc);
        //}
        //else Console.WriteLine("skip string {0} {1}",t._w,t._h);
        //g.DrawString("A", Font, Brushes.Black, new PointF(bx + x, by + y - y_offset));
        
        g.EndContainer(gc1);
        start++;
        if (start == thumbs.Count) break; //out of items to display
        if (row_idx[row + 1] == start) {
          Console.WriteLine("onpaint7 {0}", row);
          row++;
          y = row_y[row];
          x = 0;
          if (y - y_start > pictureBox.Height) break; //outside window
          rowh = row_y[row + 1] - y;
        } else {
          x += t._w;
        }
        //gg=g.
      }


      g.EndContainer(gc0);
    }

    private void OnResize(object sender, EventArgs e) {
      if ((pictureBox.Height == 0) || (pictureBox.Width == 0))
        return;

      pictureBox.Invalidate();
      relayout = true;
    }


  }

  public class Thumb<T> {
    public T Tag;
    public int Width;
    public int Height;
    public int _w;
    public int _h;
    public String Text;
  }
}
