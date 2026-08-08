namespace Region_Editor {
    internal class RETag {
        internal Region region;

        public RETag(eTagType type, Region region) {
            this.type = type;
            this.region = region;
        }

        public enum eTagType { REGION, GOLOCATION, ENTRANCE, AREA, AREAS, SPAWNS, SPAWN,  RUNENAME, MUSIC, MINZRANGE, LOGOUTDELAY, GUARDS, SMARTHOUSING, QUESTTYPE, QUESTNOENTRY, QUESTCOMPLETE };
        public eTagType type { get; internal set; }
    }
}
