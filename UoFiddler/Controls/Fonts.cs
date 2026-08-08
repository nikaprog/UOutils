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
using System.Windows.Forms;
using Ultima;
using WinControls;

namespace FiddlerControls {
  public partial class Fonts : UserControl {
    public Fonts() {
      InitializeComponent();
      SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
      refmarker = this;
      setOffsetsToolStripMenuItem.Visible = false;
    }

    private bool Loaded = false;
    private static Fonts refmarker;

    /// <summary>
    /// Reload when loaded (file changed)
    /// </summary>
    private void Reload() {
      if (Loaded)
        OnLoad(this, EventArgs.Empty);
    }

    /// <summary>
    /// Refreshs view if Offset of Unicode char is changed
    /// </summary>
    public static void RefreshOnCharChange() {
      if ((int)refmarker.treeView.SelectedNode.Parent.Tag == 1) // Unicode
      {
        refmarker.listView1.Invalidate();
        if (refmarker.listView1.SelectedItems.Count > 0) {
          int i = refmarker.listView1.SelectedItems[0];
          refmarker.toolStripStatusLabel1.Text =
              String.Format("'{0}' : {1} (0x{1:X}) XOffset: {2} YOffset: {3}",
              (char)i, i,
              UnicodeFonts.Fonts[(int)refmarker.treeView.SelectedNode.Tag].Chars[i].XOffset,
              UnicodeFonts.Fonts[(int)refmarker.treeView.SelectedNode.Tag].Chars[i].YOffset);
        }
      }
    }

    private void OnLoad(object sender, EventArgs e) {
      Cursor.Current = Cursors.WaitCursor;
      Options.LoadedUltimaClass["ASCIIFont"] = true;
      Options.LoadedUltimaClass["UnicodeFont"] = true;

      treeView.BeginUpdate();
      treeView.Nodes.Clear();
      TreeNode node = new TreeNode("ASCII");
      node.Tag = 0;
      treeView.Nodes.Add(node);
      for (int i = 0; i < ASCIIText.Fonts.Length; ++i) {
        node = new TreeNode(i.ToString());
        node.Tag = i;
        treeView.Nodes[0].Nodes.Add(node);
      }
      node = new TreeNode("Unicode");
      node.Tag = 1;
      treeView.Nodes.Add(node);
      for (int i = 0; i < UnicodeFonts.Fonts.Length; ++i) {
        if (UnicodeFonts.Fonts[i] == null)
          continue;
        node = new TreeNode(i.ToString());
        node.Tag = i;
        treeView.Nodes[1].Nodes.Add(node);
      }
      treeView.ExpandAll();
      treeView.EndUpdate();
      treeView.SelectedNode = treeView.Nodes[0].Nodes[0];
      if (!Loaded)
        FiddlerControls.Events.FilePathChangeEvent += new FiddlerControls.Events.FilePathChangeHandler(OnFilePathChangeEvent);
      Loaded = true;
      Cursor.Current = Cursors.Default;
    }

    private void OnFilePathChangeEvent() {
      Reload();
    }

