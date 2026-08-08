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
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Ultima;

namespace FiddlerControls {
  public partial class Cliloc : UserControl {
    public Cliloc() {
      InitializeComponent();
      SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
      refmarker = this;
      source = new BindingSource();
      FindEntry.TextBox.PreviewKeyDown += new PreviewKeyDownEventHandler(FindEntry_PreviewKeyDown);
      //ensure clilocs are loaded so that tiledata can look into them
      lang = 0;
      cliloc = new StringList("enu");
    }

    #region Vars
    public static Cliloc refmarker;
    public static StringList cliloc;
    private static BindingSource source;
    private int lang;
    private SortOrder sortorder;
    private int sortcolumn;
    private bool Loaded = false;

    /// <summary>
    /// Sets Language and loads cliloc
    /// </summary>
    private int Lang {
      get => lang;
      set {
        if (lang == value) return;
        lang = value;
        switch (value) {
        case 0:
          cliloc = new StringList("enu");
          break;
        case 1:
          cliloc = new StringList("deu");
          break;
        case 2:
          TestCustomLang("cliloc.custom1");
          cliloc = new StringList("custom1");
          break;
        case 3:
          TestCustomLang("cliloc.custom2");
          cliloc = new StringList("custom2");
          break;
        }

      }
    }
    #endregion

    /// <summary>
    /// Reload when loaded (file changed)
    /// </summary>
    private void Reload() {
      if (!Loaded)
        return;
      lang = -1; //ensure reload of cliloc list
      OnLoad(this, EventArgs.Empty);
    }

    private void OnLoad(object sender, EventArgs e) {
      Cursor.Current = Cursors.WaitCursor;
      sortorder = SortOrder.Ascending;
      sortcolumn = 0;
      LangComboBox.SelectedIndex = 0;
      Lang = 0;

      cliloc.Entries.Sort(new StringList.NumberComparer(false));
      source.DataSource = cliloc.Entries;
      dataGridView1.DataSource = source;
      if (dataGridView1.Columns.Count > 0) {
        dataGridView1.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        dataGridView1.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        dataGridView1.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        dataGridView1.Columns[0].HeaderCell.SortGlyphDirection = SortOrder.Ascending;
        dataGridView1.Columns[0].Width = 60;
        dataGridView1.Columns[1].HeaderCell.SortGlyphDirection = SortOrder.None;
        dataGridView1.Columns[2].HeaderCell.SortGlyphDirection = SortOrder.None;
        dataGridView1.Columns[2].Width = 60;
        dataGridView1.Columns[2].ReadOnly = true;
      }
      dataGridView1.Invalidate();
      if (Files.GetFilePath("cliloc.custom1", null) != null)
        LangComboBox.Items[2] = String.Format("Custom 1 ({0})", Path.GetExtension(Files.GetFilePath("cliloc.custom1", null)));
      else
        LangComboBox.Items[2] = "Custom 1";
      if (Files.GetFilePath("cliloc.custom2", null) != null)
        LangComboBox.Items[3] = String.Format("Custom 2 ({0})", Path.GetExtension(Files.GetFilePath("cliloc.custom2", null)));
      else
        LangComboBox.Items[3] = "Custom 2";
      if (!Loaded)
        FiddlerControls.Events.FilePathChangeEvent += new FiddlerControls.Events.FilePathChangeHandler(OnFilePathChangeEvent);
      Loaded = true;

      Cursor.Current = Cursors.Default;
    }

    private void OnFilePathChangeEvent() {
      Reload();
    }

    private void TestCustomLang(string what) {
      if (Files.GetFilePath(what, null) == null) {
        using (OpenFileDialog dialog = new OpenFileDialog()) {
          dialog.Multiselect = false;
          dialog.Title = "Choose Cliloc file to open";
          dialog.CheckFileExists = true;
          dialog.Filter = "cliloc files (cliloc.*)|cliloc.*";
          if (dialog.ShowDialog() == DialogResult.OK) {
            Files.SetMulPath(what, dialog.FileName);
            LangComboBox.BeginUpdate();
            if (what == "cliloc.custom1")
              LangComboBox.Items[2] = String.Format("Custom 1 ({0})", Path.GetExtension(dialog.FileName));
            else
              LangComboBox.Items[3] = String.Format("Custom 2 ({0})", Path.GetExtension(dialog.FileName));
            LangComboBox.EndUpdate();
          }
        }
      }
    }

