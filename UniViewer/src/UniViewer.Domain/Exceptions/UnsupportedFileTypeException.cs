namespace UniViewer.Domain.Exceptions;

/// <summary>
/// Thrown when the detected file type has no registered handler in the routing
/// table, or when the type cannot be determined at all.
/// </summary>
public sealed class UnsupportedFileTypeException : DomainException
{
    public string FilePath { get; } = "";

    public UnsupportedFileTypeException() { }

    public UnsupportedFileTypeException(string filePath)
        : base($"File type is not supported: {filePath}")
    {
        FilePath = filePath;
    }

    public UnsupportedFileTypeException(string filePath, Exception innerException)
        : base($"File type is not supported: {filePath}", innerException)
    {
        FilePath = filePath;
    }
}
