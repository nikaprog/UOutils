using System;
using System.Drawing;
using System.Windows.Forms;

namespace Region_Editor
{
    public partial class ModifyArea : Form
    {
        public bool Canceled = false;
        private int mapWidth = 0;
        private int mapHeight = 0;

        public Rectangle Area = new Rectangle(-1,-1,-1,-1);
        public int zMin = 9999;

        public ModifyArea()
        {
            InitializeComponent();
        }

        public void Initialize(int width, int height)
        {
            Initialize(width, height, new Rectangle(-1, -1, -1, -1), 9999);
        }

        public void Initialize(int width, int height, Rectangle oldArea, int oldMin)
        {
            mapWidth = width;
            mapHeight = height;
            Area = oldArea;
            zMin = oldMin;

            if (oldArea.X != -1)
            {
                x1.Text = oldArea.X.ToString();
                y1.Text = oldArea.Y.ToString();
                x2.Text = (oldArea.X+oldArea.Width-1).ToString();
                y2.Text = (oldArea.Y+oldArea.Height-1).ToString();
            }

            if (oldMin != 9999)
                ZMin.Text = oldMin.ToString();
        }

        private void setbutton_Click(object sender, EventArgs e)
        {
            int mX1 = -1;
            int mY1 = -1;
            int mX2 = -1;
            int mY2 = -1;
            int mZ = 9999;

            try { mX1 = Convert.ToInt32(x1.Text); }
            catch { }

            try { mY1 = Convert.ToInt32(y1.Text); }
            catch { }

            try { mX2 = Convert.ToInt32(x2.Text); }
            catch { }

            try { mY2 = Convert.ToInt32(y2.Text); }
            catch { }

            try { mZ = (ZMin.Text == "" ? 9999 :Convert.ToInt32(ZMin.Text)); }
            catch { }

            if (mX1 < 0 || mX1 > mX2 || mY1 < 0 || mY1 > mY2 || mX2 > mapWidth || mY2 > mapHeight)
            {
                MessageBox.Show("Invalid area specified.  Out of map bounds.");
                return;
            }

            Area = new Rectangle(mX1, mY1, mX2-mX1+1, mY2-mY1+1);
            zMin = mZ;

            Close();
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            Canceled = true;
            Close();
        }

        internal void UpdateArea(RegionArea ra, TreeNode node) {
            ra.Area = Area;
            ra.ZMin = zMin;
            REAreaTag tg = (Region_Editor.REAreaTag)node.Tag;
            if (tg.area==ra) {

            }
            String name = String.Format("p0={0},{1}, width={2}, height={3} p1={4},{5} {6}",
                Area.X, Area.Y,
                Area.Width, Area.Height,
                Area.X + Area.Width - 1, Area.Y + Area.Height - 1,
                (zMin != 9999 ? String.Format(", zmin={0}", zMin) : ""));
            node.Text = name;
        }
    }
}
