namespace YMH219_KeyEventLogger
{
    public enum KeyEventType
    {
        KeyDown,
        KeyUp,
        KeyPress
    }


    public class KeyLogEntry
    {
        public DateTime Time { get; }
        public KeyEventType EventType { get; }
        public string KeyName { get; }

        public KeyLogEntry(DateTime time, KeyEventType eventType, string keyName)
        {
            if (string.IsNullOrWhiteSpace(keyName))
            {
                throw new ArgumentException("Tuş adı boş olamaz.", nameof(keyName));
            }

            Time = time;
            EventType = eventType;
            KeyName = keyName;
        }

        public override string ToString()
        {
            return $"[{Time:dd.MM.yyyy HH:mm:ss.ff}] {EventType,-8} {KeyName}";
        }
    }
}