    private void onLangChange(object sender, EventArgs e) {
      if (LangComboBox.SelectedIndex != Lang) {
        Lang = LangComboBox.SelectedIndex;
        sortorder = SortOrder.Ascending;
        sortcolumn = 0;
        cliloc.Entries.Sort(new StringList.NumberComparer(false));
        source.DataSource = cliloc.Entries;

        if (dataGridView1.Columns.Count > 0) {
          dataGridView1.Columns[0].HeaderCell.SortGlyphDirection = SortOrder.Ascending;
          dataGridView1.Columns[0].Width = 60;
          dataGridView1.Columns[1].HeaderCell.SortGlyphDirection = SortOrder.None;
          dataGridView1.Columns[2].HeaderCell.SortGlyphDirection = SortOrder.None;
          dataGridView1.Columns[2].Width = 60;
          dataGridView1.Columns[2].ReadOnly = true;
        }
        dataGridView1.Invalidate();
      }
    }

    private void GotoNr(object sender, EventArgs e) {
      int nr;
      if (Int32.TryParse(GotoEntry.Text.ToString(), NumberStyles.Integer, null, out nr)) {
        for (int i = 0; i < dataGridView1.Rows.Count; ++i) {
          if ((int)dataGridView1.Rows[i].Cells[0].Value == nr) {
            //dataGridView1.Rows[i].Selected = true;
            //dataGridView1.FirstDisplayedScrollingRowIndex = i;
            dataGridView1.CurrentCell = dataGridView1.Rows[i].Cells[1];
            return;
          }
        }
      }
      MessageBox.Show(
          "Number not found.",
          "Goto",
          MessageBoxButtons.OK,
          MessageBoxIcon.Error,
          MessageBoxDefaultButton.Button1);
    }

    private void FindEntryClick(object sender, EventArgs e) {
      //Console.WriteLine("f0");
      Regex regex = new Regex(@FindEntry.Text.ToString(), RegexOptions.IgnoreCase);
      //Console.WriteLine("f1");

      //for (int i = (dataGridView1.Rows.GetFirstRow(DataGridViewElementStates.Selected) + 1); i < dataGridView1.Rows.Count; ++i)
      for (int i = (dataGridView1.CurrentRow.Index + 1); i < dataGridView1.Rows.Count; ++i) {
        //Console.WriteLine("f2");
        if (regex.IsMatch(dataGridView1.Rows[i].Cells[1].Value.ToString())) {
          //Console.WriteLine("f3");

          //dataGridView1.Rows[i].Selected = true;
          //dataGridView1.FirstDisplayedScrollingRowIndex = i;
          dataGridView1.CurrentCell = dataGridView1.Rows[i].Cells[1];
          //Console.WriteLine("f4");

          return;
        }
      }
      //Console.WriteLine("f5");

      MessageBox.Show(
          "Entry not found.",
          "Find Entry",
          MessageBoxButtons.OK,
          MessageBoxIcon.Error,
          MessageBoxDefaultButton.Button1);
    }

    private void OnClickSave(object sender, EventArgs e) {
      dataGridView1.CancelEdit();
      string path = FiddlerControls.Options.OutputPath;
      string FileName;
      if (cliloc.Language == "custom1")
        FileName = Path.Combine(path, String.Format("Cliloc{0}", Path.GetExtension(Files.GetFilePath("cliloc.custom1", null))));
      else if (cliloc.Language == "custom2")
        FileName = Path.Combine(path, String.Format("Cliloc{0}", Path.GetExtension(Files.GetFilePath("cliloc.custom2", null))));
      else
        FileName = Path.Combine(path, String.Format("Cliloc.{0}", cliloc.Language));
      cliloc.SaveStringList(FileName);
      dataGridView1.Columns[sortcolumn].HeaderCell.SortGlyphDirection = SortOrder.None;
      dataGridView1.Columns[0].HeaderCell.SortGlyphDirection = SortOrder.Ascending;
      sortcolumn = 0;
      sortorder = SortOrder.Ascending;
      dataGridView1.Invalidate();
      MessageBox.Show(
          String.Format("CliLoc saved to {0}", FileName),
          "Saved",
          MessageBoxButtons.OK,
          MessageBoxIcon.Information,
          MessageBoxDefaultButton.Button1);
      Options.ChangedUltimaClass["CliLoc"] = false;
    }

