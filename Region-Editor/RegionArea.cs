using System.Drawing;

namespace Region_Editor {
    public class RegionArea {
        private Rectangle _Area;
        private int _ZMin;

        public Rectangle Area { get { return _Area; } set { _Area = value; } }
        public int ZMin { get { return _ZMin; } set { _ZMin = value; } }

        public RegionArea(Rectangle area)
            : this(area, 9999) {
        }

        public RegionArea(Rectangle area, int zMin) {
            _Area = area;
            _ZMin = zMin;
        }
    }
}
