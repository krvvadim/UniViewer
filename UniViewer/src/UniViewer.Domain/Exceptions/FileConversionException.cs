using UniViewer.Domain.ValueObjects;

namespace UniViewer.Domain.Exceptions;

/// <summary>
/// Thrown when an underlying converter (DocIO, XlsIO, PresentationRenderer, …)
/// fails to render a source document into the target PDF representation.
/// </summary>
public sealed class FileConversionException : DomainException
{
    public string FilePath { get; } = "";
    public FileType FileType { get; }

    public FileConversionException() { }

    public FileConversionException(string message) : base(message) { }

    public FileConversionException(string message, Exception innerException) : base(message, innerException) { }

    public FileConversionException(string filePath, FileType fileType, string reason)
        : base($"Failed to convert file '{filePath}' (type: {fileType}): {reason}")
    {
        FilePath = filePath;
        FileType = fileType;
    }

    public FileConversionException(string filePath, FileType fileType, string reason, Exception inner)
        : base($"Failed to convert file '{filePath}' (type: {fileType}): {reason}", inner)
    {
        FilePath = filePath;
        FileType = fileType;
    }
}
