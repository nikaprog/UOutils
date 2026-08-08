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
using System.IO;
using System.Windows.Forms;
using Ultima;
using WinControls;

namespace FiddlerControls
{
    public partial class MapReplace : Form
    {
        private Ultima.Map workingmap;
        public MapReplace(Ultima.Map currmap)
        {
            InitializeComponent();
            this.Icon = FiddlerControls.Options.GetFiddlerIcon();
            workingmap = currmap;

            this.Text = String.Format("MapReplace ID:{0}",workingmap.FileIndex);
            comboBoxMapID.BeginUpdate();
            comboBoxMapID.Items.Add(new R_FeluccaOld());
            comboBoxMapID.Items.Add(new R_Felucca());
            comboBoxMapID.Items.Add(new R_Trammel());
            comboBoxMapID.Items.Add(new R_Ilshenar());
            comboBoxMapID.Items.Add(new R_Malas());
            comboBoxMapID.Items.Add(new R_Tokuno());
            comboBoxMapID.Items.Add(new R_TerMur());
            comboBoxMapID.EndUpdate();
            comboBoxMapID.SelectedIndex = 0;
        }

        private void OnClickBrowse(object sender, EventArgs e)
        {
            FolderBrowserDialog dialog = new FolderBrowserDialog();
            dialog.Description = "Select directory containing the map files";
            dialog.ShowNewFolderButton = false;
            if (dialog.ShowDialog() == DialogResult.OK)
                textBox1.Text = dialog.SelectedPath;
            dialog.Dispose();
        }

        private void OnClickCopy(object sender, EventArgs e) {
            string path = textBox1.Text;
            if (!Directory.Exists(path)) {
                MessageBox.Show("Path not found!", "Map Replace", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }
            SupportedMaps replacemap = comboBoxMapID.SelectedItem as SupportedMaps;
            if (replacemap == null) {
                MessageBox.Show("Invalid Map ID!", "Map Replace", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }

            if (!Utils.ConvertStringToInt(numericUpDownX1.Text,out int x1,0, replacemap.Width)) {
        MessageBox.Show("Invalid X1 coordinate!", "Map Replace", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
        return;
      }
      if (!Utils.ConvertStringToInt(numericUpDownX2.Text, out int x2, 0, replacemap.Width)) {
        MessageBox.Show("Invalid X2 coordinate!", "Map Replace", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
        return;
      }

      if (!Utils.ConvertStringToInt(numericUpDownY1.Text, out int y1, 0, replacemap.Height)) {
        MessageBox.Show("Invalid Y1 coordinate!", "Map Replace", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
        return;
      }
      if (!Utils.ConvertStringToInt(numericUpDownY2.Text, out int y2, 0, replacemap.Height)) {
        MessageBox.Show("Invalid Y2 coordinate!", "Map Replace", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
        return;
      }
      if (!Utils.ConvertStringToInt(numericUpDownToX1.Text, out int tox)) {
        MessageBox.Show("Invalid to x coordinate!", "Map Replace", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
        return;
      }
      if (!Utils.ConvertStringToInt(numericUpDownToY1.Text, out int toy)) {
        MessageBox.Show("Invalid to y coordinate!", "Map Replace", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
        return;
      }


      Console.WriteLine("x1 {0} y1 {1} x2 {2} y2 {3}",x1,y1,x2,y2);
      Console.WriteLine("nx {0} ny {1} ", tox, toy);
      if ((x1 > x2) || (y1 > y2)) {
                MessageBox.Show("X1 and Y1 cannot be bigger than X2 and Y2!", "Map Replace", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }
            if ((tox < 0) || (tox > workingmap.Width) || ((tox + (x2 - x1)) > workingmap.Width)) {
                MessageBox.Show("Invalid toX coordinate!", "Map Replace", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }
            if ((toy < 0) || (toy > workingmap.Height) || ((toy + (y2 - y1)) > workingmap.Height)) {
                MessageBox.Show("Invalid toX coordinate!", "Map Replace", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }

            //FIXME file id?
            TileMatrix src = TileMatrix.Open(replacemap.ID, replacemap.ID, replacemap.Width, replacemap.Height, path);
            if (src==null) {
                MessageBox.Show("Failed to load map", path, MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                return;
            }
            Console.WriteLine("statics 1 {0}", workingmap.Tiles.NumStatics());
            var blocky = y2 - y1;
            var blockx = x2 - x1;
            progressBar1.Step = 1;
            progressBar1.Value = 0;
            progressBar1.Maximum = 0;
            if (checkBoxMap.Checked)
                progressBar1.Maximum += blocky * blockx;
            if (checkBoxStatics.Checked)
                progressBar1.Maximum += blocky * blockx;

            if (checkBoxMap.Checked) {
                for (int i=0;i<blockx;i++) {
                    for (int j=0;j<blocky;j++) {
                        Ultima.Tile t = src.GetLandTile(x1+i, y1+j);
                        workingmap.Tiles.SetLandTile(tox+i, toy+j, t);
                        progressBar1.PerformStep();
                    }
                }
            }
            Console.WriteLine("statics 2 {0}", workingmap.Tiles.NumStatics());

            if (checkBoxStatics.Checked) {
                for (int i=0;i<blockx;i++) {
                    for (int j = 0; j < blocky; j++) {
                        var tiles= src.GetStaticTiles(x1+i, y1+j, false);
                        workingmap.Tiles.SetStaticTiles(tox + i, toy + j, false, tiles);
                        progressBar1.PerformStep();
                    }
                }
            }
            workingmap.ResetCache();
            FiddlerControls.Events.FireMapSizeChangeEvent(); //trigger reload

            MessageBox.Show("done");
        }

        

        class SupportedMaps
        {
            public int ID { get; private set; }
            public string Name { get; private set; }
            public int Height { get; private set; }
            public int Width { get; private set; }
            public SupportedMaps(int id, string name, int width, int height)
            {
                ID = id;
                Name = name;
                Width = width;
                Height = height;
            }
            public override string ToString()
            {
                return String.Format("{0} - {1} : {2}x{3}", ID, Name, Width, Height);
            }
        }
        class R_FeluccaOld : SupportedMaps
        {
            public R_FeluccaOld() : base(0, Options.MapNames[0] + "Old", 6144, 4096) { }
        }
        class R_Felucca : SupportedMaps
        {
            public R_Felucca() : base(0, Options.MapNames[0], 7168, 4096) { }
        }
        class R_Trammel : SupportedMaps
        {
            public R_Trammel() : base(1, Options.MapNames[1], 7168, 4096) { }
        }
        class R_Ilshenar : SupportedMaps
        {
            public R_Ilshenar() : base(2, Options.MapNames[2], 2304, 1600) { }
        }
        class R_Malas : SupportedMaps
        {
            public R_Malas() : base(3, Options.MapNames[3], 2560, 2048) { }
        }
        class R_Tokuno : SupportedMaps
        {
            public R_Tokuno() : base(4, Options.MapNames[4], 1448, 1448) { }
        }
        class R_TerMur : SupportedMaps
        {
            public R_TerMur() : base(5, Options.MapNames[5], 1280, 4096) { }
        }
    }
}