    private void onCell_dbClick(object sender, DataGridViewCellEventArgs e) {
      if (e.RowIndex >= 0) {
        int CellNr = (int)dataGridView1.Rows[e.RowIndex].Cells[0].Value;
        string CellText = (string)dataGridView1.Rows[e.RowIndex].Cells[1].Value;
        new ClilocDetail(CellNr, CellText).Show();
      }
    }

    private void OnClick_AddEntry(object sender, EventArgs e) {
      new ClilocAdd().Show();
    }

    //select row press delete
    private void onRowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e) {
      Console.WriteLine("rows removed {0} {1}", e.RowIndex, e.RowCount);
      if (e.RowCount == 0) return;
      Options.ChangedUltimaClass["CliLoc"] = true;
    }

    private void onRowsAdded(object sender, DataGridViewRowsAddedEventArgs e) {

      Console.WriteLine("rows added {0} {1}", e.RowIndex, e.RowCount);
      if (e.RowCount == 0) return;
      Options.ChangedUltimaClass["CliLoc"] = true;
    }


    private void OnClick_DeleteEntry(object sender, EventArgs e) {
      dataGridView1.CancelEdit(); //this seems to resolve a quirk, if you select the text, and do context menu delete it selects the text and copies it to the item next which was not deleted
      if (dataGridView1.SelectedCells.Count > 0) {
        int idx = dataGridView1.SelectedCells[0].OwningRow.Index;
        int CellNr = (int)dataGridView1.Rows[idx].Cells[0].Value;
        Console.WriteLine("delete {0}", CellNr);
        cliloc.Remove(CellNr);
        Options.ChangedUltimaClass["CliLoc"] = true;
      }

      dataGridView1.ClearSelection();
      dataGridView1.Invalidate();
    }

    private void OnHeaderClicked(object sender, DataGridViewCellMouseEventArgs e) {
      if (sortcolumn == e.ColumnIndex) {
        if (sortorder == SortOrder.Ascending)
          sortorder = SortOrder.Descending;
        else
          sortorder = SortOrder.Ascending;
      } else {
        sortorder = SortOrder.Ascending;
        dataGridView1.Columns[sortcolumn].HeaderCell.SortGlyphDirection = SortOrder.None;
      }
      dataGridView1.Columns[e.ColumnIndex].HeaderCell.SortGlyphDirection = sortorder;
      sortcolumn = e.ColumnIndex;

      if (e.ColumnIndex == 0)
        cliloc.Entries.Sort(new StringList.NumberComparer(sortorder == SortOrder.Descending));
      else if (e.ColumnIndex == 1)
        cliloc.Entries.Sort(new StringList.TextComparer(sortorder == SortOrder.Descending));
      else
        cliloc.Entries.Sort(new StringList.FlagComparer(sortorder == SortOrder.Descending));

      dataGridView1.Invalidate();
    }

    private void OnCLick_CopyClilocNumber(object sender, EventArgs e) {
      if (dataGridView1.SelectedCells.Count > 0)
        Clipboard.SetDataObject(
            ((int)dataGridView1.SelectedCells[0].OwningRow.Cells[0].Value).ToString(), true);
    }

    private void OnCLick_CopyClilocText(object sender, EventArgs e) {
      if (dataGridView1.SelectedCells.Count > 0)
        Clipboard.SetDataObject(
            (string)dataGridView1.SelectedCells[0].OwningRow.Cells[1].Value, true);
    }

