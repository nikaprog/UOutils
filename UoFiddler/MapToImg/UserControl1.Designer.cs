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

namespace FiddlerPlugin
{
    partial class UserControl1
    {
        /// <summary> 
        /// Erforderliche Designervariable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Verwendete Ressourcen bereinigen.
        /// </summary>
        /// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Vom Komponenten-Designer generierter Code

        /// <summary> 
        /// Erforderliche Methode für die Designerunterstützung. 
        /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
        /// </summary>
        private void InitializeComponent()
        {
            this.l_title = new System.Windows.Forms.Label();
           
            this.l_mapnr = new System.Windows.Forms.Label();

            this.b_toimg = new System.Windows.Forms.Button();
            this.b_tomap = new System.Windows.Forms.Button();
           
            this.l_imgname = new System.Windows.Forms.Label();
            this.i_imgname = new System.Windows.Forms.TextBox();
            this.b_imgname = new System.Windows.Forms.Button();

            this.l_mulname = new System.Windows.Forms.Label();
            this.i_mulname = new System.Windows.Forms.TextBox();
            this.b_mulname = new System.Windows.Forms.Button();
            this.b_tomul = new System.Windows.Forms.Button();


            this.i_facet = new System.Windows.Forms.ComboBox();

            this.selectImg = new System.Windows.Forms.OpenFileDialog();
            this.selectMul = new System.Windows.Forms.OpenFileDialog();

            int tab = 0;

            this.SuspendLayout();
            this.l_title.AutoSize = true;
            this.l_title.Location = new System.Drawing.Point(60, 10);
            this.l_title.Name = "label1";
            this.l_title.Size = new System.Drawing.Size(131, 25);
            this.l_title.TabIndex = tab++;
            this.l_title.Text = "Convert from Map to Img";

            this.l_mapnr.AutoSize = true;
            this.l_mapnr.Location = new System.Drawing.Point(30, 50);
            this.l_mapnr.Name = "label5";
            this.l_mapnr.Size = new System.Drawing.Size(100, 25);
            this.l_mapnr.TabIndex = tab++;
            this.l_mapnr.Text = "Map";

            i_facet.DropDownStyle = ComboBoxStyle.DropDownList;


            i_facet.Items.AddRange(new object[] {"Felucca",
                        "trammel",
                        "ilshenar",
                        "malas",
                        "tokuno",
                            "termur"
                            });
            this.i_facet.BackColor = System.Drawing.Color.White;
            this.i_facet.Location = new System.Drawing.Point(130, 50);

            this.i_facet.Name = "mulmaptype";

            this.i_facet.Size = new System.Drawing.Size(100, 25);
            this.i_facet.TabIndex = tab++;
            this.i_facet.SelectedIndex = 0;

            // 
            // label2
            // 
            this.l_imgname.AutoSize = true;
            this.l_imgname.Location = new System.Drawing.Point(30, 75);
            this.l_imgname.Name = "label2";
            this.l_imgname.Size = new System.Drawing.Size(70, 25);
            this.l_imgname.TabIndex = tab++;
            this.l_imgname.Text = "Image";
            // 
            // inmul
            // 
            this.i_imgname.BackColor = System.Drawing.Color.White;
            this.i_imgname.Location = new System.Drawing.Point(100, 75);
            this.i_imgname.Name = "inmul";
            this.i_imgname.Size = new System.Drawing.Size(200, 25);
            this.i_imgname.TabIndex = tab++;
            // 
            // inmulbtn
            // 
            this.b_imgname.Location = new System.Drawing.Point(320, 75);
            this.b_imgname.Name = "inmulbtn";
            this.b_imgname.Size = new System.Drawing.Size(30, 25);
            this.b_imgname.TabIndex = tab++;
            this.b_imgname.Text = "...";
            this.b_imgname.UseVisualStyleBackColor = true;
            this.b_imgname.Click += new System.EventHandler(this.imgselect);



            // 
            // multouop
            // 
            this.b_toimg.Location = new System.Drawing.Point(30, 100);
            this.b_toimg.Name = "maptoimg";
            this.b_toimg.Size = new System.Drawing.Size(80, 25);
            this.b_toimg.TabIndex = tab++;
            this.b_toimg.Text = "map to img";
            this.b_toimg.UseVisualStyleBackColor = true;
            this.b_toimg.Click += new System.EventHandler(this.toimg);

            // 
            // multouop
            // 
            this.b_tomap.Location = new System.Drawing.Point(130, 100);
            this.b_tomap.Name = "imgtomap";
            this.b_tomap.Size = new System.Drawing.Size(80, 25);
            this.b_tomap.TabIndex = tab++;
            this.b_tomap.Text = "img to map";
            this.b_tomap.UseVisualStyleBackColor = true;
            this.b_tomap.Click += new System.EventHandler(this.tomap);




            // 
            // label2
            // 
            this.l_mulname.AutoSize = true;
            this.l_mulname.Location = new System.Drawing.Point(30, 125);
            this.l_mulname.Name = "label2";
            this.l_mulname.Size = new System.Drawing.Size(70, 25);
            this.l_mulname.TabIndex = tab++;
            this.l_mulname.Text = "Mul";
            // 
            // inmul
            // 
            this.i_mulname.BackColor = System.Drawing.Color.White;
            this.i_mulname.Location = new System.Drawing.Point(100, 125);
            this.i_mulname.Name = "inmul";
            this.i_mulname.Size = new System.Drawing.Size(200, 25);
            this.i_mulname.TabIndex = tab++;
            // 
            // inmulbtn
            // 
            this.b_mulname.Location = new System.Drawing.Point(320, 125);
            this.b_mulname.Name = "inmulbtn";
            this.b_mulname.Size = new System.Drawing.Size(30, 25);
            this.b_mulname.TabIndex = tab++;
            this.b_mulname.Text = "...";
            this.b_mulname.UseVisualStyleBackColor = true;
            this.b_mulname.Click += new System.EventHandler(this.mulselect);



            // 
            // multouop
            // 
            this.b_tomul.Location = new System.Drawing.Point(130, 150);
            this.b_tomul.Name = "save map";
            this.b_tomul.Size = new System.Drawing.Size(80, 25);
            this.b_tomul.TabIndex = tab++;
            this.b_tomul.Text = "save mul";
            this.b_tomul.UseVisualStyleBackColor = true;
            this.b_tomul.Click += new System.EventHandler(this.save);




            // 
            // selectfile
            // 
            this.selectImg.CheckFileExists = false;
            this.selectImg.Filter = "PNG|*.png";

            this.selectMul.CheckFileExists = false;
            this.selectMul.Filter = "MUL|*.mul";


            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.l_title);

