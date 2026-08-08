//xxx https://stackoverflow.com/questions/33662410/c-sharp-index-of-picturebox-in-flowlayoutpanel

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace WinControls {
    class ThumbsPaint< T> : FlowLayoutPanel { //:ListView
    public Size TileSize { get; internal set; }
    public EventHandler SelectedIndexChanged { get; internal set; }
    public PaintEventHandler PPaint { get; internal set; }
    public List<Panel> update { get; private set; }

    public List<T> SelectedItems=new List<T>();

    public delegate void paintd(T t,Graphics g);
    public paintd paint;

    public ThumbsPaint() {
      this.VScroll = true;
      SelectedIndexChanged += DoSelect; //note this ensures the EventHandler is not empty!
      update = new List<Panel>();
    }

    internal void BeginUpdate() {
    }

    internal void Clear() {
      Controls.Clear();
      SelectedItems.Clear();
    }

    internal void EndUpdate() {
      SuspendLayout();
      Controls.Clear();
      SelectedItems.Clear();
      base.Controls.AddRange(update.ToArray());
      ResumeLayout();
      update.Clear();
    }

    internal void Add(int w,int h, T tag, string text) {
      Panel wrap = new Panel();
      //Console.WriteLine("t1");
      //Panel pb = new Panel();
      //Console.WriteLine("t2");
      //Label lbl = new Label();
      //Console.WriteLine("t3");
      wrap.Size = new Size(w, h);
      //wrap.Height = h;
      //wrap.Width = w;
      wrap.Paint += do_paint;
      wrap.Tag = tag;
      //pb.SizeMode = PictureBoxSizeMode.AutoSize;
      //pb.BorderStyle= BorderStyle.FixedSingle;
      //wrap.BorderStyle = BorderStyle.FixedSingle;
      //wrap.FlowDirection = FlowDirection.TopDown;
      //Console.WriteLine("t4");
      //lbl.Text = text;
      //lbl.Font = Utils.FontLabel;
      //wrap.AutoSize = true;
      //wrap.Controls.Add(lbl);
      //wrap.Controls.Add(pb);
      //Console.WriteLine("t5");

      //pb.Click += butns_Click;
      //pb.Paint += do_paint;
      //lbl.Click += lbl_Click;
      //wrap.Click += wrap_Click;
      //Console.WriteLine("t6");
      update.Add(wrap);

      //Console.WriteLine("added");
    }

    private void do_paint(object sender, PaintEventArgs e) {
      Panel pb = (Panel)sender;
      T tg = (T)pb.Tag;
      paint(tg,e.Graphics);
    }

    private void wrap_Click(object sender, EventArgs e) {
      FlowLayoutPanel flp = (FlowLayoutPanel)sender;
      butns_Click(flp.Controls[1], e);
    }
    private void lbl_Click(object sender, EventArgs e) {
      Label lbl = (Label)sender;
      wrap_Click(lbl.Parent, e);
    }

    private void butns_Click(object sender, EventArgs e) {
      SelectedIndexChanged.Invoke(sender,e);
    }

    private void DoSelect(object sender, EventArgs e) {
      SelectedItems.Clear();
      PictureBox pb = (PictureBox)sender;
      SelectedItems.Add((T)pb.Tag);
    }
  }
}