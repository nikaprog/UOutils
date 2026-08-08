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
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Ultima;
using WinControls;

namespace FiddlerControls {
  public partial class ItemShowAlternative : UserControl {
    public ItemShowAlternative(Tabs tabs) {
      this.tabs = tabs;
      InitializeComponent();
      SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);

      pictureBox.MouseWheel += new MouseEventHandler(OnMouseWheel);
    }

    //private static ItemShowAlternative refMarker = null;
    private List<int> ItemList = new List<int>();
    private int col;
    private int row;

    private bool ShowFreeSlots { get => showFreeSlotsToolStripMenuItem.Checked; }
    private bool ShowGuides { get => showGuidesToolStripMenuItem.Checked; }
    public bool Zoom { get => zoomToolStripMenuItem.Checked; }
    private bool Boxed { get => boxedToolStripMenuItem.Checked; }
    bool Animate { get => animateToolStripMenuItem.Checked; }
    //public static ItemShowAlternative RefMarker { get { return refMarker; } }
    //public static PictureBox ItemPictureBox { get { return refMarker.pictureBox; } }
    public bool Loaded { get; private set; } = false;

    private int _defHue = -1;
    public int defHue { 
      get {
        return _defHue;
      } 
      set {
        if (value==-1) setHueToolStripMenuItem.Text = string.Format("Set Hue");
        else setHueToolStripMenuItem.Text = string.Format("Hue {0}", value);
        _defHue = value;
        if (MSelected.Count > 0 ) {
          UpdateDetail(MSelected[0]);
          pictureBox.Invalidate();
        }       
      }
    }



    int frame = 0;
    private void AnimTick(object sender, EventArgs e) {
      if (!Animate) return;

      if (MSelected.Count > 0) {
        Ultima.ItemData item = Ultima.TileData.ItemTable[MSelected[0]];
        if (!item.Flags.HasFlag(TileFlag.Animation)) return;
        ++frame;
        UpdateDetail(MSelected[0]);
        pictureBox.Invalidate();
      }
    }

    private void updatePictureBox(object sender=null, EventArgs e=null) {
      if (MSelected.Count > 0) {
        UpdateDetail(MSelected[0]);
        pictureBox.Invalidate();
      }
    }

    Timer m_Timer = null;
    private void onClickAnimate(object sender, EventArgs e) {
      Console.WriteLine("#77 {0}", animateToolStripMenuItem.Checked);
      if (Animate) {
        m_Timer = new Timer();
        frame = 0;
        m_Timer.Interval = 100 ;
        m_Timer.Tick += AnimTick;
        m_Timer.Start();
      } else {
        m_Timer.Stop();
        m_Timer.Dispose();
        m_Timer = null;

      }
      updatePictureBox();
    }





    /// <summary>
    /// Updates if TileSize is changed
    /// </summary>
    public void ChangeTileSize() {
      col = pictureBox.Width / Options.ArtItemSizeWidth;
      row = pictureBox.Height / Options.ArtItemSizeHeight;
      vScrollBar.Maximum = ItemList.Count / col + 1;
      vScrollBar.Minimum = 1;
      vScrollBar.SmallChange = 1;
      vScrollBar.LargeChange = row;
      pictureBox.Invalidate();
      if (MSelected.Count != 0) UpdateDetail(MSelected[0]);
    }

    private void MakeHashFile() //FIXME duplicate code?
    {
      string path = FiddlerControls.Options.AppDataPath;
      string FileName = Path.Combine(path, "UOFiddlerArt.hash");
      using (FileStream fs = new FileStream(FileName, FileMode.Create, FileAccess.Write, FileShare.Write)) {
        using (BinaryWriter bin = new BinaryWriter(fs)) {
          byte[] md5 = Files.GetMD5(Files.GetFilePath("Art.mul", null)); //FIXME UOP 
          if (md5 == null)
            return;
          int length = md5.Length;
          bin.Write(length);
          bin.Write(md5);
          foreach (int item in ItemList)
            bin.Write(item);
        }
      }
    }

    /// <summary>
    /// Searches Objtype and Select
    /// </summary>
    /// <param name="graphic"></param>
    /// <returns></returns>
    public bool SearchGraphic(int graphic) {
      if (!Loaded)
        OnLoad(this, EventArgs.Empty);
      for (int i = 0; i < ItemList.Count; ++i) {
        if (ItemList[i] == graphic) {
          vScrollBar.Value = i / col + 1;
          MSelected.Clear();
          SetSelected(graphic);
          return true;
        }
      }
      return false;
    }

    /// <summary>
    /// Searches for name and selects
    /// </summary>
    /// <param name="name"></param>
    /// <param name="next">starting from current selected</param>
    /// <returns></returns>
    public bool SearchName(string name, bool first,int  inc) {
      int index = 0;
      if (!first) {
        if (MSelected.Count > 0) index = ItemList.IndexOf(MSelected[0]) + inc;
        if (index >= ItemList.Count) index = 0;
        if (index < 0) index = 0;
      }

      Regex regex = new Regex(@name, RegexOptions.IgnoreCase);
      
      for (int i = index; i < ItemList.Count && i>=0; i+=inc) {
        if (regex.IsMatch(TileData.ItemTable[ItemList[i]].Name)) {
          vScrollBar.Value = i / col + 1;
          SetSelected(ItemList[i]);
          return true;
        }
      }
      return false;
    }

    /// <summary>
    /// ReLoads if loaded
    /// </summary>
    private void Reload() {
      if (Loaded)
        OnLoad(this, new MyEventArgs(MyEventArgs.TYPES.FORCERELOAD));
    }