    #region Public Interface for ClilocAdd

    public static void Select(int x) {

      if (!Cliloc.refmarker.Loaded) refmarker.OnLoad(null, EventArgs.Empty);

      if (x != -1) {
        refmarker.dataGridView1.Invalidate();
        refmarker.dataGridView1.Rows[x].Selected = true;
        refmarker.dataGridView1.FirstDisplayedScrollingRowIndex = x;

      }
    }

    public static void SaveEntry(int number, string text) {
      int x = _SaveEntry(number, text);

      Select(x);
    }

    /// <summary>
    /// Saves the entry return entry where item is stored
    /// </summary>
    /// <returns>The entry.</returns>
    /// <param name="number">Number.</param>
    /// <param name="text">Text.</param>
    private static int _SaveEntry(int number, string text) {
      var cl=cliloc.GetEntry(number);
      Console.WriteLine("save cL: {0} text: {1}", cl==null?"<null>":cl.ToString(), text==null?"<null>":text);
      if (text == null || text == "") {
        if (cl!=null) {
          cliloc.Remove(number);
          Options.ChangedUltimaClass["CliLoc"] = true;
          Console.WriteLine("cliloc change {0} removed", number);
          return -1;
        }
      } else {
        if (cl == null) {
          cliloc.AddEntry(new StringEntry(number, text, StringEntry.CliLocFlag.Modified));
          Options.ChangedUltimaClass["CliLoc"] = true;
          Console.WriteLine("cliloc change {0} added", number);
        } else {
          if (cl.Text!=text) {
            cl.Text = text;
            cl.Flag = StringEntry.CliLocFlag.Modified;
            Options.ChangedUltimaClass["CliLoc"] = true;
            Console.WriteLine("cliloc change {0} set", number);
          } else {
            Console.WriteLine("cliloc change {0} nop", number);
          }
        }
      }
//      Console.WriteLine("y30");
      var v = cliloc.Entries;
      //source.DataSource = v;
      //cl = cliloc.G;
      //return cliloc.GetEntry(number);
      for (int i=0;i<v.Count;i++) {
        //Console.WriteLine("y33 {0} {1}", i, v.Count);
        if (v[i].Number == number) {
          Console.WriteLine("y32 {0}",i);
          return i;
        }
      }
      Console.WriteLine("y31");

      Console.WriteLine("cliloc change {0} not found", number);
      return -1;
    }

    public static bool IsNumberFree(int number) {
      return cliloc.GetEntry(number) == null;
    }

    public static void RemoveEntry(int number) {
      cliloc.Remove(number);
    }

    public static void AddEntry(int number) {
      int index = 0;
      cliloc.AddEntry(new StringEntry(number, "", StringEntry.CliLocFlag.Custom));
      Options.ChangedUltimaClass["CliLoc"] = true;
      var v = cliloc.Entries;
      refmarker.dataGridView1.Invalidate();

      foreach (StringEntry entry in v) {
        if (entry.Number == number) {
          refmarker.dataGridView1.Rows[index].Selected = true;
          refmarker.dataGridView1.FirstDisplayedScrollingRowIndex = index;
          return;
        }
        ++index;
      }
    }
    #endregion

