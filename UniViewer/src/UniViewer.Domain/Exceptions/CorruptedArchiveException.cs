namespace UniViewer.Domain.Exceptions;

/// <summary>
/// Thrown when an archive cannot be opened because it is malformed or stored in
/// a format the library does not understand.
/// </summary>
public sealed class CorruptedArchiveException : DomainException
{
    public string FilePath { get; } = "";

    public CorruptedArchiveException() { }

    public CorruptedArchiveException(string filePath)
        : base($"Archive is corrupted or its format is not supported: {filePath}")
    {
        FilePath = filePath;
    }

    public CorruptedArchiveException(string filePath, Exception inner)
        : base($"Archive is corrupted or its format is not supported: {filePath}", inner)
    {
        FilePath = filePath;
    }
}