    public void OnLoad(object sender, EventArgs e) {
      MyEventArgs _args = e as MyEventArgs;
      if (Loaded && (_args == null || _args.Type != MyEventArgs.TYPES.FORCERELOAD))
        return;
      Cursor.Current = Cursors.WaitCursor;
      Options.LoadedUltimaClass["TileData"] = true;
      Options.LoadedUltimaClass["Art"] = true;
      Options.LoadedUltimaClass["Animdata"] = true;
      Options.LoadedUltimaClass["Hues"] = true;
      if (!Loaded) // only once
      {
        PluginInterface.Events.FireModifyItemShowContextMenuEvent(this.contextMenuStrip1);
      }

      showGuidesToolStripMenuItem.Checked = false;
      zoomToolStripMenuItem.Checked = false;
      boxedToolStripMenuItem.Checked = false;
      animateToolStripMenuItem.Checked = false;
      showFreeSlotsToolStripMenuItem.Checked = false;
      ItemList = new List<int>();
      if ((Files.UseHashFile) && (Files.CompareHashFile("Art", FiddlerControls.Options.AppDataPath)) && (!Ultima.Art.Modified)) {
        string path = FiddlerControls.Options.AppDataPath;
        string FileName = Path.Combine(path, "UOFiddlerArt.hash");
        if (File.Exists(FileName)) {
          using (FileStream bin = new FileStream(FileName, FileMode.Open, FileAccess.Read, FileShare.Read)) {
            unsafe {
              byte[] buffer = new byte[bin.Length];
              bin.Read(buffer, 0, (int)bin.Length);
              fixed (byte* bf = buffer) {
                int* poffset = (int*)bf;
                int offset = *poffset + 4;
                int* dat = (int*)(bf + offset);
                int i = offset;
                while (i < buffer.Length) {
                  int j = *dat++;
                  ItemList.Add(j);
                  i += 4;
                }
              }
            }
          }
        }
      } else {
        int staticlength = Ultima.Art.GetMaxItemID() + 1;
        for (int i = 0; i < staticlength; ++i) {
          if (Art.IsValidStatic(i))
            ItemList.Add(i);
        }
        if (Files.UseHashFile)
          MakeHashFile();
      }
      vScrollBar.Maximum = ItemList.Count / col + 1;
      pictureBox.Invalidate();
      if (!Loaded) {
        FiddlerControls.Events.FilePathChangeEvent += new FiddlerControls.Events.FilePathChangeHandler(OnFilePathChangeEvent);
        FiddlerControls.Events.ItemChangeEvent += new FiddlerControls.Events.ItemChangeHandler(OnItemChangeEvent);
        FiddlerControls.Events.TileDataChangeEvent += new FiddlerControls.Events.TileDataChangeHandler(OnTileDataChangeEvent);
      }
      if (Art.IsUOP()) saveAsToolStripMenuItem.Text = "Save as Mul";
      else saveAsToolStripMenuItem.Text = "Save as UOP";
      Loaded = true;
      Cursor.Current = Cursors.Default;
    }
    private void OnFilePathChangeEvent() {
      if (FiddlerControls.Options.DesignAlternative)
        Reload();
    }

    void OnTileDataChangeEvent(object sender, int id) {
      if (!FiddlerControls.Options.DesignAlternative)
        return;
      if (!Loaded)
        return;
      if (sender.Equals(this))
        return;
      if (id < 0x4000)
        return;
      id -= 0x4000;
      if (MSelected.Count > 0 && MSelected[0] == id) {
        graphiclabel.Text = String.Format("Graphic: 0x{0:X4} ({0})", id);
        UpdateDetail(id);
      }
    }

    private void OnItemChangeEvent(object sender, int index) {
      if (!FiddlerControls.Options.DesignAlternative)
        return;
      if (!Loaded)
        return;
      if (sender.Equals(this))
        return;
      if (Ultima.Art.IsValidStatic(index)) {
        bool done = false;
        for (int i = 0; i < ItemList.Count; ++i) {
          if (index < ItemList[i]) {
            ItemList.Insert(i, index);
            done = true;
            break;
          }
          if (index == ItemList[i]) {
            done = true;
            break;
          }
        }
        if (!done)
          ItemList.Add(index);
        vScrollBar.Maximum = ItemList.Count / col + 1;
      } else {
        if (!ShowFreeSlots) {
          ItemList.Remove(index);
          vScrollBar.Maximum = ItemList.Count / col + 1;
        }
      }
    }

    private int GetIndex(int x, int y) {
      int value = Math.Max(0, ((col * (vScrollBar.Value - 1)) + (x + (y * col))));
      if (ItemList.Count > value)
        return ItemList[value];
      else
        return -1;
    }

    private void OnMouseWheel(object sender, MouseEventArgs e) {
      if (e.Delta < 0) {
        if (vScrollBar.Value < vScrollBar.Maximum) {
          vScrollBar.Value++;
          pictureBox.Invalidate();
        }
      } else {
        if (vScrollBar.Value > 1) {
          vScrollBar.Value--;
          pictureBox.Invalidate();
        }
      }
    }

    private void OnScroll(object sender, ScrollEventArgs e) {
      pictureBox.Invalidate();
    }

    static Brush BrushLightBlue = Brushes.LightBlue;
    static Brush BrushLightYellow = Brushes.Yellow;
    static Brush BrushLightCoral = Brushes.LightCoral;
    static Brush BrushRed = Brushes.Red;
    static Pen PenGray = Pens.Gray;
    static Pen PenRed = Pens.Red;

