class ScriptureReference
{
    private string _bookName;
    private int _chapter;
    private int _startVerse;
    private int? _endVerse;

    public ScriptureReference(string name, int chapter, int verse)
    {
        _bookName = name;
        _chapter = chapter;
        _startVerse = verse;
        _endVerse = null;
    }

    public ScriptureReference(string name, int chapter, int startVerse, int endVerse)
    {
        _bookName = name;
        _chapter = chapter;
        _startVerse = startVerse;
        _endVerse = endVerse;
    }

    public void Display()
    {
        Console.Write(GetScriptureReference());
    }

    public string GetScriptureReference()
    {
        string verse;

        if (_endVerse.HasValue)
        {
            verse = $"{_startVerse}-{_endVerse.Value}";
        }
        else
        {
            verse = _startVerse.ToString();
        }

        return $"{_bookName} {_chapter}:{verse}";
    }
}
