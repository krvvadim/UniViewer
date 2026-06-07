using UniViewer.Infrastructure.Persistence;

namespace UniViewer.Tests.Infrastructure;

/// <summary>
/// Базовий клас для тестів репозиторіїв — створює тимчасову БД і видаляє після тесту.
/// </summary>
public abstract class DbTestBase : IAsyncLifetime
{
    protected UniViewerDbContext DbContext { get; private set; } = null!;
    private string _dbPath = "";

    public async Task InitializeAsync()
    {
        _dbPath = Path.Combine(Path.GetTempPath(), $"test_{Guid.NewGuid():N}.db");
        DbContext = new UniViewerDbContext(_dbPath);
        await DbContext.InitializeAsync();
    }

    public async Task DisposeAsync()
    {
        await DbContext.Connection.CloseAsync();
        if (File.Exists(_dbPath))
            File.Delete(_dbPath);
    }
}
