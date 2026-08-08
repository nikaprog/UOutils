namespace Region_Editor {
    public class Spawn {
        private int _SpawnID;
        private string _SpawnType;
        private int _SpawnMinSeconds;
        private int _SpawnMaxSeconds;
        private int _SpawnAmount;

        public int SpawnID { get { return _SpawnID; } set { _SpawnID = value; } }
        public string SpawnType { get { return _SpawnType; } set { _SpawnType = value; } }
        public int SpawnMinSeconds { get { return _SpawnMinSeconds; } set { _SpawnMinSeconds = value; } }
        public int SpawnMaxSeconds { get { return _SpawnMaxSeconds; } set { _SpawnMaxSeconds = value; } }
        public int SpawnAmount { get { return _SpawnAmount; } set { _SpawnAmount = value; } }

        public Spawn(int id, string type, int minSeconds, int maxSeconds, int amount) {
            _SpawnID = id;
            _SpawnType = type;
            _SpawnMinSeconds = minSeconds;
            _SpawnMaxSeconds = maxSeconds;
            _SpawnAmount = amount;
        }
    }
}