    private void OnPaint(object sender, PaintEventArgs e) {
      e.Graphics.Clear(Color.White);

      for (int x = 0; x <= col; ++x) {
        e.Graphics.DrawLine(PenGray, new Point(x * Options.ArtItemSizeWidth, 0),
            new Point(x * Options.ArtItemSizeWidth, row * Options.ArtItemSizeHeight));
      }

      for (int y = 0; y <= row; ++y) {
        e.Graphics.DrawLine(PenGray, new Point(0, y * Options.ArtItemSizeHeight),
            new Point(col * Options.ArtItemSizeWidth, y * Options.ArtItemSizeHeight));
      }

      for (int y = 0; y < row; ++y) {
        for (int x = 0; x < col; ++x) {
          int index = GetIndex(x, y);
          //Console.WriteLine("#354 {0} {1} {2}", x, y, index);
          if (index >= 0) {
            bool patched;
            Bitmap b = Art.GetStatic(index, out patched);
            //Console.WriteLine("#358 {0}", b);
            if (b != null) {
              Point loc = new Point((x * Options.ArtItemSizeWidth) + 1, (y * Options.ArtItemSizeHeight) + 1);
              Size size = new Size(Options.ArtItemSizeWidth - 1, Options.ArtItemSizeHeight - 1);
              Rectangle rect = new Rectangle(loc, size);

              e.Graphics.Clip = new Region(rect);

              if (MSelected.Count > 0 && index == MSelected[0])
                e.Graphics.FillRectangle(BrushLightBlue, rect);
              else if (patched)
                e.Graphics.FillRectangle(BrushLightCoral, rect);
              else if (MSelected.Contains(index)) e.Graphics.FillRectangle(BrushLightYellow, rect);

              if (Options.ArtItemClip)
                e.Graphics.DrawImage(b, loc);
              else {
                int width = b.Width;
                int height = b.Height;
                if (width > size.Width) {
                  width = size.Width;
                  height = size.Height * b.Height / b.Width;
                }
                if (height > size.Height) {
                  height = size.Height;
                  width = size.Width * b.Width / b.Height;
                }
                e.Graphics.DrawImage(b, new Rectangle(loc, new Size(width, height)));
              }
            } else {
              Point loc = new Point((x * Options.ArtItemSizeWidth) + 1, (y * Options.ArtItemSizeHeight) + 1);
              Size size = new Size(Options.ArtItemSizeWidth - 1, Options.ArtItemSizeHeight - 1);
              Rectangle rect = new Rectangle(loc, size);

              e.Graphics.Clip = new Region(rect);
              if (MSelected.Count > 0 && index == MSelected[0])
                e.Graphics.FillRectangle(BrushLightBlue, rect);
              rect.X += 5;
              rect.Y += 5;
              rect.Width -= 10;
              rect.Height -= 10;
              e.Graphics.FillRectangle(BrushRed, rect);
            }
          }
        }
      }
    }

    private void OnResize(object sender, EventArgs e) {
      if ((pictureBox.Height == 0) || (pictureBox.Width == 0))
        return;
      col = pictureBox.Width / Options.ArtItemSizeWidth;
      row = pictureBox.Height / Options.ArtItemSizeHeight + 1;
      vScrollBar.Maximum = ItemList.Count / col + 1;
      vScrollBar.Minimum = 1;
      vScrollBar.SmallChange = 1;
      vScrollBar.LargeChange = row;
      pictureBox.Invalidate();
      if (MSelected.Count > 0) UpdateDetail(MSelected[0]);
    }

