sealed class InputLibraryFilter
{
    private readonly LibraryFilter _impl;

    public InputLibraryFilter(LibraryFilter impl)
    {
        _impl = impl;
    }

    public bool Status(string? str)
    {
        if (string.IsNullOrWhiteSpace(str))
            return false;

        bool ok = Enum.TryParse(str, true, out BookState state);
        if (!ok)
            return false;

        _impl.State = state;
        return true;
    }

    public void NameContains(string? str)
    {
        _impl.NameContains = string.IsNullOrWhiteSpace(str) ? null : str;
    }

    public void NameNotContains(string? str)
    {
        _impl.NameNotContains = string.IsNullOrWhiteSpace(str) ? null : str;
    }

    public void Author(string? str)
    {
        _impl.Author = string.IsNullOrWhiteSpace(str) ? null : str;
    }

    public void NameStartsWith(string? str)
    {
        _impl.NameStartsWith = string.IsNullOrWhiteSpace(str) ? null : str;
    }
}
