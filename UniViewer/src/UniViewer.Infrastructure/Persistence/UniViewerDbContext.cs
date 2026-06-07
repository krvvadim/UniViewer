using SQLite;
using UniViewer.Infrastructure.Persistence.DataModels;

namespace UniViewer.Infrastructure.Persistence;

public sealed class UniViewerDbContext : IDisposable
{
    private readonly SemaphoreSlim _initLock = new(1, 1);
    private bool _initialized;

    public void Dispose() => _initLock.Dispose();

    public SQLiteAsyncConnection Connection { get; }

    public UniViewerDbContext(string dbPath)
    {
        var flags = SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache;
        Connection = new SQLiteAsyncConnection(dbPath, flags);
    }

    public async Task InitializeAsync()
    {
        if (_initialized) return;
        await _initLock.WaitAsync();
        try
        {
            if (_initialized) return;
            SQLitePCL.Batteries_V2.Init();
            await Connection.CreateTableAsync<HistoryEntryRecord>();
            await Connection.CreateTableAsync<ProjectFolderRecord>();
            await Connection.CreateTableAsync<ConversionCacheRecord>();
            _initialized = true;
        }
        finally
        {
            _initLock.Release();
        }
    }

    /// <summary>
    /// Ensures the database schema has been initialised and returns the
    /// connection. Repositories should call this method instead of using
    /// <see cref="Connection"/> directly so the schema is created on demand.
    /// </summary>
    public async Task<SQLiteAsyncConnection> GetConnectionAsync(CancellationToken ct = default)
    {
        await InitializeAsync();
        return Connection;
    }
}
