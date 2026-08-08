namespace Region_Editor {
    internal class RESpawnTag : RETag {
        public Spawn spawn;
        public RESpawnTag(Region region, Spawn s) : base(eTagType.SPAWN, region) { spawn = s; }
    }
}
