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
using System.Drawing;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Ultima;
using WinControls;

namespace FiddlerControls
{
  public partial class TileDatas : UserControl {
    //FiddlerControls.Cliloc cliloc; //inited by window creation flow
    public TileDatas(Tabs tabs) {
      this.tabs = tabs;
      //Console.WriteLine("X20");
      SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
      InitializeComponent();
      checkedListBox1.BeginUpdate();
      checkedListBox1.Items.Clear();
      string[] EnumNames = System.Enum.GetNames(typeof(TileFlag));
      for (int i = 1; i < EnumNames.Length; ++i) {
        checkedListBox1.Items.Add(EnumNames[i], false);
      }
      checkedListBox1.EndUpdate();
      checkedListBox2.BeginUpdate();
      checkedListBox2.Items.Clear();
      checkedListBox2.Items.Add(System.Enum.GetName(typeof(TileFlag), TileFlag.Damaging), false);
      checkedListBox2.Items.Add(System.Enum.GetName(typeof(TileFlag), TileFlag.Wet), false);
      checkedListBox2.Items.Add(System.Enum.GetName(typeof(TileFlag), TileFlag.Impassable), false);
      checkedListBox2.Items.Add(System.Enum.GetName(typeof(TileFlag), TileFlag.Wall), false);
      checkedListBox2.Items.Add(System.Enum.GetName(typeof(TileFlag), TileFlag.NoDiagonal), false);
      checkedListBox2.EndUpdate();
      refMarker = this;


      saveDirectlyOnChangesToolStripMenuItem.Checked = Options.TileDataDirectlySaveOnChange;
      saveDirectlyOnChangesToolStripMenuItem.CheckedChanged += SaveDirectlyOnChangesToolStripMenuItemOnCheckedChanged;
    }

    private static TileDatas refMarker = null;
    private bool ChangingIndex = false;
    private bool Loaded = false;

    public bool isLoaded { get { return Loaded; } }


    private int? reselectGraphic = null;
    private bool? reselectGraphicLand = null;
    public void Select(int graphic, bool land) {
      //Console.WriteLine("X2");
      if (!refMarker.isLoaded) {
        refMarker.OnLoad(refMarker, EventArgs.Empty);
        refMarker.reselectGraphic = graphic;
        refMarker.reselectGraphicLand = land;
      }

      SearchGraphic(graphic, land);
    }
    public static bool SearchGraphic(int graphic, bool land) {
      //Console.WriteLine("X21");
      //int index = 0;
      if (land) {
        for (int i = 0; i < refMarker.listBoxLand.Items.Count; i++) {
          BoxItem b = (BoxItem)refMarker.listBoxLand.Items[i];
          if (b.id == graphic) {
            refMarker.listBoxLand.SelectedIndex = i;
            return true;
          }
        }


      } else {

        for (int i = 0; i < refMarker.listBoxItem.Items.Count; i++) {
          BoxItem b = (BoxItem)refMarker.listBoxItem.Items[i];
          if (b.id == graphic) {
            refMarker.listBoxItem.SelectedIndex = i;
            return true;
          }
        }

      }
      return false;
    }

    public static bool SearchName(string name, bool next, bool land) {
      //Console.WriteLine("X22");
      int index = 0;
      Regex regex = new Regex(@name, RegexOptions.IgnoreCase);
      if (land) {
        index = 0;
        if (next) index = refMarker.listBoxLand.SelectedIndex + 1;
        for (int i = index; i < refMarker.listBoxLand.Items.Count; i++) {
          BoxItem b = (BoxItem)refMarker.listBoxLand.Items[i];
          if (regex.IsMatch(b.Name)) {
            refMarker.tabcontrol.SelectTab(1);
            refMarker.listBoxLand.SelectedIndex = i;

            return true;
          }

        }


      } else {
        //int s_index=0;
        if (next) index = refMarker.listBoxItem.SelectedIndex + 1;
        for (int i = index; i < refMarker.listBoxItem.Items.Count; i++) {
          BoxItem b = (BoxItem)refMarker.listBoxItem.Items[i];
          if (regex.IsMatch(b.Name)) {
            refMarker.tabcontrol.SelectTab(1);
            refMarker.listBoxItem.SelectedIndex = i;

            return true;
          }

        }

      }
      return false;
    }

    public static void ApplyFilterItem(ItemData item) {
      //Console.WriteLine("X23");

      int id = -1;
      int selected = -1;
      if (refMarker.listBoxItem.SelectedIndex >= 0) {
        BoxItem bi = (BoxItem)refMarker.listBoxItem.SelectedItem;
        id = bi.id;
      }
      //Console.WriteLine("Selected {0} {1}", refMarker.listBoxItem.SelectedIndex, id);
      refMarker.listBoxItem.BeginUpdate();
      refMarker.listBoxItem.Items.Clear();

      for (int i = 0; i < TileData.ItemTable.Length; ++i) {
        if (!String.IsNullOrEmpty(item.Name)) {
          if (!TileData.ItemTable[i].Name.ToLower().Contains(item.Name.ToLower()))
            continue;
        }
        if (item.Animation != 0) {
          if (TileData.ItemTable[i].Animation != item.Animation)
            continue;
        }
        if (item.Weight != 0) {
          if (TileData.ItemTable[i].Weight != item.Weight)
            continue;
        }
        if (item.Quality != 0) {
          if (TileData.ItemTable[i].Quality != item.Quality)
            continue;
        }
        if (item.Quantity != 0) {
          if (TileData.ItemTable[i].Quantity != item.Quantity)
            continue;
        }
        if (item.Hue != 0) {
          if (TileData.ItemTable[i].Hue != item.Hue)
            continue;
        }
        if (item.StackingOffset != 0) {
          if (TileData.ItemTable[i].StackingOffset != item.StackingOffset)
            continue;
        }
        if (item.Value != 0) {
          if (TileData.ItemTable[i].Value != item.Value)
            continue;
        }
        if (item.Height != 0) {
          if (TileData.ItemTable[i].Height != item.Height)
            continue;
        }
        if (item.MiscData != 0) {
          if (TileData.ItemTable[i].MiscData != item.MiscData)
            continue;
        }
        if (item.Unk2 != 0) {
          if (TileData.ItemTable[i].Unk2 != item.Unk2)
            continue;
        }
        if (item.Unk3 != 0) {
          if (TileData.ItemTable[i].Unk3 != item.Unk3)
            continue;
        }
        if (item.Flags != 0) {
          if ((TileData.ItemTable[i].Flags & item.Flags) == 0)
            continue;
        }
        if (refMarker.allItem[i].id == id) selected = refMarker.listBoxItem.Items.Count;
        refMarker.listBoxItem.Items.Add(refMarker.allItem[i]);
      }
      refMarker.listBoxItem.EndUpdate();
      refMarker.listBoxItem.SelectedIndex = selected;
      //Console.WriteLine("Selected {0} {1}", refMarker.listBoxItem.SelectedIndex, id);

    }

