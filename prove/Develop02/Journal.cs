class Journal
{
    private readonly List<JournalEntry> _entries = new List<JournalEntry>();
    private const string Separator = "~|~";

    public void DisplayJournal()
    {
        if (_entries.Count == 0)
        {
            Console.WriteLine("There are no journal entries to display.");
            return;
        }

        foreach (JournalEntry entry in _entries)
        {
            entry.DisplayJournalEntry();
            Console.WriteLine();
        }
    }

    public void CreateEntry()
    {
        JournalEntry newEntry = new JournalEntry();
        newEntry.CreateJournalEntry();
        _entries.Add(newEntry);
        Console.WriteLine("Journal entry saved.");
    }

    public void WriteToFile(string filename)
    {
        try
        {
            using StreamWriter outputFile = new StreamWriter(filename);
            foreach (JournalEntry entry in _entries)
            {
                outputFile.WriteLine(entry.ToFileString(Separator));
            }

            Console.WriteLine($"Journal saved to {filename}.");
        }
        catch (IOException)
        {
            Console.WriteLine("The journal could not be saved. Check the filename and try again.");
        }
    }

    public void ReadFromFile(string filename)
    {
        try
        {
            string[] lines = File.ReadAllLines(filename);
            List<JournalEntry> loadedEntries = new List<JournalEntry>();

            foreach (string line in lines)
            {
                string[] parts = line.Split(Separator);
                if (parts.Length >= 3)
                {
                    loadedEntries.Add(new JournalEntry(parts[0], parts[1], parts[2]));
                }
            }

            _entries.Clear();
            _entries.AddRange(loadedEntries);
            Console.WriteLine($"Journal loaded from {filename}.");
        }
        catch (IOException)
        {
            Console.WriteLine("The journal could not be loaded. Check the filename and try again.");
        }
    }
}