    public List<int> MSelected = new List<int>();
    void SetSelected(int index) {
      MSelected.Clear();
      MSelected.Add(index);
      if (!Art.IsValidStatic(index)) {
        namelabel.Text = "Name: FREE";
      } else {
        namelabel.Text = String.Format("Name: {0}", TileData.ItemTable[index].Name);
      }
      graphiclabel.Text = String.Format("Graphic: 0x{0:X4} ({0})", index);

      UpdateDetail(index);
      pictureBox.Invalidate();
    }
    private void OnMouseClick(object sender, MouseEventArgs e) {
      //private void OnMouseUp(object sender, MouseEventArgs e) { 
      //Console.WriteLine("up {0} {1}", e.Button, ModifierKeys);
      /*
      if (e.Button == MouseButtons.Right) {
        int x = e.X / (Options.ArtItemSizeWidth - 1);
        int y = e.Y / (Options.ArtItemSizeHeight - 1);
        int index = GetIndex(x, y);
        if (index < 0) return;
        if (!MSelected.Contains(index)) {
          if (index > 0) {
            SetSelected(index);
          } else {
            MSelected.Clear();
          }
          pictureBox.Invalidate();
        }
        if (MSelected.Count > 0) {
          this.findNextFreeSlotToolStripMenuItem.Enabled = MSelected.Count == 1;
          this.selectInTileDataTabToolStripMenuItem.Enabled = MSelected.Count == 1;
          this.selectInRadarColorTabToolStripMenuItem.Enabled = MSelected.Count == 1;
          this.selectInGumpsTabToolStripMenuItem.Enabled = MSelected.Count == 1;
          replaceToolStripMenuItem.Enabled = MSelected.Count == 1;
          this.insertAtToolStripMenuItem.Enabled = MSelected.Count == 1;
          //contextMenuStrip1.Show(Cursor.Position.X, Cursor.Position.Y);
        }
      }*/
    }
    //  private void OnMouseClick(object sender, MouseEventArgs e) {
    private void OnMouseUp(object sender, MouseEventArgs e) {
      pictureBox.Focus();
      //Console.WriteLine("click {0} {1}", e.Button, ModifierKeys);
      if (e.Button == MouseButtons.Left) {
        int x = e.X / (Options.ArtItemSizeWidth - 1);
        int y = e.Y / (Options.ArtItemSizeHeight - 1);
        int index = GetIndex(x, y);
        if (index < 0) {
          MSelected.Clear();
          pictureBox.Invalidate();
        } else if (ModifierKeys == Keys.Control) {
          if (!MSelected.Contains(index)) MSelected.Add(index);
          else MSelected.Remove(index);
          pictureBox.Invalidate();
        } else if (ModifierKeys == Keys.Shift) {
          if (MSelected.Count > 0) {
            int start = MSelected[0];
            MSelected.Clear();
            if (start < index) for (int i = start; i <= index; i++) MSelected.Add(i);
            else for (int i = start; i >= index; i--) MSelected.Add(i);
            pictureBox.Invalidate();
          } else {
            MSelected.Add(index);
            pictureBox.Invalidate();
          }
        } else {
          SetSelected(index);
        }
      }

      if (e.Button == MouseButtons.Right) {
        int x = e.X / (Options.ArtItemSizeWidth - 1);
        int y = e.Y / (Options.ArtItemSizeHeight - 1);
        int index = GetIndex(x, y);
        if (index < 0) return;
        if (!MSelected.Contains(index)) {
          if (index > 0) {
            SetSelected(index);
          } else {
            MSelected.Clear();
          }
          pictureBox.Invalidate();
        }
        if (MSelected.Count > 0) {
          this.findNextFreeSlotToolStripMenuItem.Enabled = MSelected.Count == 1;
          this.CrossSelectToolStripMenuItem.Enabled = MSelected.Count == 1;
          replaceToolStripMenuItem.Enabled = MSelected.Count == 1;
          this.insertAtToolStripMenuItem.Enabled = MSelected.Count == 1;
        //  contextMenuStrip1.Show(Cursor.Position.X, Cursor.Position.Y);
        }
      }
    }


