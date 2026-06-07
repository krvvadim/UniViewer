using System.Diagnostics.CodeAnalysis;
using UniViewer.Application.Services;

namespace UniViewer.Presentation.Services;

public sealed class MauiEmbeddedFontProvider : IEmbeddedFontProvider, IDisposable
{
    private const string MonospaceFontAsset = "JetBrainsMono-Regular.ttf";

    private readonly SemaphoreSlim _gate = new(1, 1);
    private byte[]? _cached;

    [SuppressMessage("Maintainability", "CA1508:Avoid dead conditional code",
        Justification = "Double-checked locking: the field can be populated by another thread between the fast-path check and acquiring the semaphore.")]
    public async Task<byte[]> GetMonospaceFontBytesAsync(CancellationToken ct = default)
    {
        if (_cached is not null)
            return _cached;

        await _gate.WaitAsync(ct);
        try
        {
            if (_cached is not null)
                return _cached;

            await using var stream = await FileSystem.OpenAppPackageFileAsync(MonospaceFontAsset);
            using var ms = new MemoryStream();
            await stream.CopyToAsync(ms, ct);
            _cached = ms.ToArray();
            return _cached;
        }
        finally
        {
            _gate.Release();
        }
    }

    public void Dispose() => _gate.Dispose();
}
