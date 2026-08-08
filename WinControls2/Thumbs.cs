//xxx https://stackoverflow.com/questions/33662410/c-sharp-index-of-picturebox-in-flowlayoutpanel

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace WinControls {
    public class Thumbs< T> :  FlowLayoutPanel { //:ListView
   // public Size TileSize { get;  set; }
    public EventHandler SelectedIndexChanged { get;  set; }
    //public PaintEventHandler PPaint { get;  set; }
    public List<T> SelectedItems=new List<T>();

    public Thumbs() {
      this.VScroll = true;
      this.VerticalScroll.Visible = true;
      SelectedIndexChanged += DoSelect; //note this ensures the EventHandler is not empty!
    }

    public void BeginUpdate() {
      SuspendLayout();
    }

    public void Clear() {
      Controls.Clear();
      SelectedItems.Clear();
    }

    public void EndUpdate() {
      ResumeLayout();
    }

    public void Add(Bitmap bmp, T tag, string text) {
      FlowLayoutPanel wrap = new FlowLayoutPanel();
      //Console.WriteLine("t1");
      PictureBox pb = new PictureBox();
      //Console.WriteLine("t2");
      Label lbl = new Label();
      //Console.WriteLine("t3");
      pb.Image = bmp;
      pb.Tag = tag;
      pb.SizeMode = PictureBoxSizeMode.AutoSize;
      //pb.BorderStyle= BorderStyle.FixedSingle;
      wrap.BorderStyle = BorderStyle.FixedSingle;
      wrap.FlowDirection = FlowDirection.TopDown;
      //Console.WriteLine("t4");
      lbl.Text = text;
      lbl.Font = Utils.FontLabel;
      wrap.AutoSize = true;
      wrap.Controls.Add(lbl);
      wrap.Controls.Add(pb);
      //Console.WriteLine("t5");

      pb.Click += butns_Click;
      //pb.Paint += do_paint;
      lbl.Click += lbl_Click;
      wrap.Click += wrap_Click;
      //Console.WriteLine("t6");
      base.Controls.Add(wrap);
      //Console.WriteLine("added");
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