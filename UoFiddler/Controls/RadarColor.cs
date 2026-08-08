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
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using Ultima;
using WinControls;

/*
radar color
        private void OnClickSelectItemsTab(object sender, EventArgs e)
        private void OnClickSelectItemTiledataTab(object sender, EventArgs e)
        private void OnClickSelectLandtilesTab(object sender, EventArgs e)
        private void OnClickSelectLandTiledataTab(object sender, EventArgs e)
   
  tile data
  - select in items
  - select in radar color
  anim data no(add to add/remove thing)
  - sekect in tile data
  - anim
  - radar
  - gump
  */


namespace FiddlerControls {
  public partial class RadarColor : UserControl {
    public RadarColor(Tabs tabs) {
      this.tabs = tabs;
      InitializeComponent();
      SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
      refMarker = this;
    }

    private int SelectedIndex = -1;
    private static RadarColor refMarker;

    private Tabs tabs;
    private BoxItem[] allLand;
    private BoxItem[] allItem;

    public bool isLoaded { get; private set; } = false;

        [Browsable(false),
        DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    private short _CurrColor = -1; //track change
    private bool updating = false; //when the numericUpDownR etc get set, they also fire events, this blocks it from getting here or "saving" those intermediate values
    public short CurrColor {
      get { return _CurrColor; }
      set {
        if (updating) {
          Console.WriteLine("currcolor updating {0}", value);
        } else if (_CurrColor != value) {
          updating = true;
          Console.WriteLine("currcolor set {0} ({1})", value, _CurrColor);
          _CurrColor = value;
          numericUpDownShortCol.Value = _CurrColor;
          Color col = Ultima.Hues.HueToColor(_CurrColor);
          pictureBoxColor.BackColor = col;
          numericUpDownR.Value = col.R;
          numericUpDownG.Value = col.G;
          numericUpDownB.Value = col.B;
          updating = false;
        } else {
          Console.WriteLine("currcolor stays {0}", _CurrColor);
        }
      }
    }


    public void Select(int graphic, bool land) {
      if (!refMarker.isLoaded)
        refMarker.OnLoad(refMarker, EventArgs.Empty);
      int index = 0;
      if (land) {
        for (int i = index; i < refMarker.listBoxLand.Items.Count; ++i) {
          BoxItem node = (BoxItem)refMarker.listBoxLand.Items[i];
          if ((int)node.id == graphic) {
            refMarker.tabControl2.SelectTab(1);
            refMarker.listBoxLand.SelectedIndex = i;
            break;
          }
        }
      } else {
        for (int i = index; i < refMarker.listBoxItem.Items.Count; ++i) {
          BoxItem node = (BoxItem)refMarker.listBoxItem.Items[i];
          if ((int)node.id == graphic) {
            refMarker.tabControl2.SelectTab(0);
            refMarker.listBoxItem.SelectedIndex = i;
            break;
          }
        }
      }
    }
    private void Reload() {
      if (isLoaded)
        OnLoad(this, new MyEventArgs(MyEventArgs.TYPES.FORCERELOAD));
    }

    public void OnLoad(object sender, EventArgs e) {
      MyEventArgs _args = e as MyEventArgs;
      if (isLoaded && (_args == null || _args.Type != MyEventArgs.TYPES.FORCERELOAD))
        return;
      Cursor.Current = Cursors.WaitCursor;
      Options.LoadedUltimaClass["TileData"] = true;
      Options.LoadedUltimaClass["Art"] = true;
      Options.LoadedUltimaClass["RadarColor"] = true;

      listBoxItem.BeginUpdate();
      listBoxItem.Items.Clear();
      if (TileData.ItemTable != null) {
        BoxItem[] nodes = new BoxItem[Art.GetMaxItemID() + 1];
        for (int i = 0; i < Art.GetMaxItemID() + 1; ++i) {
          BoxItem node = new BoxItem(i, TileData.ItemTable[i].Name);
          nodes[i] = node;
        }
        listBoxItem.Items.AddRange(nodes);
        allItem = nodes;
      }
      listBoxItem.EndUpdate();
      listBoxLand.BeginUpdate();
      listBoxLand.Items.Clear();
      if (TileData.LandTable != null) {
        BoxItem[] nodes = new BoxItem[TileData.LandTable.Length];
        for (int i = 0; i < TileData.LandTable.Length; ++i) {
          BoxItem node = new BoxItem(i, TileData.LandTable[i].Name);
          nodes[i] = node;
        }
        listBoxLand.Items.AddRange(nodes);
        allLand = nodes;
      }
      listBoxLand.EndUpdate();
      if (!isLoaded)
        FiddlerControls.Events.FilePathChangeEvent += new FiddlerControls.Events.FilePathChangeHandler(OnFilePathChangeEvent);
      isLoaded = true;
      Cursor.Current = Cursors.Default;
    }

    private void OnFilePathChangeEvent() {
      Reload();
    }

    private void listBoxLand_DrawItem(object sender, DrawItemEventArgs e) {
      BoxItem bi = (BoxItem)listBoxLand.Items[e.Index];
      DrawBox(e, bi);
    }
    private void listBoxItem_DrawItem(object sender, DrawItemEventArgs e) {
      BoxItem bi = (BoxItem)listBoxItem.Items[e.Index];
      DrawBox(e, bi);
    }
    private void DrawBox(DrawItemEventArgs e, BoxItem bi) {
      e.DrawBackground();
      e.DrawFocusRectangle();
      Color c = bi.changed ? Color.Red : Color.Black;
      if (bi.changed) Console.WriteLine("changed {0}",bi.ToString()); else Console.WriteLine("org {0}",bi.ToString());
      e.Graphics.DrawString(bi.ToString(), e.Font, new SolidBrush(c), e.Bounds);
    }

    private void AfterSelectTreeViewitem(object sender, EventArgs e) {
      Console.WriteLine("Y10");
      SelectedIndex = listBoxItem.SelectedIndex;
      try {
        Bitmap bit = Art.GetStatic(SelectedIndex);
        Bitmap newbit = new Bitmap(pictureBoxArt.Size.Width, pictureBoxArt.Size.Height);
        Graphics newgraph = Graphics.FromImage(newbit);
        newgraph.Clear(Color.FromArgb(-1));
        newgraph.DrawImage(bit, (pictureBoxArt.Size.Width - bit.Width) / 2, 1);
        pictureBoxArt.Image = newbit;
      } catch {
        pictureBoxArt.Image = new Bitmap(pictureBoxArt.Width, pictureBoxArt.Height);
      }
            CurrColor = RadarCol.GetItemColor(SelectedIndex);

    }

    private void AfterSelectTreeViewLand(object sender, EventArgs e) {
      Console.WriteLine("Y11");
      SelectedIndex = listBoxLand.SelectedIndex;
      try {
        Bitmap bit = Art.GetLand(SelectedIndex);
        Bitmap newbit = new Bitmap(pictureBoxArt.Size.Width, pictureBoxArt.Size.Height);
        Graphics newgraph = Graphics.FromImage(newbit);
        newgraph.Clear(Color.FromArgb(-1));
        newgraph.DrawImage(bit, (pictureBoxArt.Size.Width - bit.Width) / 2, 1);
        pictureBoxArt.Image = newbit;
      } catch {
        pictureBoxArt.Image = new Bitmap(pictureBoxArt.Width, pictureBoxArt.Height);
      }
            CurrColor = RadarCol.GetLandColor(SelectedIndex);

    }

    private void OnClickMeanColor(object sender, EventArgs e) {
      Bitmap image;
      if (tabControl2.SelectedIndex == 0) {
        SelectedIndex = listBoxItem.SelectedIndex;
        image = Art.GetStatic(SelectedIndex);
      } else {
        SelectedIndex = listBoxLand.SelectedIndex;
        image = Art.GetLand(SelectedIndex);
      }
      if (image == null)
        return;
      unsafe {
        BitmapData bd = image.LockBits(new Rectangle(0, 0, image.Width, image.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
        uint* line = (uint*)bd.Scan0;
        int delta = bd.Stride >> 2;
        uint* cur = line;
        uint meanr = 0;
        uint meang = 0;
        uint meanb = 0;
        uint count = 0;
        for (int y = 0; y < image.Height; ++y, line += delta) {
          cur = line;
          for (int x = 0; x < image.Width; ++x) {
            if (cur[x] != 0) {
              meanr += HueHelper.HueToColorR(cur[x]);
              meang += HueHelper.HueToColorG(cur[x]);
              meanb += HueHelper.HueToColorB(cur[x]);
              ++count;
            }
          }
        }
        image.UnlockBits(bd);
        meanr /= count;
        meang /= count;
        meanb /= count;
        Color col = Color.FromArgb((int)meanr, (int)meang, (int)meanb);
        SaveColor(Ultima.Hues.ColorToHue(col));
      }
    }

    private void onClickSaveFile(object sender, EventArgs e) {
      string path = FiddlerControls.Options.OutputPath;
      string FileName = Path.Combine(path, "radarcol.mul");
      Ultima.RadarCol.Save(FileName);
      MessageBox.Show(
          String.Format("RadarCol saved to {0}", FileName),
          "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information,
          MessageBoxDefaultButton.Button1);
      Options.ChangedUltimaClass["RadarCol"] = false;
      foreach (var v in allLand) v.changed = false;
      foreach (var v in allItem) v.changed = false;
    }

    private void SaveColor(short col) {
      if (SelectedIndex >= 0) {
        if (tabControl2.SelectedIndex == 0) {
          short cc = RadarCol.GetItemColor(SelectedIndex);
          if (cc != col) {
            CurrColor = col;
            Options.ChangedUltimaClass["RadarCol"] = true;
            RadarCol.SetItemColor(SelectedIndex, col);
            BoxItem b = (BoxItem)listBoxItem.SelectedItem;
            b.changed = true;
           // listBoxItem.Invalidate();
          }
        } else {
          short cc = RadarCol.GetLandColor(SelectedIndex);
          if (cc != col) {
            CurrColor = col;
            Options.ChangedUltimaClass["RadarCol"] = true;
            RadarCol.SetLandColor(SelectedIndex, col);
            BoxItem b = (BoxItem)listBoxLand.SelectedItem;
            b.changed = true;
          //  listBoxLand.Invalidate();
          }
        }
      }
    }

    private void onChangeR(object sender, EventArgs e) {
      if (!updating) {
        Color col = Color.FromArgb((int)numericUpDownR.Value, (int)numericUpDownG.Value, (int)numericUpDownB.Value);
        SaveColor(Ultima.Hues.ColorToHue(col));
      }
    }

    private void OnChangeG(object sender, EventArgs e) {
      if (!updating) {
        Color col = Color.FromArgb((int)numericUpDownR.Value, (int)numericUpDownG.Value, (int)numericUpDownB.Value);
        SaveColor(Ultima.Hues.ColorToHue(col));
      }
    }

    private void OnChangeB(object sender, EventArgs e) {
      if (!updating) {
        Color col = Color.FromArgb((int)numericUpDownR.Value, (int)numericUpDownG.Value, (int)numericUpDownB.Value);
        SaveColor(Ultima.Hues.ColorToHue(col));
      }
    }

    private void OnNumericShortColChanged(object sender, EventArgs e) {
      if (!updating) {
        SaveColor((short)numericUpDownShortCol.Value);
      }
    }

    private void OnClickmeanColorFromTo(object sender, EventArgs e) {
      int from, to;
      if ((Utils.ConvertStringToInt(textBoxMeanFrom.Text, out from, 0, 0x4000)) &&
          (Utils.ConvertStringToInt(textBoxMeanTo.Text, out to, 0, 0x4000))) {
        if (to < from) {
          int temp = from;
          from = to;
          to = temp;
        }
        int gmeanr = 0;
        int gmeang = 0;
        int gmeanb = 0;
        for (int i = from; i < to; ++i) {
          Bitmap image;
          if (tabControl2.SelectedIndex == 0)
            image = Art.GetStatic(i);
          else
            image = Art.GetLand(i);
          if (image == null)
            continue;
          unsafe {
            BitmapData bd = image.LockBits(new Rectangle(0, 0, image.Width, image.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            uint* line = (uint*)bd.Scan0;
            int delta = bd.Stride >> 2;
            uint* cur = line;
            uint meanr = 0;
            uint meang = 0;
            uint meanb = 0;
            uint count = 0;
            for (int y = 0; y < image.Height; ++y, line += delta) {
              cur = line;
              for (int x = 0; x < image.Width; ++x) {
                if (cur[x] != 0) {
                  meanr += HueHelper.HueToColorR(cur[x]);
                  meang += HueHelper.HueToColorG(cur[x]);
                  meanb += HueHelper.HueToColorB(cur[x]);
                  ++count;
                }
              }
            }
            image.UnlockBits(bd);
            meanr /= count;
            meang /= count;
            meanb /= count;
            gmeanr += (int)meanr;
            gmeang += (int)meang;
            gmeanb += (int)meanb;
          }
        }
        gmeanr = gmeanr / (to - from);
        gmeang = gmeang / (to - from);
        gmeanb = gmeanb / (to - from);
        Color col = Color.FromArgb(gmeanr, gmeang, gmeanb);
        SaveColor(Ultima.Hues.ColorToHue(col));
      }
    }

    private void OnClickSelectItemsTab(object sender, EventArgs e) {
      int index = (int)listBoxItem.SelectedIndex;
      tabs?.CrossSelectItem(index);
      }

    private void OnClickSelectLandtilesTab(object sender, EventArgs e) {
      int index = (int)listBoxLand.SelectedIndex;
tabs?.CrossSelectLand(index);
      }

    private void OnClickImport(object sender, EventArgs e) {
      OpenFileDialog dialog = new OpenFileDialog();
      dialog.Multiselect = false;
      dialog.Title = "Choose csv file to import";
      dialog.CheckFileExists = true;
      dialog.Filter = "csv files (*.csv)|*.csv";
      if (dialog.ShowDialog() == DialogResult.OK) {
        Options.ChangedUltimaClass["RadarCol"] = true;
        Ultima.RadarCol.ImportFromCSV(dialog.FileName);
        if (tabControl2.SelectedTab == tabControl2.TabPages[0]) {

          AfterSelectTreeViewitem(this, null);
        } else {

          AfterSelectTreeViewLand(this, null);
        }
      }
      dialog.Dispose();
    }

    private void OnClickExport(object sender, EventArgs e) {
      string path = FiddlerControls.Options.OutputPath;
      string FileName = Path.Combine(path, "RadarColor.csv");
      Ultima.RadarCol.ExportToCSV(FileName);
      MessageBox.Show(String.Format("RadarColor saved to {0}", FileName), "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
    }
  }
}