    public static void ApplyFilterLand(LandData land) {
      //Console.WriteLine("X24");

      int id = -1;
      int selected = -1;
      if (refMarker.listBoxLand.SelectedIndex >= 0) {
        BoxItem bi = (BoxItem)refMarker.listBoxLand.SelectedItem;
        id = bi.id;
      }
      //Console.WriteLine("Selected {0} {1}", refMarker.listBoxLand.SelectedIndex, id);
      refMarker.listBoxLand.BeginUpdate();
      refMarker.listBoxLand.Items.Clear();
      for (int i = 0; i < TileData.LandTable.Length; ++i) {
        if (!String.IsNullOrEmpty(land.Name)) {
          if (!TileData.LandTable[i].Name.ToLower().Contains(land.Name.ToLower()))
            continue;
        }
        if (land.TextureID != 0) {
          if (TileData.LandTable[i].TextureID != land.TextureID)
            continue;
        }
        if (land.Flags != 0) {
          if ((TileData.LandTable[i].Flags & land.Flags) == 0)
            continue;
        }
        //BoxItem node = new BoxItem( i, TileData.LandTable[i].Name);
        if (refMarker.allLand[i].id == id) selected = refMarker.listBoxLand.Items.Count;
        refMarker.listBoxLand.Items.Add(refMarker.allItem[i]);
      }
      refMarker.listBoxLand.EndUpdate();
      refMarker.listBoxLand.SelectedIndex = selected;
      //Console.WriteLine("Selected {0} {1}", refMarker.listBoxLand.SelectedIndex, id);

    }

    private void Reload() {
      //Console.WriteLine("X4");
      if (Loaded)
        OnLoad(this, new MyEventArgs(MyEventArgs.TYPES.FORCERELOAD));
    }

    BoxItem[] allLand;
    BoxItem[] allItem;

