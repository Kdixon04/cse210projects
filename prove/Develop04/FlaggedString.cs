class FlaggedString
{
    private readonly string _text;
    private bool _hasBeenUsed;

    public FlaggedString(string text) => _text = text;
    public string Text => _text;
    public bool HasBeenUsed => _hasBeenUsed;
    public void MarkAsUsed() => _hasBeenUsed = true;
    public void Reset() => _hasBeenUsed = false;
}