    private void onSelect(object sender, TreeViewEventArgs e) {
      if (!Loaded) return;
      //SuspendLayout();
      if (treeView.SelectedNode.Parent == null) treeView.SelectedNode = treeView.SelectedNode.Nodes[0];

      int font = (int)treeView.SelectedNode.Tag;
      listView1.paint = font_paint;
      listView1.Clear();
      listView1.BeginUpdate();
      Console.WriteLine("font add start");
      if ((int)treeView.SelectedNode.Parent.Tag == 1) { //unicode
        Console.WriteLine("font add start {0}",1);
        setOffsetsToolStripMenuItem.Visible = true;
        for (int i = 0; i < 0x10000; ++i) { 
          string txt = "";
          txt += Convert.ToChar(i);
          int w = UnicodeFonts.Fonts[(int)treeView.SelectedNode.Tag].Chars[i].Width;
          int h = UnicodeFonts.Fonts[(int)treeView.SelectedNode.Tag].Chars[i].Height;
          if (w == 0) continue;
          if (h == 0) continue;
          listView1.Add(w,h , i, txt);
        }
      } else {
        Console.WriteLine("font add start {0}", 0);
        setOffsetsToolStripMenuItem.Visible = false;
        if (ASCIIText.Fonts[font] != null) {
          /*
                    ListViewItem[] cache = new ListViewItem[ASCIIText.Fonts[font].Characters.Length];
          for (int i = 0; i < ASCIIText.Fonts[font].Characters.Length; ++i) {
            ListViewItem item = new ListViewItem((i + 32).ToString(), 0);
            item.Tag = ASCIIText.Fonts[font].Characters[i];
            cache[i] = item;
          }
          listView1.Items.AddRange(cache);
          */
          for (int i = 0; i < ASCIIText.Fonts[font].Characters.Length; ++i) {
            Bitmap bmp = ASCIIText.Fonts[font].Characters[i];
            if (bmp == null) continue;
            string txt = "";
            txt += Convert.ToChar(i+32); 

            listView1.Add(ASCIIText.Fonts[font].Characters[i].Width, ASCIIText.Fonts[font].Characters[i].Height, i, txt);
          }
        }
      }
      Console.WriteLine("font add stop");
      //listView1.TileSize = new Size(30, 30);
      listView1.EndUpdate();
      Console.WriteLine("font updated");
      //ResumeLayout();
      Console.WriteLine("font layout");

    }
    private void font_paint(int idx,Graphics g) {
      //PictureBox pb = (PictureBox)sender;
      //int tag = (int)pb.Tag;
      //Graphics g= e.Graphics;
      Bitmap bmp;
      Console.WriteLine("font_paint1 {0}", idx);
      Thumb<int> tmb = listView1.GetThumb(idx);
      //char c = Convert.ToChar(tmb.Tag);
      Console.WriteLine("font_paint2 {0}", tmb.Tag);
      if ((int)treeView.SelectedNode.Parent.Tag == 1) // Unicode
        bmp = UnicodeFonts.Fonts[(int)treeView.SelectedNode.Tag].Chars[tmb.Tag].GetImage();
      else
        bmp = ASCIIText.Fonts[(int)treeView.SelectedNode.Tag].Characters[tmb.Tag];

      Console.WriteLine("font_paint3 {0}",bmp==null?"null":"ok");
    //  if (bmp == null) {
    //    g.FillRectangle(Brushes.YellowGreen, 0, 0, tmb.Width, tmb.Height);
    //    return;
    //  }
     // if (listView1.SelectedItems.Contains(idx)) g.FillRectangle(Brushes.Red, 0, 0, bmp.Width, bmp.Height); //LightBlue
    //  else g.FillRectangle(Brushes.White, 0, 0, bmp.Width, bmp.Height);

      g.DrawImage(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height));
      /*
      if (listView1.SelectedItems.Contains(tag))
        g.FillRectangle(Brushes.LightBlue, 0, 0, bmp.Width, bmp.Height);
      //e.Graphics.DrawString(c.ToString(), Fonts.DefaultFont, Brushes.Gray, pb.Bounds.X + pb.Bounds.Width / 2, pb.Bounds.Y + pb.Bounds.Height / 2);
    //  if (bmp != null) {
        int width = bmp.Width;
        int height = bmp.Height;

        if (width > pb.Bounds.Width)
          width = pb.Bounds.Width - 2;

        if (height > pb.Bounds.Height)
          height = pb.Bounds.Height - 2;

        g.DrawImage(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height);

      //  }
      g.DrawRectangle(new Pen(Color.Gray), pb.Bounds.X, pb.Bounds.Y, pb.Bounds.Width, pb.Bounds.Height);
      */     
    }
    /*
    private void drawitem(object sender, DrawListViewItemEventArgs e) {
      //this.SuspendLayout();
      int i = int.Parse(e.Item.Text.ToString());
      Bitmap bmp;
      char c = (char)i;
      if ((int)treeView.SelectedNode.Parent.Tag == 1) // Unicode
        bmp = UnicodeFonts.Fonts[(int)treeView.SelectedNode.Tag].Chars[i].GetImage();
      else
        bmp = (Bitmap)e.Item.Tag;

      if (listView1.SelectedItems.Contains(e.Item))
        e.Graphics.FillRectangle(Brushes.LightBlue, e.Bounds.X, e.Bounds.Y, e.Bounds.Width, e.Bounds.Height);
      e.Graphics.DrawString(c.ToString(), Fonts.DefaultFont, Brushes.Gray, e.Bounds.X + e.Bounds.Width / 2, e.Bounds.Y + e.Bounds.Height / 2);
      if (bmp != null) {
        int width = bmp.Width;
        int height = bmp.Height;

        if (width > e.Bounds.Width)
          width = e.Bounds.Width - 2;

        if (height > e.Bounds.Height)
          height = e.Bounds.Height - 2;

        e.Graphics.DrawImage(bmp, new Rectangle(e.Bounds.X + 2, e.Bounds.Y + 2, width, height));

      }
      e.Graphics.DrawRectangle(new Pen(Color.Gray), e.Bounds.X, e.Bounds.Y, e.Bounds.Width, e.Bounds.Height);
      //this.ResumeLayout();
    }*/