    public void OnLoad(object sender, EventArgs e) {
      Console.WriteLine("onload {");
      if (reselectGraphic != null && reselectGraphicLand != null) {
        SearchGraphic(reselectGraphic.Value, reselectGraphicLand.Value);
        reselectGraphic = null;
        reselectGraphicLand = null;
      }

      MyEventArgs _args = e as MyEventArgs;
      if (Loaded && (_args == null || _args.Type != MyEventArgs.TYPES.FORCERELOAD))
        return;
      Cursor.Current = Cursors.WaitCursor;
      Options.LoadedUltimaClass["TileData"] = true;
      Options.LoadedUltimaClass["Art"] = true;
      listBoxItem.BeginUpdate();
      listBoxItem.Items.Clear();
      if (TileData.ItemTable != null) {
        BoxItem[] nodes = new BoxItem[TileData.ItemTable.Length];
        for (int i = 0; i < TileData.ItemTable.Length; ++i) {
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
      if (!Loaded) {
        FiddlerControls.Events.FilePathChangeEvent += new FiddlerControls.Events.FilePathChangeHandler(OnFilePathChangeEvent);
        FiddlerControls.Events.TileDataChangeEvent += new FiddlerControls.Events.TileDataChangeHandler(OnTileDataChangeEvent);
      }
      Loaded = true;
      Cursor.Current = Cursors.Default;
      Console.WriteLine("onload }");

    }

    private void OnFilePathChangeEvent() {
      //Console.WriteLine("X26");
      Reload();
    }

    private void OnTileDataChangeEvent(object sender, int index) {
      //Console.WriteLine("X3");

      if (!Loaded)
        return;
      if (sender.Equals(this))
        return;
      if (index > 0x3FFF) //items
      {

        BoxItem b = (BoxItem)listBoxItem.SelectedItem;
        if (b.id == index) //-0x4000?
        {
          AfterSelectTreeViewItem(this, null);
        }

      } else {
        BoxItem b = (BoxItem)listBoxLand.SelectedItem;
        if (b.id == index) {

          TileData_selectionChanged(this, null);
        }

      }
    }

    private void AfterSelectTreeViewItem(object sender, EventArgs e) {
      Console.WriteLine("X6");
      BoxItem b = (BoxItem)listBoxItem.SelectedItem;
      if (b == null) return;
      int index = b.id;
      try {
        Bitmap bit = Ultima.Art.GetStatic(index);
        Bitmap newbit = new Bitmap(pictureBoxItem.Size.Width, pictureBoxItem.Size.Height);
        Graphics newgraph = Graphics.FromImage(newbit);
        newgraph.Clear(Color.FromArgb(-1));
        newgraph.DrawImage(bit, (pictureBoxItem.Size.Width - bit.Width) / 2, 1);
        pictureBoxItem.Image = newbit;
      } catch {
        pictureBoxItem.Image = new Bitmap(pictureBoxItem.Width, pictureBoxItem.Height);
      }
      ItemData data = TileData.ItemTable[index];
      ChangingIndex = true;
      textBoxName.Text = data.Name;
      textBoxAnim.Text = data.Animation.ToString();
      textBoxWeight.Text = data.Weight.ToString();
      textBoxQuality.Text = data.Quality.ToString();
      textBoxQuantity.Text = data.Quantity.ToString();
      textBoxHue.Text = data.Hue.ToString();
      textBoxStackOff.Text = data.StackingOffset.ToString();
      textBoxValue.Text = data.Value.ToString();
      textBoxHeigth.Text = data.Height.ToString();
      textBoxUnk1.Text = data.MiscData.ToString();
      textBoxUnk2.Text = data.Unk2.ToString();
      textBoxUnk3.Text = data.Unk3.ToString();
      textBoxUnk1HSA.Text = data.Unk1.ToString();


      tb_cliloc.Text = Cliloc.cliloc.GetString(StringList.Item2Cliloc(index)); //need to get version from fiddler cliloc
      Console.WriteLine("get cliloc {0} {1}", index, tb_cliloc.Text);
      Array EnumValues = System.Enum.GetValues(typeof(TileFlag));
      for (int i = 1; i < EnumValues.Length; ++i) {
        if ((data.Flags & (TileFlag)EnumValues.GetValue(i)) != 0)
          checkedListBox1.SetItemChecked(i - 1, true);
        else
          checkedListBox1.SetItemChecked(i - 1, false);
      }
      ChangingIndex = false;

    }

    private void TileData_selectionChanged(object sender, EventArgs e) {
      //Console.WriteLine("X1");
      BoxItem b = (BoxItem)listBoxLand.SelectedItem;
      if (b == null) return;
      int index = b.id;
      try {
        Bitmap bit = Ultima.Art.GetLand(index);
        Bitmap newbit = new Bitmap(pictureBoxLand.Size.Width, pictureBoxLand.Size.Height);
        Graphics newgraph = Graphics.FromImage(newbit);
        newgraph.Clear(Color.FromArgb(-1));
        newgraph.DrawImage(bit, (pictureBoxLand.Size.Width - bit.Width) / 2, 1);
        pictureBoxLand.Image = newbit;
      } catch {
        pictureBoxLand.Image = new Bitmap(pictureBoxLand.Width, pictureBoxLand.Height);
      }
      LandData data = TileData.LandTable[index];
      ChangingIndex = true;
      textBoxNameLand.Text = data.Name;
      textBoxTexID.Text = data.TextureID.ToString();
      textBoxUnkLandHSA.Text = data.Unk1.ToString();
      if ((data.Flags & TileFlag.Damaging) != 0)
        checkedListBox2.SetItemChecked(0, true);
      else
        checkedListBox2.SetItemChecked(0, false);
      if ((data.Flags & TileFlag.Wet) != 0)
        checkedListBox2.SetItemChecked(1, true);
      else
        checkedListBox2.SetItemChecked(1, false);
      if ((data.Flags & TileFlag.Impassable) != 0)
        checkedListBox2.SetItemChecked(2, true);
      else
        checkedListBox2.SetItemChecked(2, false);
      if ((data.Flags & TileFlag.Wall) != 0)
        checkedListBox2.SetItemChecked(3, true);
      else
        checkedListBox2.SetItemChecked(3, false);
      if ((data.Flags & TileFlag.NoDiagonal) != 0)
        checkedListBox2.SetItemChecked(4, true);
      else
        checkedListBox2.SetItemChecked(4, false);
      ChangingIndex = false;
    }



    private void OnClickSaveTiledata(object sender, EventArgs e) {
      //Console.WriteLine("X28");
      string path = FiddlerControls.Options.OutputPath;
      string FileName = Path.Combine(path, "tiledata.mul");
      Ultima.TileData.SaveTileData(FileName);
      MessageBox.Show(
          String.Format("TileData saved to {0}", FileName),
          "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information,
          MessageBoxDefaultButton.Button1);
      Options.ChangedUltimaClass["TileData"] = false;
      foreach (var v in allLand) v.changed = false;
      foreach (var v in allItem) v.changed = false;
    }

    private void OnClickSaveChanges(object sender, EventArgs e) {
      //Console.WriteLine("X29");
      if (tabcontrol.SelectedIndex == 0) //items
      {
        BoxItem b = (BoxItem)listBoxItem.SelectedItem;
        int index = b.id;
        ItemData item = TileData.ItemTable[index];
        string name = textBoxName.Text;
        if (name.Length > 20)
          name = name.Substring(0, 20);
        item.Name = name;
        b.Name = name;
        b.changed = true;
        byte byteres;
        short shortres;
        int intres;
        if (short.TryParse(textBoxAnim.Text, out shortres))
          item.Animation = shortres;
        if (byte.TryParse(textBoxWeight.Text, out byteres))
          item.Weight = byteres;
        if (byte.TryParse(textBoxQuality.Text, out byteres))
          item.Quality = byteres;
        if (byte.TryParse(textBoxQuantity.Text, out byteres))
          item.Quantity = byteres;
        if (byte.TryParse(textBoxHue.Text, out byteres))
          item.Hue = byteres;
        if (byte.TryParse(textBoxStackOff.Text, out byteres))
          item.StackingOffset = byteres;
        if (byte.TryParse(textBoxValue.Text, out byteres))
          item.Value = byteres;
        if (byte.TryParse(textBoxHeigth.Text, out byteres))
          item.Height = byteres;
        if (short.TryParse(textBoxUnk1.Text, out shortres))
          item.MiscData = shortres;
        if (byte.TryParse(textBoxUnk2.Text, out byteres))
          item.Unk2 = byteres;
        if (byte.TryParse(textBoxUnk3.Text, out byteres))
          item.Unk3 = byteres;
        if (int.TryParse(textBoxUnk1HSA.Text, out intres))
          item.Unk1 = intres;

        int num = StringList.Item2Cliloc(index);
        SaveCliloc(num, tb_cliloc.Text);

        item.Flags = TileFlag.None;
        Array EnumValues = System.Enum.GetValues(typeof(TileFlag));
        for (int i = 0; i < checkedListBox1.Items.Count; ++i) {
          if (checkedListBox1.GetItemChecked(i))
            item.Flags |= (TileFlag)EnumValues.GetValue(i + 1);
        }
        TileData.ItemTable[index] = item;

        Options.ChangedUltimaClass["TileData"] = true;
        FiddlerControls.Events.FireTileDataChangeEvent(this, index + 0x4000);
        if (memorySaveWarningToolStripMenuItem.Checked)
          MessageBox.Show(
              String.Format("Edits of 0x{0:X4} ({0}) saved to memory. Click 'Save Tiledata' to write to file.", index), "Saved",
              MessageBoxButtons.OK,
              MessageBoxIcon.Information,
              MessageBoxDefaultButton.Button1);
      } else //land
        {
        /*

        if (treeViewLand.SelectedNode == null)
            return;
        int index = (int)treeViewLand.SelectedNode.Tag;
        LandData land = TileData.LandTable[index];
        string name = textBoxNameLand.Text;
        if (name.Length > 20)
            name = name.Substring(0, 20);
        land.Name = name;
        treeViewLand.SelectedNode.Text = String.Format("0x{0:X4} {1}", index, name);
        short shortres;
        if (short.TryParse(textBoxTexID.Text, out shortres))
            land.TextureID = shortres;
        int intres;
        if (int.TryParse(textBoxUnkLandHSA.Text, out intres))
            land.Unk1 = intres;
        land.Flags = TileFlag.None;
        if (checkedListBox2.GetItemChecked(0))
            land.Flags |= TileFlag.Damaging;
        if (checkedListBox2.GetItemChecked(1))
            land.Flags |= TileFlag.Wet;
        if (checkedListBox2.GetItemChecked(2))
            land.Flags |= TileFlag.Impassable;
        if (checkedListBox2.GetItemChecked(3))
            land.Flags |= TileFlag.Wall;
        if (checkedListBox2.GetItemChecked(4))
            land.Flags |= TileFlag.Unknown3;

        TileData.LandTable[index] = land;
        Options.ChangedUltimaClass["TileData"] = true;
        FiddlerControls.Events.FireTileDataChangeEvent(this, index);
        treeViewLand.SelectedNode.ForeColor = Color.Red;
        if (memorySaveWarningToolStripMenuItem.Checked)
            MessageBox.Show(
                String.Format("Edits of 0x{0:X4} ({0}) saved to memory. Click 'Save Tiledata' to write to file.", index), "Saved",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information,
                MessageBoxDefaultButton.Button1);

*/
        BoxItem b = (BoxItem)listBoxLand.SelectedItem;
        int index = b.id;
        LandData land = TileData.LandTable[index];
        string name = textBoxNameLand.Text;
        if (name.Length > 20)
          name = name.Substring(0, 20);
        land.Name = name;
        b.Name = name;
        b.changed = true;
        short shortres;
        if (short.TryParse(textBoxTexID.Text, out shortres))
          land.TextureID = shortres;
        int intres;
        if (int.TryParse(textBoxUnkLandHSA.Text, out intres))
          land.Unk1 = intres;
        land.Flags = TileFlag.None;
        if (checkedListBox2.GetItemChecked(0))
          land.Flags |= TileFlag.Damaging;
        if (checkedListBox2.GetItemChecked(1))
          land.Flags |= TileFlag.Wet;
        if (checkedListBox2.GetItemChecked(2))
          land.Flags |= TileFlag.Impassable;
        if (checkedListBox2.GetItemChecked(3))
          land.Flags |= TileFlag.Wall;
        if (checkedListBox2.GetItemChecked(4))
          land.Flags |= TileFlag.NoDiagonal;

        TileData.LandTable[index] = land;
        Options.ChangedUltimaClass["TileData"] = true;
        FiddlerControls.Events.FireTileDataChangeEvent(this, index);

        if (memorySaveWarningToolStripMenuItem.Checked)
          MessageBox.Show(
              String.Format("Edits of 0x{0:X4} ({0}) saved to memory. Click 'Save Tiledata' to write to file.", index), "Saved",
              MessageBoxButtons.OK,
              MessageBoxIcon.Information,
              MessageBoxDefaultButton.Button1);
      }
    }

    private void SaveDirectlyOnChangesToolStripMenuItemOnCheckedChanged(object sender, EventArgs eventArgs) {
      //Console.WriteLine("X30");
      Options.TileDataDirectlySaveOnChange = saveDirectlyOnChangesToolStripMenuItem.Checked;
    }

    #region SaveDirectEvents
    private void OnFlagItemCheckItems(object sender, ItemCheckEventArgs e) {
      //Console.WriteLine("X31");
      if (saveDirectlyOnChangesToolStripMenuItem.Checked) {
        if (ChangingIndex)
          return;
        if (e.CurrentValue != e.NewValue) {

          BoxItem b = (BoxItem)listBoxItem.SelectedItem;
          int index = b.id;
          ItemData item = TileData.ItemTable[index];
          Array EnumValues = System.Enum.GetValues(typeof(TileFlag));
          TileFlag changeflag = (TileFlag)EnumValues.GetValue(e.Index + 1);
          if ((item.Flags & changeflag) != 0) //better doublecheck
          {
            if (e.NewValue == CheckState.Unchecked) {
              item.Flags ^= changeflag;
              TileData.ItemTable[index] = item;

              Options.ChangedUltimaClass["TileData"] = true;
              FiddlerControls.Events.FireTileDataChangeEvent(this, index + 0x4000);
              b.changed = true;
            }
          } else if ((item.Flags & changeflag) == 0) {
            if (e.NewValue == CheckState.Checked) {
              item.Flags |= changeflag;
              TileData.ItemTable[index] = item;

              Options.ChangedUltimaClass["TileData"] = true;
              FiddlerControls.Events.FireTileDataChangeEvent(this, index + 0x4000);
              b.changed = true;
            }
          }

        }
      }
    }

    private void OnTextChangedItemAnim(object sender, EventArgs e) {
      //Console.WriteLine("X10");
      if (saveDirectlyOnChangesToolStripMenuItem.Checked) {
        if (ChangingIndex)
          return;

        BoxItem b = (BoxItem)listBoxItem.SelectedItem;
        int index = b.id;
        ItemData item = TileData.ItemTable[index];
        short shortres;
        if (short.TryParse(textBoxAnim.Text, out shortres)) {
          item.Animation = shortres;
          TileData.ItemTable[index] = item;

          Options.ChangedUltimaClass["TileData"] = true;
          FiddlerControls.Events.FireTileDataChangeEvent(this, index + 0x4000);
          b.changed = true;
        }
      }
    }

    private void OnTextChangedItemName(object sender, EventArgs e) {
      //Console.WriteLine("X11");
      if (saveDirectlyOnChangesToolStripMenuItem.Checked) {
        if (ChangingIndex)
          return;
        BoxItem b = (BoxItem)listBoxItem.SelectedItem;
        int index = b.id;
        ItemData item = TileData.ItemTable[index];
        string name = textBoxName.Text;
        if (name.Length == 0)
          return;
        if (name.Length > 20)
          name = name.Substring(0, 20);
        item.Name = name;
        b.Name = name;
        //treeViewItem.SelectedNode.Text = String.Format("0x{0:X4} ({0}) {1}", index, name);
        TileData.ItemTable[index] = item;
        listBoxItem.Items[listBoxItem.SelectedIndex] = b;
        Options.ChangedUltimaClass["TileData"] = true;
        FiddlerControls.Events.FireTileDataChangeEvent(this, index + 0x4000);
        b.changed = true;
      }
    }

    private void TreeViewItemOnBeforeSelect(object sender, TreeViewCancelEventArgs treeViewCancelEventArgs) {
      //Console.WriteLine("X5");

      if (!saveDirectlyOnChangesToolStripMenuItem.Checked) return;

      BoxItem b = (BoxItem)listBoxItem.SelectedItem;
      int index = b.id;
      ItemData item = TileData.ItemTable[index];

      var itemText = String.Format("0x{0:X4} ({0}) {1}", index, item.Name);
      b.Name = item.Name;

    }

    private void OnTextChangedItemWeight(object sender, EventArgs e) {
      //Console.WriteLine("X32");
      if (saveDirectlyOnChangesToolStripMenuItem.Checked) {
        if (ChangingIndex)
          return;
        BoxItem b = (BoxItem)listBoxItem.SelectedItem;
        int index = b.id;

        ItemData item = TileData.ItemTable[index];
        byte byteres;
        if (byte.TryParse(textBoxWeight.Text, out byteres)) {
          item.Weight = byteres;
          TileData.ItemTable[index] = item;

          Options.ChangedUltimaClass["TileData"] = true;
          FiddlerControls.Events.FireTileDataChangeEvent(this, index + 0x4000);
          b.changed = true;

        }
      }
    }

    private void OnTextChangedItemQuality(object sender, EventArgs e) {
      //Console.WriteLine("X33");
      if (saveDirectlyOnChangesToolStripMenuItem.Checked) {
        if (ChangingIndex)
          return;
        BoxItem b = (BoxItem)listBoxItem.SelectedItem;
        int index = b.id;
        ItemData item = TileData.ItemTable[index];
        byte byteres;
        if (byte.TryParse(textBoxQuality.Text, out byteres)) {
          item.Quality = byteres;
          TileData.ItemTable[index] = item;

          Options.ChangedUltimaClass["TileData"] = true;
          FiddlerControls.Events.FireTileDataChangeEvent(this, index + 0x4000);
          b.changed = true;

        }
      }
    }

    private void OnTextChangedItemQuantity(object sender, EventArgs e) {
      //Console.WriteLine("X35");
      if (saveDirectlyOnChangesToolStripMenuItem.Checked) {
        if (ChangingIndex)
          return;
        BoxItem b = (BoxItem)listBoxItem.SelectedItem;
        int index = b.id;
        ItemData item = TileData.ItemTable[index];
        byte byteres;
        if (byte.TryParse(textBoxQuantity.Text, out byteres)) {
          item.Quantity = byteres;
          TileData.ItemTable[index] = item;

          Options.ChangedUltimaClass["TileData"] = true;
          FiddlerControls.Events.FireTileDataChangeEvent(this, index + 0x4000);
          b.changed = true;

        }
      }
    }

    private void OnTextChangedItemHue(object sender, EventArgs e) {
      //Console.WriteLine("X34");
      if (saveDirectlyOnChangesToolStripMenuItem.Checked) {
        if (ChangingIndex)
          return;
        BoxItem b = (BoxItem)listBoxItem.SelectedItem;
        int index = b.id;
        ItemData item = TileData.ItemTable[index];
        byte byteres;
        if (byte.TryParse(textBoxHue.Text, out byteres)) {
          item.Hue = byteres;
          TileData.ItemTable[index] = item;

          Options.ChangedUltimaClass["TileData"] = true;
          FiddlerControls.Events.FireTileDataChangeEvent(this, index + 0x4000);
          b.changed = true;

        }
      }
    }

    private void OnTextChangedItemStackOff(object sender, EventArgs e) {
      //Console.WriteLine("X36");
      if (saveDirectlyOnChangesToolStripMenuItem.Checked) {
        if (ChangingIndex)
          return;
        BoxItem b = (BoxItem)listBoxItem.SelectedItem;
        int index = b.id;
        ItemData item = TileData.ItemTable[index];
        byte byteres;
        if (byte.TryParse(textBoxStackOff.Text, out byteres)) {
          item.StackingOffset = byteres;
          TileData.ItemTable[index] = item;

          Options.ChangedUltimaClass["TileData"] = true;
          FiddlerControls.Events.FireTileDataChangeEvent(this, index + 0x4000);
          b.changed = true;

        }
      }
    }

    private void OnTextChangedItemValue(object sender, EventArgs e) {
      //Console.WriteLine("X12");

      if (saveDirectlyOnChangesToolStripMenuItem.Checked) {
        if (ChangingIndex)
          return;
        BoxItem b = (BoxItem)listBoxItem.SelectedItem;
        int index = b.id;
        ItemData item = TileData.ItemTable[index];
        byte byteres;
        if (byte.TryParse(textBoxValue.Text, out byteres)) {
          item.Value = byteres;
          TileData.ItemTable[index] = item;

          Options.ChangedUltimaClass["TileData"] = true;
          FiddlerControls.Events.FireTileDataChangeEvent(this, index + 0x4000);
          b.changed = true;
        }
      }
    }

    private void OnTextChangedItemHeight(object sender, EventArgs e) {
      //Console.WriteLine("X37");
      if (saveDirectlyOnChangesToolStripMenuItem.Checked) {
        if (ChangingIndex)
          return;
        BoxItem b = (BoxItem)listBoxItem.SelectedItem;
        int index = b.id;
        ItemData item = TileData.ItemTable[index];
        byte byteres;
        if (byte.TryParse(textBoxHeigth.Text, out byteres)) {
          item.Height = byteres;
          TileData.ItemTable[index] = item;

          Options.ChangedUltimaClass["TileData"] = true;
          FiddlerControls.Events.FireTileDataChangeEvent(this, index + 0x4000);
          b.changed = true;
        }
      }
    }

    private void OnTextChangedItemMiscData(object sender, EventArgs e) {
      //Console.WriteLine("X38");
      if (saveDirectlyOnChangesToolStripMenuItem.Checked) {
        if (ChangingIndex)
          return;
        BoxItem b = (BoxItem)listBoxItem.SelectedItem;
        int index = b.id;
        ItemData item = TileData.ItemTable[index];
        short shortres;
        if (short.TryParse(textBoxUnk1.Text, out shortres)) {
          item.MiscData = shortres;
          TileData.ItemTable[index] = item;

          Options.ChangedUltimaClass["TileData"] = true;
          FiddlerControls.Events.FireTileDataChangeEvent(this, index + 0x4000);
          b.changed = true;
        }
      }
    }

    private void OnTextChangedItemUnk2(object sender, EventArgs e) {
      //Console.WriteLine("X39");
      if (saveDirectlyOnChangesToolStripMenuItem.Checked) {
        if (ChangingIndex)
          return;
        BoxItem b = (BoxItem)listBoxItem.SelectedItem;
        int index = b.id;
        ItemData item = TileData.ItemTable[index];
        byte byteres;
        if (byte.TryParse(textBoxUnk2.Text, out byteres)) {
          item.Unk2 = byteres;
          TileData.ItemTable[index] = item;

          Options.ChangedUltimaClass["TileData"] = true;
          FiddlerControls.Events.FireTileDataChangeEvent(this, index + 0x4000);
          b.changed = true;
        }
      }
    }

    private void OnTextChangedItemUnk3(object sender, EventArgs e) {
      //Console.WriteLine("X40");
      if (saveDirectlyOnChangesToolStripMenuItem.Checked) {
        if (ChangingIndex)
          return;
        BoxItem b = (BoxItem)listBoxItem.SelectedItem;
        int index = b.id;
        ItemData item = TileData.ItemTable[index];
        byte byteres;
        if (byte.TryParse(textBoxUnk3.Text, out byteres)) {
          item.Unk3 = byteres;
          TileData.ItemTable[index] = item;

          Options.ChangedUltimaClass["TileData"] = true;
          FiddlerControls.Events.FireTileDataChangeEvent(this, index + 0x4000);
          b.changed = true;
        }
      }
    }

    private void OnTextChangedItemUnk1HSA(object sender, EventArgs e) {
      //Console.WriteLine("X41");
      if (saveDirectlyOnChangesToolStripMenuItem.Checked) {
        if (ChangingIndex)
          return;
        BoxItem b = (BoxItem)listBoxItem.SelectedItem;
        int index = b.id;
        ItemData item = TileData.ItemTable[index];
        int intres;
        if (int.TryParse(textBoxUnk1HSA.Text, out intres)) {
          item.Unk1 = intres;
          TileData.ItemTable[index] = item;

          Options.ChangedUltimaClass["TileData"] = true;
          FiddlerControls.Events.FireTileDataChangeEvent(this, index + 0x4000);
          b.changed = true;
        }
      }
    }

    private void OnTextChangedLandName(object sender, EventArgs e) {
      //Console.WriteLine("X42");
      if (saveDirectlyOnChangesToolStripMenuItem.Checked) {
        if (ChangingIndex)
          return;
        /*
        if (treeViewLand.SelectedNode == null || treeViewLand.SelectedNode.Tag == null)
            return;
        int index = (int)treeViewLand.SelectedNode.Tag;
        LandData land = TileData.LandTable[index];
        string name = textBoxNameLand.Text;
        if (name.Length == 0)
            return;
        if (name.Length > 20)
            name = name.Substring(0, 20);
        land.Name = name;
        treeViewLand.SelectedNode.Text = String.Format("0x{0:X4} ({0}) {1}", index, name);
        TileData.LandTable[index] = land;
        treeViewLand.SelectedNode.ForeColor = Color.Red;
        Options.ChangedUltimaClass["TileData"] = true;
        FiddlerControls.Events.FireTileDataChangeEvent(this, index);
        */
        BoxItem b = (BoxItem)listBoxLand.SelectedItem;
        int index = b.id;
        LandData land = TileData.LandTable[index];
        string name = textBoxNameLand.Text;
        if (name.Length == 0)
          return;
        if (name.Length > 20)
          name = name.Substring(0, 20);
        land.Name = name;
        b.Name = name;
        TileData.LandTable[index] = land;
        Options.ChangedUltimaClass["TileData"] = true;
        FiddlerControls.Events.FireTileDataChangeEvent(this, index);
        listBoxLand.Items[listBoxLand.SelectedIndex] = b;
        b.changed = true;
      }
    }

    private void OnTextChangedLandTexID(object sender, EventArgs e) {
      //Console.WriteLine("X43");
      if (saveDirectlyOnChangesToolStripMenuItem.Checked) {
        if (ChangingIndex)
          return;
        /*
        if (treeViewLand.SelectedNode == null)
            return;
        int index = (int)treeViewLand.SelectedNode.Tag;
        LandData land = TileData.LandTable[index];
        short shortres;
        if (short.TryParse(textBoxTexID.Text, out shortres))
        {
            land.TextureID = shortres;
            TileData.LandTable[index] = land;
            treeViewLand.SelectedNode.ForeColor = Color.Red;
            Options.ChangedUltimaClass["TileData"] = true;
            FiddlerControls.Events.FireTileDataChangeEvent(this, index);
        }
        */
        BoxItem b = (BoxItem)listBoxLand.SelectedItem;
        int index = b.id;
        LandData land = TileData.LandTable[index];
        short shortres;
        if (short.TryParse(textBoxTexID.Text, out shortres)) {
          land.TextureID = shortres;
          TileData.LandTable[index] = land;

          Options.ChangedUltimaClass["TileData"] = true;
          FiddlerControls.Events.FireTileDataChangeEvent(this, index);
          b.changed = true;
        }
      }
    }

    private void OnTextChangedLandUnkHSA(object sender, EventArgs e) {
      //Console.WriteLine("X44");
      if (saveDirectlyOnChangesToolStripMenuItem.Checked) {
        if (ChangingIndex)
          return;
        BoxItem b = (BoxItem)listBoxLand.SelectedItem;
        int index = b.id;
        LandData land = TileData.LandTable[index];
        int intres;
        if (int.TryParse(textBoxUnkLandHSA.Text, out intres)) {
          land.Unk1 = intres;
          TileData.LandTable[index] = land;

          Options.ChangedUltimaClass["TileData"] = true;
          FiddlerControls.Events.FireTileDataChangeEvent(this, index);
          b.changed = true;
        }
      }
    }

    private void OnFlagItemCheckLandtiles(object sender, ItemCheckEventArgs e) {
      //Console.WriteLine("X45");
      if (saveDirectlyOnChangesToolStripMenuItem.Checked) {
        if (ChangingIndex)
          return;
        if (e.CurrentValue != e.NewValue) {
          BoxItem b = (BoxItem)listBoxLand.SelectedItem;
          int index = b.id;
          LandData land = TileData.LandTable[index];
          TileFlag changeflag;
          switch (e.Index) {
          case 0:
            changeflag = TileFlag.Damaging;
            break;
          case 1:
            changeflag = TileFlag.Wet;
            break;
          case 2:
            changeflag = TileFlag.Impassable;
            break;
          case 3:
            changeflag = TileFlag.Wall;
            break;
          case 4:
            changeflag = TileFlag.NoDiagonal;
            break;
          default:
            changeflag = TileFlag.None;
            break;
          }

          if ((land.Flags & changeflag) != 0) {
            if (e.NewValue == CheckState.Unchecked) {
              land.Flags ^= changeflag;
              TileData.LandTable[index] = land;

              Options.ChangedUltimaClass["TileData"] = true;
              FiddlerControls.Events.FireTileDataChangeEvent(this, index);
              b.changed = true;
            }
          } else if ((land.Flags & changeflag) == 0) {
            if (e.NewValue == CheckState.Checked) {
              land.Flags |= changeflag;
              TileData.LandTable[index] = land;

              Options.ChangedUltimaClass["TileData"] = true;
              FiddlerControls.Events.FireTileDataChangeEvent(this, index);
              b.changed = true;
            }
          }
        }
      }
    }
    #endregion


    private void OnClickExport(object sender, EventArgs e) {
      //Console.WriteLine("X46");
      string path = FiddlerControls.Options.OutputPath;
      if (tabcontrol.SelectedIndex == 0) //items
      {
        string FileName = Path.Combine(path, "ItemData.csv");
        Ultima.TileData.ExportItemDataToCSV(FileName);
        MessageBox.Show(String.Format("ItemData saved to {0}", FileName), "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
      } else {
        string FileName = Path.Combine(path, "LandData.csv");
        Ultima.TileData.ExportLandDataToCSV(FileName);
        MessageBox.Show(String.Format("LandData saved to {0}", FileName), "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
      }
    }

    private TileDatasSearch showform1 = null;
    private TileDatasSearch showform2 = null;
    private void OnClickSearch(object sender, EventArgs e) {
      //Console.WriteLine("X47");
      if (tabcontrol.SelectedIndex == 0) //items
      {
        if ((showform1 == null) || (showform1.IsDisposed)) {
          showform1 = new TileDatasSearch(false);
          showform1.TopMost = true;
          showform1.Show();
        }
      } else //landtiles
        {
        if ((showform2 == null) || (showform2.IsDisposed)) {
          showform2 = new TileDatasSearch(true);
          showform2.TopMost = true;
          showform2.Show();
        }
      }
    }

    private void OnClickSelectItem(object sender, EventArgs e) {
      //Console.WriteLine("X48");
      BoxItem b = (BoxItem)listBoxItem.SelectedItem;
      int index = b.id;
      //       if (Options.DesignAlternative)
      tabs?.CrossSelectItem(index);
      //       else
      //           FiddlerControls.ItemShow.SearchGraphic(index);
    }

    private void OnClickSelectInLandtiles(object sender, EventArgs e) {
      //Console.WriteLine("X49");

      BoxItem b = (BoxItem)listBoxLand.SelectedItem;
      int index = b.id;
      //      if (Options.DesignAlternative)
      tabs?.CrossSelectLand(index);
      //tabs?.controlLandTilesAlt?.SearchGraphic(index);
      //      else
      //          FiddlerControls.LandTiles.SearchGraphic(index);
    }



    private void OnClickImport(object sender, EventArgs e) {
      //Console.WriteLine("X52");
      OpenFileDialog dialog = new OpenFileDialog();
      dialog.Multiselect = false;
      dialog.Title = "Choose csv file to import";
      dialog.CheckFileExists = true;
      dialog.Filter = "csv files (*.csv)|*.csv";
      if (dialog.ShowDialog() == DialogResult.OK) {
        Options.ChangedUltimaClass["TileData"] = true;
        if (tabcontrol.SelectedIndex == 0)//items
        {
          Ultima.TileData.ImportItemDataFromCSV(dialog.FileName);
          AfterSelectTreeViewItem(this, null);
        } else {
          Ultima.TileData.ImportLandDataFromCSV(dialog.FileName);
          TileData_selectionChanged(this, null);
          //AfterSelectTreeViewLand(this, new TreeViewEventArgs(treeViewLand.SelectedNode));
        }
      }
      dialog.Dispose();
    }

    private TileDataFilter filterform = null;
    private Tabs tabs;

    private void OnClickSetFilter(object sender, EventArgs e) {
      //Console.WriteLine("X53");
      if ((filterform == null) || (filterform.IsDisposed)) {
        filterform = new TileDataFilter();
        filterform.TopMost = true;

        filterform.Show();
      }
      if (tabcontrol.SelectedTab == tabPageItems) filterform.tabcontrol.SelectedTab = filterform.tabPageItems;
      else filterform.tabcontrol.SelectedTab = filterform.tabPageLand;
    }

    private void OnItemDataNodeExpanded(object sender, TreeViewCancelEventArgs e) {
      //Console.WriteLine("X7");


    }

    void SaveCliloc(int index, string txt) {
      //Console.WriteLine("y3");
      Cliloc.SaveEntry(index, txt);

      //Console.WriteLine("y4");
      StringEntry x = Cliloc.cliloc.GetEntry(index); //for test
      if (txt == "" && x == null) return;
      //Console.WriteLine("y5");
      if (x.Text != txt) Console.WriteLine("ERROR got {0}", x.Text);
    }

    private void TileData_KeyDown(object sender, KeyEventArgs e) {
      //Console.WriteLine("X54 {0}", e);
      if (e.KeyCode == Keys.F && e.Control) {
        this.OnClickSearch(sender, e);
        e.SuppressKeyPress = true;
        e.Handled = true;
      }
      if (e.KeyCode == Keys.C && e.Control) {

        if (tabcontrol.SelectedIndex == 0) {//items
          BoxItem b = (BoxItem)listBoxItem.SelectedItem;
          Console.WriteLine("copy {0}", b);
          if (b == null) return;
          int index = b.id;
          Console.WriteLine("copy item {0}", index);
          ItemData td = TileData.ItemTable[index];

          Clipboard.SetData(DataFormats.Text, td.Clip);
          Console.WriteLine("copy {0}", td.Clip);
        } else {
          BoxItem b = (BoxItem)listBoxLand.SelectedItem;
          if (b == null) return;
          int index = b.id;
          LandData td = TileData.LandTable[index];
          Console.WriteLine("copy land {0}", index);
          string txt = "";
          string eol = Environment.NewLine;
          txt += "Name: " + td.Name + eol;
          txt += "Flags: " + td.Flags + eol;
          txt += "Tex: " + td.TextureID + eol;
          txt += "UNK1: " + td.Unk1 + eol;
          Clipboard.SetData(DataFormats.Text, txt);
          Console.WriteLine("copy {0}", txt);
        }
      }
      if (e.KeyCode == Keys.V && e.Control) {
        if (tabcontrol.SelectedIndex == 0) {//items
          BoxItem b = (BoxItem)listBoxItem.SelectedItem;


          if (b == null) return;
          int index = b.id;
          ItemData td = TileData.ItemTable[index];
          string str1 = Clipboard.GetText();
          td.Clip = str1;
          TileData.ItemTable[index] = td;
          b.Name = td.Name;
          b.changed = true;
          Options.ChangedUltimaClass["TileData"] = true;
          listBoxItem.Invalidate();
          //  Invalidate();
          AfterSelectTreeViewItem(null, null);
          Console.WriteLine("paste {0}", str1);
        } else {
          BoxItem b = (BoxItem)listBoxLand.SelectedItem;
          if (b == null) return;
          int index = b.id;
          LandData td = TileData.LandTable[index];
          string str1 = Clipboard.GetText();
          var xx = str1.Split('\n');
          uint uval;
          int val;
          short sval;
          foreach (string s in xx) {
            if (s.StartsWith("Name:")) td.Name = s.Substring(6).Trim();
            if (s.StartsWith("Flags:") && uint.TryParse(s.Substring(7), System.Globalization.NumberStyles.HexNumber, null, out uval)) td.Flags = (Ultima.TileFlag)uval;
            if (s.StartsWith("Tex:") && short.TryParse(s.Substring(5), System.Globalization.NumberStyles.Integer, null, out sval)) td.TextureID = sval;
            if (s.StartsWith("UNK1:") && int.TryParse(s.Substring(6), System.Globalization.NumberStyles.HexNumber, null, out val)) td.Unk1 = val;
          }
          TileData.LandTable[index] = td;
          b.Name = td.Name;
          b.changed = true;
          Options.ChangedUltimaClass["TileData"] = true;
          listBoxLand.Invalidate();
          //  Invalidate();
          TileData_selectionChanged(null, null);
          Console.WriteLine("paste {0}", str1);
        }
      }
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
      e.Graphics.DrawString(bi.ToString(), e.Font, new SolidBrush(c), e.Bounds);
      //  Console.WriteLine("draw {0} {1}",bi.ToString(),bi.changed);
    }





    private void OnTextChangedItemCliloc(object sender, EventArgs e) {
      //      Console.WriteLine("y1");
      if (saveDirectlyOnChangesToolStripMenuItem.Checked) {
        BoxItem b = (BoxItem)listBoxItem.SelectedItem;
        int index = b.id;

        int num = StringList.Item2Cliloc(index);

        TextBox tb = (TextBox)sender;
        //        Console.WriteLine("cliloc change idx? {2} {0} {1}", num, e,index);
        SaveCliloc(num, tb.Text);
      }
      //      Console.WriteLine("y2");
    }



    //      Console.WriteLine("y2");

  }

internal class BoxItem {
        public int id;
        string name;
        string fname;
        public bool changed;
        public BoxItem(int i, string name) {
            this.id = i;
            Name = name;
            changed=false;
        }

        public string Name { 
          get { return name; } 
          set { 
            name = value; 
            fname=String.Format("0x{0:X4} {0} {1}", id,Name);
          } }

        public override string ToString() {
//            return String.Format("0x{0:X4} {0} {1} {2}", id,Name,changed?"+":"");
            return fname;
          }
    }
}
