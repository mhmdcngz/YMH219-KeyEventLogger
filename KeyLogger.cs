namespace YMH219_KeyEventLogger
{
    public class KeyLogger
    {
        private readonly List<KeyLogEntry> _entries = new List<KeyLogEntry>();
        public bool IsRecording { get; private set; }
        public IReadOnlyList<KeyLogEntry> Entries => _entries;

        public void Start()
        {
            IsRecording = true;
        }

        public void Stop()
        {
            IsRecording = false;
        }

        public KeyLogEntry? Add(KeyEventType eventType, string keyName)
        {
            if (!IsRecording)
            {
                return null;
            }

            KeyLogEntry entry = new KeyLogEntry(DateTime.Now, eventType, keyName);
            _entries.Add(entry);
            return entry;
        }

        public void Clear()
        {
            _entries.Clear();
        }

        public int GetKeyPressCount()
        {
            int count = 0;

            foreach(KeyLogEntry entry in _entries)
            {
                if(entry.EventType == KeyEventType.KeyDown)
                {
                    count++;
                }
            }

            return count;
        }

        public string? GetMostFrequentKey()
        {
            Dictionary<string, int> counts = new Dictionary<string, int>();

            foreach(KeyLogEntry entry in _entries)
            {
                if(entry.EventType != KeyEventType.KeyDown)
                {
                    continue;
                }

                if (counts.ContainsKey(entry.KeyName))
                {
                    counts[entry.KeyName]++;
                }
                else
                {
                    counts[entry.KeyName] = 1;
                }
            }

            string? mostFrequent = null;
            int max = 0;

            foreach(KeyValuePair<string, int> pair in counts)
            {
                if(pair.Value > max)
                {
                    max = pair.Value;
                    mostFrequent = pair.Key;
                }
            }

            return mostFrequent;
        }
    }
}