    private void onSelectChar(object sender, EventArgs e) {
      if (listView1.SelectedItems.Count == 0)
        toolStripStatusLabel1.Text = " : ()";
      else {
        int i = listView1.SelectedItems[0];
        var v=listView1.GetThumb(i);
        if ((int)treeView.SelectedNode.Parent.Tag == 1) // Unicode
          toolStripStatusLabel1.Text = String.Format("'{0}' : {1} (0x{1:X}) XOffset: {2} YOffset: {3}", v.Text, v.Tag, UnicodeFonts.Fonts[(int)treeView.SelectedNode.Tag].Chars[v.Tag].XOffset, UnicodeFonts.Fonts[(int)treeView.SelectedNode.Tag].Chars[v.Tag].YOffset);
        else
          toolStripStatusLabel1.Text = String.Format("'{0}' : {1} (0x{1:X})", v.Text, v.Tag);
      }
    }

    private void OnClickExport(object sender, EventArgs e) {
      if (listView1.SelectedItems.Count > 0) {
        string path = FiddlerControls.Options.OutputPath;
        string filetype;
        if ((int)treeView.SelectedNode.Parent.Tag == 1)
          filetype = "Unicode";
        else
          filetype = "ASCII";

        string filename = Path.Combine(path, String.Format("{0} {1} 0x{2:X}.tiff",
            filetype,
            (int)treeView.SelectedNode.Tag,
            listView1.SelectedItems[0]));

        if ((int)treeView.SelectedNode.Parent.Tag == 1) {
          int font = (int)treeView.SelectedNode.Tag;
          Bitmap bmp = UnicodeFonts.Fonts[font].Chars[listView1.SelectedItems[0]].GetImage(true);
          if (bmp == null)
            bmp = new Bitmap(10, 10);
          bmp.Save(filename, ImageFormat.Tiff);
        } else {
          int font = (int)treeView.SelectedNode.Tag;
          Bitmap bmp = ASCIIText.Fonts[font].Characters[listView1.SelectedItems[0]];
          bmp.Save(filename, ImageFormat.Tiff);
          MessageBox.Show(
              String.Format("Character saved to {0}", filename),
              "Saved",
              MessageBoxButtons.OK,
              MessageBoxIcon.Information,
              MessageBoxDefaultButton.Button1);
        }
      }
    }

    private void OnClickImport(object sender, EventArgs e) {
      if (listView1.SelectedItems.Count > 0) {
        using (OpenFileDialog dialog = new OpenFileDialog()) {
          dialog.Multiselect = false;
          dialog.Title = "Choose an imagefile to import";
          dialog.CheckFileExists = true;
          dialog.Filter = "Image files (*.tif;*.tiff;*.bmp)|*.tif;*.tiff;*.bmp";
          if (dialog.ShowDialog() == DialogResult.OK) {
            Bitmap import = new Bitmap(dialog.FileName);
            if ((import.Height > 255) || (import.Width > 255)) {
              MessageBox.Show("Image Height or Width exceeds 255", "Import", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
              return;
            }
            int font = (int)treeView.SelectedNode.Tag;
            int character =listView1.SelectedItems[0] - 32;
            if ((int)treeView.SelectedNode.Parent.Tag == 1) {
              UnicodeFonts.Fonts[font].Chars[listView1.SelectedItems[0]].SetBuffer(import);
              Options.ChangedUltimaClass["UnicodeFont"] = true;
            } else {
              ASCIIText.Fonts[font].ReplaceCharacter(character, import);
        //      listView1.SelectedItems[0] = import;
        //FIXME
              Options.ChangedUltimaClass["ASCIIFont"] = true;
            }
            listView1.Invalidate();
          }
        }
      }
    }

    private void OnClickSave(object sender, EventArgs e) {
      string path = FiddlerControls.Options.OutputPath;
      if ((int)treeView.SelectedNode.Parent.Tag == 1) {
        string FileName = UnicodeFonts.Save(path, (int)treeView.SelectedNode.Tag);
        MessageBox.Show(
            String.Format("Unicode saved to {0}", FileName),
            "Save",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information,
            MessageBoxDefaultButton.Button1);
        Options.ChangedUltimaClass["UnicodeFont"] = false;
      } else {
        string FileName = Path.Combine(path, "fonts.mul");
        ASCIIText.Save(FileName);
        MessageBox.Show(
            String.Format("Fonts saved to {0}", FileName),
            "Save",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information,
            MessageBoxDefaultButton.Button1);
        Options.ChangedUltimaClass["ASCIIFont"] = false;
      }
    }

    private FontOffset form;
    private void OnClickSetOffsets(object sender, EventArgs e) {
      if (listView1.SelectedItems.Count > 0) {
        int font = (int)treeView.SelectedNode.Tag;
        int cha = (int)listView1.SelectedItems[0];
        if ((form == null) || (form.IsDisposed)) {
          form = new FontOffset(font, cha);
          form.TopMost = true;
          form.Show();
        }
      }
    }

    private void OnClickWriteText(object sender, EventArgs e) {
      int type = (int)treeView.SelectedNode.Parent.Tag;
      int font = (int)treeView.SelectedNode.Tag;
      new FontText(type, font).Show();
    }
  }
}