    private void UpdateDetail(int id2) {
      Ultima.ItemData item = Ultima.TileData.ItemTable[id2];
      int id = id2;
      if (item.Flags.HasFlag(TileFlag.Animation) && Animate) {
        var info = Animdata.GetAnimData(id2);
        if (info != null) {
          if (m_Timer != null) m_Timer.Interval = 100 * info.FrameInterval;
          if (frame >= info.FrameCount) frame = 0;
          id = info.FrameData[frame] + id2;
        }
      }
      Bitmap bit = Ultima.Art.GetStatic(id);
      if (bit == null) {
        splitContainer2.SplitterDistance = 10;
        Bitmap newbit = new Bitmap(DetailPictureBox.Size.Width, DetailPictureBox.Size.Height);

        Graphics newgraph = Graphics.FromImage(newbit);
        newgraph.Clear(Color.FromArgb(-1));
        DetailPictureBox.Image = newbit;
      } else {
        //tile 44, wall 80
        int t = 44;
        int w = 80;
        int m = 4 * item.Height;
        int zoom = Zoom?2:1; 
        splitContainer2.SplitterDistance = zoom*(bit.Size.Height > t + w ? bit.Size.Height + 10 : t + w + 10);
        Bitmap newbit = new Bitmap(DetailPictureBox.Size.Width, DetailPictureBox.Size.Height);

        if (defHue >= 0) {
          Console.WriteLine("Hue {0}",defHue);
          bit = new Bitmap(bit);
          Hue hue = Ultima.Hues.List[defHue];
          hue.ApplyTo(bit, item.Flags.HasFlag(TileFlag.PartialHue));
        }
        Graphics newgraph = Graphics.FromImage(newbit);
        newgraph.ScaleTransform(zoom, zoom);
        if (Boxed) newgraph.Clear(Color.DimGray);
        else       newgraph.Clear(Color.White);
        int ox = (DetailPictureBox.Size.Width/zoom - bit.Width) / 2;
        int oy = bit.Size.Height > t + w ? 5 : t + w + 10 - bit.Size.Height - 5;
        //newgraph.DrawRectangle(PenGray, ox-1, oy-1, bit.Size.Width+2, bit.Size.Height+2);
        newgraph.FillRectangle(Brushes.White, ox, oy, bit.Size.Width, bit.Size.Height);
        newgraph.DrawImage(bit, ox, oy);
        int x1 = bit.Size.Height;
        if (ShowGuides) {
          //square low
          newgraph.DrawLine(PenRed, ox + bit.Width / 2, oy + bit.Height, ox + bit.Width / 2 - t / 2, oy + bit.Height - t / 2);
          newgraph.DrawLine(PenRed, ox + bit.Width / 2, oy + bit.Height, ox + bit.Width / 2 + t / 2, oy + bit.Height - t / 2);

          newgraph.DrawLine(PenRed, ox + bit.Width / 2 - t / 2, oy + bit.Height - t / 2, ox + bit.Width / 2, oy + bit.Height - t);
          newgraph.DrawLine(PenRed, ox + bit.Width / 2 + t / 2, oy + bit.Height - t / 2, ox + bit.Width / 2, oy + bit.Height - t);
        
         // newgraph.DrawLine(PenRed, ox + bit.Width / 2, oy + bit.Height, ox + bit.Width / 2 - t / 2, oy + bit.Height - t / 2);
         // newgraph.DrawLine(PenRed, ox + bit.Width / 2, oy + bit.Height, ox + bit.Width / 2 + t / 2, oy + bit.Height - t / 2);

         // newgraph.DrawLine(PenRed, ox + bit.Width / 2 - t / 2, oy + bit.Height - t / 2, ox + bit.Width / 2, oy + bit.Height - t);
         // newgraph.DrawLine(PenRed, ox + bit.Width / 2 + t / 2, oy + bit.Height - t / 2, ox + bit.Width / 2, oy + bit.Height - t);

          //square high
          newgraph.DrawLine(PenRed, ox + bit.Width / 2, oy + bit.Height - w, ox + bit.Width / 2 - t / 2, oy + bit.Height - t / 2 - w);
          newgraph.DrawLine(PenRed, ox + bit.Width / 2, oy + bit.Height - w, ox + bit.Width / 2 + t / 2, oy + bit.Height - t / 2 - w);

          newgraph.DrawLine(PenRed, ox + bit.Width / 2 - t / 2, oy + bit.Height - t / 2 - w, ox + bit.Width / 2, oy + bit.Height - t - w);
          newgraph.DrawLine(PenRed, ox + bit.Width / 2 + t / 2, oy + bit.Height - t / 2 - w, ox + bit.Width / 2, oy + bit.Height - t - w);



          //vertical
          newgraph.DrawLine(PenRed, ox + bit.Width / 2 - t / 2, oy + bit.Height - t / 2, ox + bit.Width / 2 - t / 2, oy + bit.Height - t / 2 - w);
          newgraph.DrawLine(PenRed, ox + bit.Width / 2 + t / 2, oy + bit.Height - t / 2, ox + bit.Width / 2 + t / 2, oy + bit.Height - t / 2 - w);
          newgraph.DrawLine(PenRed, ox + bit.Width / 2, oy + bit.Height - t, ox + bit.Width / 2, oy + bit.Height - t - w);

          //square height
          newgraph.DrawLine(Pens.Aqua, ox + bit.Width / 2, oy + bit.Height - m, ox + bit.Width / 2 - t / 2, oy + bit.Height - t / 2 - m);
          newgraph.DrawLine(Pens.Aqua, ox + bit.Width / 2, oy + bit.Height - m, ox + bit.Width / 2 + t / 2, oy + bit.Height - t / 2 - m);

          newgraph.DrawLine(Pens.Aqua, ox + bit.Width / 2 - t / 2, oy + bit.Height - t / 2 - m, ox + bit.Width / 2, oy + bit.Height - t - m);
          newgraph.DrawLine(Pens.Aqua, ox + bit.Width / 2 + t / 2, oy + bit.Height - t / 2 - m, ox + bit.Width / 2, oy + bit.Height - t - m);
        }



        DetailPictureBox.Image = newbit;
      }

      DetailTextBox.Clear();
      DetailTextBox.AppendText(String.Format("Name: {0}\n", item.Name));
      DetailTextBox.AppendText(String.Format("Cliloc: {0}\n", Cliloc.cliloc.GetString(StringList.Item2Cliloc(id)))); 
      if (bit!=null) DetailTextBox.AppendText(String.Format("size: {0}x{1}\n",bit.Width,bit.Height));
      DetailTextBox.AppendText(String.Format("Graphic: 0x{0:X4}/{0}\n", id));
      DetailTextBox.AppendText(String.Format("Height/Capacity: {0}\n", item.Height));
      DetailTextBox.AppendText(String.Format("Weight: {0}\n", item.Weight));
      DetailTextBox.AppendText(String.Format("Animation: {0}\n", item.Animation));
      DetailTextBox.AppendText(String.Format("Quality/Layer/Light: {0}\n", item.Quality));
      DetailTextBox.AppendText(String.Format("Quantity: {0}\n", item.Quantity));
      DetailTextBox.AppendText(String.Format("Hue: {0}\n", item.Hue));
      DetailTextBox.AppendText(String.Format("StackingOffset/Unk4: {0}\n", item.StackingOffset));
      DetailTextBox.AppendText(String.Format("Flags: {0}\n", item.Flags));
      if ((item.Flags & TileFlag.Animation) != 0) {
        Animdata.Data info = Animdata.GetAnimData(id);
        if (info != null)
          DetailTextBox.AppendText(String.Format("Animation FrameCount: {0} Interval: {1}\n", info.FrameCount, info.FrameInterval));
      }
    }




    private Tabs tabs;

