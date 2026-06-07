namespace UniViewer.Domain.ValueObjects;

/// <summary>
/// Strongly-typed wrapper around a filesystem path. Construction validates that
/// the path is non-empty and contains no characters forbidden by the host OS,
/// so any <see cref="FilePath"/> instance can be passed to file APIs without
/// re-checking.
/// </summary>
public readonly record struct FilePath
{
    private static readonly char[] InvalidChars = System.IO.Path.GetInvalidPathChars();

    public string Value { get; }

    private FilePath(string value) => Value = value;

    public static FilePath Create(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("File path cannot be empty.", nameof(path));

        if (path.IndexOfAny(InvalidChars) >= 0)
            throw new ArgumentException($"Path contains invalid characters: {path}", nameof(path));

        return new FilePath(path);
    }

    public static implicit operator string(FilePath fp) => fp.Value;

    public override string ToString() => Value;
}