            this.Controls.Add(this.l_mapnr);
            this.Controls.Add(this.b_toimg);
            this.Controls.Add(this.b_tomap);
            this.Controls.Add(this.b_tomul);
            this.Controls.Add(this.l_imgname);
            this.Controls.Add(this.i_imgname);
            this.Controls.Add(this.b_imgname);

            this.Controls.Add(this.l_mulname);
            this.Controls.Add(this.i_mulname);
            this.Controls.Add(this.b_mulname);

            this.Controls.Add(this.i_facet);
            this.Name = "UserControl1";
            this.Size = new System.Drawing.Size(489, 301);


            this.ResumeLayout(false);

        }

        Map GetMap(int i) {
            switch (i){
            case 0: return Ultima.Map.Felucca;
            case 1: return Ultima.Map.Trammel;
            case 2: return Ultima.Map.Ilshenar;
            case 3: return Ultima.Map.Malas;
            case 4: return Ultima.Map.Tokuno;
            case 5: return Ultima.Map.TerMur;

            }
            return null;
        }


        private void imgselect(object sender, EventArgs e) {
            if (selectImg.ShowDialog() == DialogResult.OK) {
                i_imgname.Text = selectImg.FileName;
            }
        }

        private void mulselect(object sender, EventArgs e) {
            if (selectMul.ShowDialog() == DialogResult.OK) {
                i_mulname.Text = selectMul.FileName;
            }
        }

        private void tomap(object sender, EventArgs e) {
            if (!File.Exists(i_imgname.Text)) {
                MessageBox.Show(String.Format("Image {0} does not exist", i_imgname.Text));
                return;
            }
            Console.WriteLine("import {0} to map {1}",i_imgname.Text, i_facet.SelectedIndex);
            Bitmap img = new Bitmap(i_imgname.Text);

            Ultima.Map map = GetMap(i_facet.SelectedIndex);

            for (int x = 0; x < map.Width; x++)
                for (int y = 0; y < map.Height; y++) {
                    Ultima.Tile t = map.Tiles.GetLandTile(x, y);
                    var v=img.GetPixel(x, y);
                    int g = v.G;
                    int b = v.B;
                    g = g >> 1;
                    g = g & 0x7f;

                    b = b >> 1;
                    b = b & 0x7f;

                    var id =(ushort) ((g << 7) + b);
                    var z = v.R - 128;
                  //  Console.WriteLine("{0:X} {1:X} {2:X} {3:X} {4:X} {5:X}", v.R, v.G, v.B, g, b, id);
                    t.Set(id,(sbyte)z);
                    map.Tiles.SetLandTile(x, y, t);
                }
            map.ResetCache(); 
            FiddlerControls.Events.FireMapSizeChangeEvent(); //trigger reload

            MessageBox.Show(String.Format("Image {0} loaded", i_imgname.Text));
        }

        private void toimg(object sender, EventArgs e) {
            if (File.Exists(i_imgname.Text)) {
                MessageBox.Show(String.Format("Image {0} does exist", i_imgname.Text));
                return;
            }
            Console.WriteLine("export {0} to img from map {1}", i_imgname.Text, i_facet.SelectedIndex);
            Ultima.Map map = GetMap(i_facet.SelectedIndex);
            Bitmap img = new Bitmap(map.Width,map.Height,PixelFormat.Format24bppRgb); //w
            
            for (int x = 0; x < map.Width; x++)
                for (int y = 0; y < map.Height; y++) {
                    Ultima.Tile t = map.Tiles.GetLandTile(x, y);
                    var r = t.Z +128;
                    var g = ((t.ID >> 7) << 1) & 0xff;
                    var b = (t.ID << 1) & 0xff;
                    img.SetPixel(x, y, Color.FromArgb(r, g, b));
                }
            img.Save(i_imgname.Text, ImageFormat.Png);
            MessageBox.Show(String.Format("Image {0} saved", i_imgname.Text));
        }

        private void save(object sender, EventArgs e) {
            Ultima.Map map = GetMap(i_facet.SelectedIndex);
            string fname= i_mulname.Text;
            map.Save(fname);

        }


        #endregion


        private Label l_title;
       
        private Label l_mapnr;
        private Button b_toimg;
        private Button b_tomap;
        private Label l_imgname;
        private TextBox i_imgname;
        private Button b_imgname;
        private Label l_mulname;
        private TextBox i_mulname;
        private Button b_mulname;
        private Button b_tomul;

        private ComboBox i_facet;

                private OpenFileDialog selectImg;
        private OpenFileDialog selectMul;
    }
}
