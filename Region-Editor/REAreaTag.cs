namespace Region_Editor {
    internal class REAreaTag : RETag {
        public RegionArea area;
        public REAreaTag(Region region,RegionArea area) : base(eTagType.AREA, region) { this.area = area; }
    }
}
