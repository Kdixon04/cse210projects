class Scripture
{
    private List<Word> _words;
    private ScriptureReference _reference;

    public Scripture(string bookName, int chapter, int verse, string text)
    {
        _reference = new ScriptureReference(bookName, chapter, verse);
        _words = ConvertToWordList(text);
    }

    public Scripture(string bookName, int chapter, int startVerse, int endVerse, string text)
    {
        _reference = new ScriptureReference(bookName, chapter, startVerse, endVerse);
        _words = ConvertToWordList(text);
    }

    public void Display()
    {
        _reference.Display();
        Console.WriteLine();

        foreach (Word word in _words)
        {
            Console.Write($"{word.GetWordString()} ");
        }

        Console.WriteLine();
    }

    public void HideRandomWords(int numberToHide)
    {
        Random random = new Random();
        List<Word> visibleWords = _words.Where(word => !word.IsHidden()).ToList();
        int amountToHide = Math.Min(numberToHide, visibleWords.Count);

        for (int i = 0; i < amountToHide; i++)
        {
            int index = random.Next(visibleWords.Count);
            visibleWords[index].Hide();
            visibleWords.RemoveAt(index);
        }
    }

    public bool IsCompletelyHidden()
    {
        return _words.All(word => word.IsHidden());
    }

    private List<Word> ConvertToWordList(string text)
    {
        List<Word> tempWordList = new List<Word>();
        string[] tempWords = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        foreach (string w in tempWords)
        {
            tempWordList.Add(new Word(w));
        }

        return tempWordList;
    }
}
