// // Nika 5/27/2019
// //
// //
using System;
using System.Drawing;
using System.Windows.Forms;
namespace PictureViewer {
    public enum SizeMode {Scrollable };
//    public class Viewer : System.Windows.Forms.PictureBox {
        public class Viewer : FlowLayoutPanel  {
        //private PictureBox picture=new PictureBox();

        public Viewer() {
          //  this.AutoScroll = true;
         //   this.AutoScroll = false;
            //Controls.Add(picture);

            //picture.SizeMode = PictureBoxSizeMode.AutoSize;
            //picture.Image = bmp;

           
        }
     
        //public  Bitmap Image { get; set; }
        //public bool AutoScroll { get; set; }

        public SizeMode ImageSizeMode { get; set; }
        //public Image Image { get { return picture.Image; } set { picture.Image = value; } }
    }
}