    private void FindEntry_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e) {
      //if (e.KeyData == Keys.Control) || (e.Ke Keys.Alt | Keys.Tab | Keys.a))
      e.IsInputKey = true;
    }

    private void OnClickExportCSV(object sender, EventArgs e) {
      string path = FiddlerControls.Options.OutputPath;
      string FileName = Path.Combine(path, "CliLoc.csv");
      CSVWriter writer = new CSVWriter();
      writer.Open(FileName);
      writer.Write("Number", "Text", "Flag");
      foreach (StringEntry entry in cliloc.Entries) {
        writer.Write(entry.Number, entry.Text, entry.Flag);
      }

      writer.Close();

      MessageBox.Show(String.Format("CliLoc saved to {0}", FileName), "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
    }

    private void OnClickImportCSV(object sender, EventArgs e) {
      OpenFileDialog dialog = new OpenFileDialog();
      dialog.Multiselect = false;
      dialog.Title = "Choose csv file to import";
      dialog.CheckFileExists = true;
      dialog.Filter = "csv files (*.csv)|*.csv";
      if (dialog.ShowDialog() == DialogResult.OK) {
        CSVReader reader = new CSVReader();
        if (reader.Open(dialog.FileName)) {
          int count = 0;
          while (true) {
            bool handled = false;
            string[] strs = reader.Read();
            if (strs == null) break;
            if (strs.Length < 3) {
              Console.WriteLine("to few fields {0}", strs);
              continue;
            }
            if (strs[0] == "Number") continue; //header
            int id = int.Parse(strs[0]);
            int index = 0;

            var cl = cliloc.GetEntry(id);
            if (cl == null) {
              cliloc.AddEntry(new StringEntry(id, strs[1], StringEntry.CliLocFlag.Modified));
              //handled = true;
              count++;
            } else {
              if (cl.Text != strs[1]) {
                cl.Text = strs[1];
                cl.Flag = StringEntry.CliLocFlag.Modified;
                count++;
                //handled = true;
              }
            }


          }
          if (count > 0) {
            dataGridView1.Invalidate();
            Options.ChangedUltimaClass["CliLoc"] = true;
            MessageBox.Show(this, $"{count} entries changed.", "Import Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
          } else {
            MessageBox.Show(this, "No entries changed.", "Import Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
          }
        }
      }
      dialog.Dispose();
    }

    private void tileDataToolStripMenuItem_Click(object sender, EventArgs e) {
      int count = 0;
      for (int index = 0; index < TileData.ItemTable.Length; index++) {
        var itemData = TileData.ItemTable[index];
        var baseClilocId = GetCliLocBaseId(index);
        var id = index + baseClilocId;

        if (string.IsNullOrWhiteSpace(itemData.Name)) {
          cliloc.Remove(id); //count++?
        } else {
          var v = cliloc.Entries;
          var cl = cliloc.GetEntry(id);
          if (cl == null) {
            cliloc.AddEntry(new StringEntry(id, itemData.Name, StringEntry.CliLocFlag.Modified));
            count++;
          } else {
            if (cl.Text != itemData.Name) {
              //Debug.WriteLine($"Changing {id} from {entry.Text} to {itemData.Name}.");
              cl.Text = itemData.Name;
              cl.Flag = StringEntry.CliLocFlag.Modified;
              count++;
            }
          }

        }


        if (count > 0) {
          Options.ChangedUltimaClass["CliLoc"] = true;
          //source.DataSource = cliloc.GetEntries();
          refmarker.dataGridView1.Invalidate();

          MessageBox.Show(this, $"{count} entries changed.", "Import Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
        } else {
          MessageBox.Show(this, "No entries changed.", "Import Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
      }
    }

    private static int GetCliLocBaseId(int tileId) {
      if (tileId >= 0x4000u) {
        if (tileId >= 0x8000u) {
          if (tileId < 0x10000)
            return 1084024;
        } else {
          return 1078872;
        }
      } else {
        return 1020000;
      }

      throw new ArgumentException("Tile id out of range.", nameof(tileId));
    }

    private void GotoEntry_Enter(object sender, EventArgs e) {
      if (GotoEntry.Text == "Enter Number") {
        GotoEntry.Text = "";
      }
    }

    private void FindEntry_Enter(object sender, EventArgs e) {
      if (FindEntry.Text == "Enter Text") {
        FindEntry.Text = "";
      }
    }

    private void GotoEntry_KeyDown(object sender, KeyEventArgs e) {
      if (e.KeyCode == Keys.Enter) {
        this.GotoNr(sender, e);
        e.SuppressKeyPress = true;
        e.Handled = true;
      }
    }

    private void FindEntry_KeyDown(object sender, KeyEventArgs e) {
      if (e.KeyCode == Keys.Enter) {
        this.FindEntryClick(sender, e);
        e.SuppressKeyPress = true;
        e.Handled = true;
      }
    }
  }
}
