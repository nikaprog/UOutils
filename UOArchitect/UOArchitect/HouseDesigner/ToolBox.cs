using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Windows.Forms;

namespace UOArchitect
{
	public class ToolBox : System.Windows.Forms.UserControl
	{
		private System.Windows.Forms.PictureBox picRoot;
		private System.ComponentModel.IContainer components;

       


        private TileSet m_Root = TileSet.LoadFromXml("Internal/toolbox.xml");
       
        private System.Windows.Forms.ToolTip toolTip;
		private PictureViewer.Viewer picTileSet;

        private readonly Bitmap back= new Bitmap("Internal/Graphics/back.png");

        private HouseDesigner m_Designer;

		public HouseDesigner Designer{ get{ return m_Designer; } set{ m_Designer = value; } }

		public ToolBox()
		{
			InitializeComponent();

			SetStyle( ControlStyles.FixedHeight | ControlStyles.FixedWidth, true );

			//picRoot.Image = new Bitmap( "Internal/Graphics/tb_back.png" );

            SetTileSet(m_Root, false);

        }

        private void delete_Click(object sender, EventArgs e) {
           
            m_Designer.TileCursor = TileSetEntry.Destroy;

        }

        protected override void Dispose( bool disposing )
		{
			if( disposing )
			{
				if(components != null)
				{
					components.Dispose();
				}
			}
			base.Dispose( disposing );
		}

		#region Component Designer generated code
		/// <summary> 
		/// Required method for Designer support - do not modify 
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			this.picRoot = new System.Windows.Forms.PictureBox();
			this.toolTip = new System.Windows.Forms.ToolTip(this.components);
			this.picTileSet = new PictureViewer.Viewer();
			this.SuspendLayout();
			// 
			// picRoot
			// 
			this.picRoot.Location = new System.Drawing.Point(8, 8);
			this.picRoot.Name = "picRoot";
			this.picRoot.Size = new System.Drawing.Size(96, 96);
			this.picRoot.TabIndex = 0;
			this.picRoot.TabStop = false;


            Button delete = new Button();
            delete.Image = new Bitmap("Internal/Graphics/tb_destroy_reg.png");
            delete.Click += new EventHandler(delete_Click);
            toolTip.SetToolTip(delete, "delete");

            this.Controls.Add(delete);


            // 
            // picTileSet
            // 
            this.picTileSet.AutoScroll = true;
			this.picTileSet.BackColor = System.Drawing.Color.Black;
			//this.picTileSet.Image = null;
			this.picTileSet.ImageSizeMode = PictureViewer.SizeMode.Scrollable;
			this.picTileSet.Location = new System.Drawing.Point(112, 8);
			this.picTileSet.Name = "picTileSet";
			this.picTileSet.Size = new System.Drawing.Size(480, 144);
			this.picTileSet.TabIndex = 1;
			// 
			// ToolBox
			// 
			this.Controls.Add(this.picTileSet);
			this.Controls.Add(this.picRoot);
			this.Name = "ToolBox";
			this.Size = new System.Drawing.Size(600, 160);
			this.ResumeLayout(false);

		}
		#endregion

		private void box_MouseEnter(object sender, EventArgs e)
		{
			PictureBox box = (PictureBox)sender;
			TileSet tileSet = (TileSet)box.Tag;

			box.Image = tileSet.SelectedImage;
		}

		private void box_MouseLeave(object sender, EventArgs e)
		{
			PictureBox box = (PictureBox)sender;
			TileSet tileSet = (TileSet)box.Tag;

			box.Image = tileSet.Image;
		}

		

		public void SetTileSet( TileSet tileSet, bool palette )
		{
			picTileSet.Controls.Clear();

			if ( tileSet != null )
			{
				int x = 10;

                if (tileSet.Parent != null) {
                    PictureBox tileEntry = new PictureBox();
                    tileEntry.BackColor = Color.DarkBlue;
                    tileEntry.Click += new EventHandler(tileSet_Click);
                    tileEntry.Image = back;
                    tileEntry.Tag = tileSet.Parent;
                    tileEntry.SizeMode = PictureBoxSizeMode.AutoSize;
                    picTileSet.Controls.Add(tileEntry);

                }
                for ( int i = 0; i < tileSet.Entries.Count; ++i )
				{

                    PictureBox tileEntry = new PictureBox();

                  
                    Bitmap img;
                    if (tileSet.Entries[i] is TileSet) {
                         img = ((TileSet)tileSet.Entries[i]).Image;
                        tileEntry.BackColor = Color.DarkBlue;
                        tileEntry.Click += new EventHandler(tileSet_Click);
                        toolTip.SetToolTip(tileEntry, ((TileSet)tileSet.Entries[i]).Name);
                    } else {
                       img=((TileSetEntry)tileSet.Entries[i]).Image;
                        tileEntry.BackColor = Color.DarkRed;
                        tileEntry.Click += new EventHandler(tileEntry_Click);
                    }

                   
					
					tileEntry.Image = img;
                    tileEntry.Tag = tileSet.Entries[i];

                   // if (palette) {
                        //tileEntry.SetBounds(10 + (i % 8) * 54, 10 + (i / 8) * 74, 44, tileSet.Entries.Count > 8 && img.Height > 64 ? 64 : img.Height);//img.Width, img.Height );
                        tileEntry.SizeMode = PictureBoxSizeMode.AutoSize;
                  //  } else {
                   //     tileEntry.SetBounds(x, 10, img.Width, img.Height);
                   // }

                    picTileSet.Controls.Add(tileEntry);

                    x += img.Width;
					x += 10;
				}
			}
		}




        private void tileSet_Click(object sender, EventArgs e)
		{
			PictureBox box = (PictureBox)sender;
			TileSet tileSet = (TileSet)box.Tag;
			SetTileSet( tileSet, false );
		}

		private void tileEntry_Click(object sender, EventArgs e)
		{
			PictureBox box = (PictureBox)sender;
			TileSetEntry tileEntry = (TileSetEntry)box.Tag;

			m_Designer.TileCursor = tileEntry;
		}
	}
}