    private void OnGotoClick(object sender, EventArgs e) {
      if (Utils.ConvertStringToInt(itemidBox.Text, out int graphic, 0, Ultima.Art.GetMaxItemID())) {
        bool res = false;
        if (tabs?.controlItemShowAlt != null)
          res = tabs.controlItemShowAlt.SearchGraphic(graphic);
        if (!res) {
          DialogResult result = MessageBox.Show("No item found", "Result", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
        }
      }
    }

    private void OnFindClick(object sender, EventArgs e) {
      bool res = false;
      if (tabs?.controlItemShowAlt != null) res = tabs.controlItemShowAlt.SearchName(itemnameBox.Text, true,1);
      if (!res) {
        DialogResult result = MessageBox.Show("No item found", "Result",MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
      }
    }

    private void OnNextClick(object sender, EventArgs e) {
      bool res = false;
      if (tabs?.controlItemShowAlt != null) res = tabs.controlItemShowAlt.SearchName(itemnameBox.Text, false,1);
      if (!res) {
        DialogResult result = MessageBox.Show("No item found", "Result",MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

      }
    }
    private void OnPrevClick(object sender, EventArgs e) {
      bool res = false;
      if (tabs?.controlItemShowAlt != null) res = tabs.controlItemShowAlt.SearchName(itemnameBox.Text, false,-1);
      if (!res) {
        DialogResult result = MessageBox.Show("No item found", "Result", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);

      }
    }





    private void onClickFindFree(object sender, EventArgs e) {
      if (ShowFreeSlots) {
        int i;
        if (MSelected.Count > 0)
          i = ItemList.IndexOf(MSelected[0]) + 1;
        else
          i = 0;
        for (; i < ItemList.Count; ++i) {
          if (!Art.IsValidStatic(ItemList[i])) {
            vScrollBar.Value = i / col + 1;
            SetSelected(ItemList[i]);
            break;
          }
        }
      } else {
        int id, i;
        if (MSelected.Count > 0) {
          id = MSelected[0] + 1;
          i = ItemList.IndexOf(MSelected[0]) + 1;
        } else {
          id = 0;
          i = 0;
        }
        for (; i < ItemList.Count; ++i, ++id) {
          if (id < ItemList[i]) {
            vScrollBar.Value = i / col + 1;
            SetSelected(ItemList[i]);
            break;
          }
        }
      }
    }

    private void OnClickReplace(object sender, EventArgs e) {
      if (MSelected.Count > 0) {
        using (OpenFileDialog dialog = new OpenFileDialog()) {
          dialog.Multiselect = false;
          dialog.Title = "Choose image file to replace";
          dialog.CheckFileExists = true;
          dialog.Filter = "Image files (*.tif;*.tiff;*.bmp;*.png)|*.tif;*.tiff;*.bmp;*.png";
          if (dialog.ShowDialog() == DialogResult.OK) {
            Bitmap bmp = new Bitmap(dialog.FileName);
            if (dialog.FileName.Contains(".bmp")) bmp = Utils.ConvertBmp(bmp);
            Art.ReplaceStatic(MSelected[0], bmp);
            FiddlerControls.Events.FireItemChangeEvent(this, MSelected[0]);
            pictureBox.Invalidate();
            Options.ChangedUltimaClass["Art"] = true;
          }
        }
      }
    }

    private void OnClickRemove(object sender, EventArgs e) {
      foreach (var selected in MSelected) {
        if (!Art.IsValidStatic(selected)) continue;
        UpdateDetail(selected);
        DialogResult result =
                    MessageBox.Show(String.Format("Are you sure to remove 0x{0:X}", selected),
                    "Save",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2);
        if (result == DialogResult.Yes) {
          Art.RemoveStatic(selected);
          FiddlerControls.Events.FireItemChangeEvent(this, selected);
          if (!ShowFreeSlots)
            ItemList.Remove(selected);

          pictureBox.Invalidate();
          Options.ChangedUltimaClass["Art"] = true;
        }
      }
      MSelected.Clear();
    }

    private void onTextChangedInsert(object sender, EventArgs e) {
      int index;
      if (Utils.ConvertStringToInt(InsertText.Text, out index, 0, Ultima.Art.GetMaxItemID())) {
        if (Art.IsValidStatic(index))
          InsertText.ForeColor = Color.Red;
        else
          InsertText.ForeColor = Color.Black;
      } else
        InsertText.ForeColor = Color.Red;
    }

    private void onKeyDownInsertText(object sender, KeyEventArgs e) {
      if (e.KeyCode == Keys.Enter) {
        int index;
        if (Utils.ConvertStringToInt(InsertText.Text, out index, 0, Ultima.Art.GetMaxItemID())) {
          if (Art.IsValidStatic(index))
            return;
          contextMenuStrip1.Close();
          using (OpenFileDialog dialog = new OpenFileDialog()) {
            dialog.Multiselect = false;
            dialog.Title = String.Format("Choose image file to insert at 0x{0:X}", index);
            dialog.CheckFileExists = true;
            dialog.Filter = "Image files (*.tif;*.tiff;*.bmp)|*.tif;*.tiff;*.bmp";
            if (dialog.ShowDialog() == DialogResult.OK) {
              Bitmap bmp = new Bitmap(dialog.FileName);
              if (dialog.FileName.Contains(".bmp"))
                bmp = Utils.ConvertBmp(bmp);
              Art.ReplaceStatic(index, bmp);
              FiddlerControls.Events.FireItemChangeEvent(this, index);
              Options.ChangedUltimaClass["Art"] = true;
              if (ShowFreeSlots) {
                SetSelected(index);
                vScrollBar.Value = index / col + 1;
                namelabel.Text = String.Format("Name: {0}", TileData.ItemTable[index].Name);
                graphiclabel.Text = String.Format("Graphic: 0x{0:X4} ({0})", index);
                UpdateDetail(index);
                pictureBox.Invalidate();
              } else {
                bool done = false;
                for (int i = 0; i < ItemList.Count; ++i) {
                  if (index < ItemList[i]) {
                    ItemList.Insert(i, index);
                    vScrollBar.Value = i / col + 1;
                    done = true;
                    break;
                  }
                }
                if (!done) {
                  ItemList.Add(index);
                  vScrollBar.Value = ItemList.Count / col + 1;
                }
                SetSelected(index);
                namelabel.Text = String.Format("Name: {0}", TileData.ItemTable[index].Name);
                graphiclabel.Text = String.Format("Graphic: 0x{0:X4} ({0})", index);
                UpdateDetail(index);
                pictureBox.Invalidate();
              }
            }
          }
        }
      }
    }

    private void onClickSave(object sender, EventArgs e) {
      DialogResult result =
                  MessageBox.Show("Are you sure? Will take a while", "Save",
                  MessageBoxButtons.YesNo,
                  MessageBoxIcon.Warning,
                  MessageBoxDefaultButton.Button2);
      if (result == DialogResult.Yes) {
        Cursor.Current = Cursors.WaitCursor;
        ProgressBar bar = new ProgressBar(Art.GetIdxLength(), "Save");
        Art.Save(FiddlerControls.Options.OutputPath);
        bar.Dispose();
        Cursor.Current = Cursors.Default;
        Options.ChangedUltimaClass["Art"] = false;
        MessageBox.Show(
            String.Format("Saved to {0}", FiddlerControls.Options.OutputPath),
            "Save",
            MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
      }
    }

    private void onClickSaveAs(object sender, EventArgs e) {
      DialogResult result =
                  MessageBox.Show("Are you sure? Will take a while", "Save",
                  MessageBoxButtons.YesNo,
                  MessageBoxIcon.Warning,
                  MessageBoxDefaultButton.Button2);
      if (result == DialogResult.Yes) {
        Cursor.Current = Cursors.WaitCursor;
        ProgressBar bar = new ProgressBar(Art.GetIdxLength(), "Save");

        if (Art.IsUOP()) Art.SaveMUL(FiddlerControls.Options.OutputPath);
        else Art.SaveUOP(FiddlerControls.Options.OutputPath);
        bar.Dispose();
        Cursor.Current = Cursors.Default;

        MessageBox.Show(
            String.Format("Saved to {0}", FiddlerControls.Options.OutputPath),
            "Save",
            MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
      }
    }

    private void onClickShowFreeSlots(object sender, EventArgs e) {
      if (ShowFreeSlots) {
        for (int j = 0; j < Ultima.Art.GetMaxItemID() + 1; ++j) {
          if (ItemList.Count > j) {
            if (ItemList[j] != j)
              ItemList.Insert(j, j);
          } else
            ItemList.Insert(j, j);
        }
        vScrollBar.Maximum = ItemList.Count / col + 1;
        pictureBox.Invalidate();
      } else {
        Reload();
      }
    }



    private void onClickSetHue(object sender, EventArgs e) {
      Form   showform2 = new HuePopUpItem(this, defHue);
      showform2.TopMost = true;
      showform2.Show();
    }

    private void extract_Image_ClickBmp(object sender, EventArgs e) { extract_image("bmp", false); }
    private void extract_Image_ClickTiff(object sender, EventArgs e) { extract_image("tiff", false); }
    private void extract_Image_ClickJpg(object sender, EventArgs e) { extract_image("jpg", false); }
    private void extract_image_ClickPNG(object sender, EventArgs e) {extract_image("png", false);}

    private void extract_HuedImage_ClickBmp(object sender, EventArgs e) { extract_image("bmp", true); }
    private void extract_HuedImage_ClickTiff(object sender, EventArgs e) { extract_image("tiff", true); }
    private void extract_HuedImage_ClickJpg(object sender, EventArgs e) { extract_image("jpg", true); }
    private void extract_Huedimage_ClickPNG(object sender, EventArgs e) { extract_image("png", true); }

    private void extract_image(string ext,bool hued) {
      List<string> files = new List<string>();

      ImageFormat format = ImageFormat.Png;

      switch (ext) {
      case "png": format= ImageFormat.Png; break;
      case "bmp": format = ImageFormat.Bmp; break;
      case "jpg": format = ImageFormat.Jpeg; break;
      case "tiff": format = ImageFormat.Tiff; break;
      }
      string huestr = "";
      if (hued && defHue >= 0) huestr = string.Format("_{0}", defHue);
      else hued = false;
      foreach (var selected in MSelected) {

        if (!Art.IsValidStatic(selected)) continue;
        string path = FiddlerControls.Options.OutputPath;
        string file = String.Format("Item_{0,5:D5}{2}.{1}", selected, ext, huestr);
        string FileName = Path.Combine(path, file);
        Bitmap bit = new Bitmap(Art.GetStatic(selected));
        if (bit == null) continue;
        if (hued) {
          ItemData item = TileData.ItemTable[selected];
          Bitmap b2 = new Bitmap(bit);
          Hue hue = Ultima.Hues.List[defHue];
          hue.ApplyTo(b2, item.Flags.HasFlag(TileFlag.PartialHue));
          bit.Dispose();
          bit= b2;
        }

        files.Add(file);
        switch (ext) {
        case "tiff": Tiff.Write(FileName, bit); break;
        default:bit.Save(FileName, format); break;
      }
          bit.Dispose();

      }
      MessageBox.Show(
          String.Format("Item saved to {0} {1}", FiddlerControls.Options.OutputPath, string.Join(", ", files.ToArray())),
          "Saved",
          MessageBoxButtons.OK,
          MessageBoxIcon.Information,
          MessageBoxDefaultButton.Button1);
    }

    private void OnClickCrossSelect(object sender, EventArgs e) { if (MSelected.Count == 1)
        tabs?.CrossSelectItem(MSelected[0]);

    }
   

    private void OnClick_SaveAllBmp(object sender, EventArgs e) {
      using (FolderBrowserDialog dialog = new FolderBrowserDialog()) {
        dialog.Description = "Select directory";
        dialog.ShowNewFolderButton = true;
        if (dialog.ShowDialog() == DialogResult.OK) {
          Cursor.Current = Cursors.WaitCursor;
          ProgressBar bar = new ProgressBar(ItemList.Count, "Export to bmp", false);
          for (int i = 0; i < ItemList.Count; ++i) {
            FiddlerControls.Events.FireProgressChangeEvent(i);
            Application.DoEvents();
            int index = ItemList[i];
            if (Art.IsValidStatic(index)) {
              string FileName = Path.Combine(dialog.SelectedPath, String.Format("Item_{0,5:D5}.bmp", index));
              Bitmap bit = new Bitmap(Ultima.Art.GetStatic(index));
              if (bit != null)
                bit.Save(FileName, ImageFormat.Bmp);
              bit.Dispose();
            }
          }
          bar.Dispose();
          Cursor.Current = Cursors.Default;
          MessageBox.Show(String.Format("All Item saved to {0}", dialog.SelectedPath), "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
        }
      }
    }

    private void OnClick_SaveAllTiff(object sender, EventArgs e) {
      using (FolderBrowserDialog dialog = new FolderBrowserDialog()) {
        dialog.Description = "Select directory";
        dialog.ShowNewFolderButton = true;
        if (dialog.ShowDialog() == DialogResult.OK) {
          Cursor.Current = Cursors.WaitCursor;
          ProgressBar bar = new ProgressBar(ItemList.Count, "Export to tiff", false);
          for (int i = 0; i < ItemList.Count; ++i) {
            FiddlerControls.Events.FireProgressChangeEvent(i);
            Application.DoEvents();
            int index = ItemList[i];
            if (Art.IsValidStatic(index)) {
              string FileName = Path.Combine(dialog.SelectedPath, String.Format("Item_{0,5:D5}.tiff", index));
              Bitmap bit = new Bitmap(Ultima.Art.GetStatic(index));
              if (bit != null)
                bit.Save(FileName, ImageFormat.Tiff);
              bit.Dispose();
            }
          }
          bar.Dispose();
          Cursor.Current = Cursors.Default;
          MessageBox.Show(String.Format("All Item saved to {0}", dialog.SelectedPath), "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
        }
      }
    }

    private void OnClick_SaveAllJpg(object sender, EventArgs e) {
      using (FolderBrowserDialog dialog = new FolderBrowserDialog()) {
        dialog.Description = "Select directory";
        dialog.ShowNewFolderButton = true;
        if (dialog.ShowDialog() == DialogResult.OK) {
          Cursor.Current = Cursors.WaitCursor;
          ProgressBar bar = new ProgressBar(ItemList.Count, "Export to jpeg", false);
          for (int i = 0; i < ItemList.Count; ++i) {
            FiddlerControls.Events.FireProgressChangeEvent(i);
            Application.DoEvents();
            int index = ItemList[i];
            if (Art.IsValidStatic(index)) {
              string FileName = Path.Combine(dialog.SelectedPath, String.Format("Item_{0,5:D5}.Jpg", index));
              Bitmap bit = new Bitmap(Ultima.Art.GetStatic(index));
              if (bit != null)
                bit.Save(FileName, ImageFormat.Jpeg);
              bit.Dispose();
            }
          }
          bar.Dispose();
          Cursor.Current = Cursors.Default;
          MessageBox.Show(String.Format("All Item saved to {0}", dialog.SelectedPath), "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
        }
      }
    }

    private void OnClick_SaveAllPNG(object sender, EventArgs e) {
      using (FolderBrowserDialog dialog = new FolderBrowserDialog()) {
        dialog.Description = "Select directory";
        dialog.ShowNewFolderButton = true;
        if (dialog.ShowDialog() == DialogResult.OK) {
          Cursor.Current = Cursors.WaitCursor;
          ProgressBar bar = new ProgressBar(ItemList.Count, "Export to png", false);
          for (int i = 0; i < ItemList.Count; ++i) {
            FiddlerControls.Events.FireProgressChangeEvent(i);
            Application.DoEvents();
            int index = ItemList[i];
            if (Art.IsValidStatic(index)) {
              string FileName = Path.Combine(dialog.SelectedPath, String.Format("Item_{0,5:D5}.png", index));
              Bitmap bit = new Bitmap(Ultima.Art.GetStatic(index));
              if (bit != null)
                bit.Save(FileName, ImageFormat.Png);
              bit.Dispose();
            }
          }
          bar.Dispose();
          Cursor.Current = Cursors.Default;
          MessageBox.Show(String.Format("All Item saved to {0}", dialog.SelectedPath), "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
        }
      }
    }


    #region Preloader
    private void OnClickPreload(object sender, EventArgs e) {
      if (PreLoader.IsBusy)
        return;
      ProgressBar.Minimum = 1;
      ProgressBar.Maximum = ItemList.Count;
      ProgressBar.Step = 1;
      ProgressBar.Value = 1;
      ProgressBar.Visible = true;
      PreLoader.RunWorkerAsync();
    }

    private void PreLoaderDoWork(object sender, DoWorkEventArgs e) {
      foreach (int item in ItemList) {
        Art.GetStatic(item);
        PreLoader.ReportProgress(1);
      }
    }

    private void PreLoaderProgressChanged(object sender, ProgressChangedEventArgs e) {
      ProgressBar.PerformStep();
    }

    private void PreLoaderCompleted(object sender, RunWorkerCompletedEventArgs e) {
      ProgressBar.Visible = false;
    }
    #endregion


  }
}
