using UniViewer.Domain.Interfaces;

namespace UniViewer.Application.UseCases.ToggleFavorite;

public sealed class ToggleFavoriteUseCase(IHistoryRepository historyRepository)
{
    public async Task ExecuteAsync(Guid historyEntryId, CancellationToken ct = default)
    {
        var entry = await historyRepository.GetByIdAsync(historyEntryId, ct)
            ?? throw new InvalidOperationException($"History entry not found: {historyEntryId}");

        entry.IsFavorite = !entry.IsFavorite;
        await historyRepository.UpdateAsync(entry, ct);
    }
}
