using CyberAcademy.Application.Abstractions;
using CyberAcademy.Domain;

namespace CyberAcademy.Application.Catalog;

public sealed record CatalogFilter(Platform? Platform = null, ProgressStatus? Status = null, string? Search = null);

public sealed record CatalogItem(ModuleStep Step, string ModuleTitle, ProgressStatus Status, string? Notes, DateTimeOffset? CompletedAt);

public sealed class CatalogService(ICatalogRepository catalog, IProgressRepository progress)
{
    public async Task<IReadOnlyList<CatalogItem>> GetItemsAsync(CatalogFilter? filter = null, CancellationToken ct = default)
    {
        filter ??= new CatalogFilter();
        var modules = (await catalog.GetModulesAsync(ct)).ToDictionary(m => m.Id);
        var steps = await catalog.GetStepsAsync(ct);
        var all = await progress.GetAllAsync(ct);

        var items = steps
            .Where(s => s.Kind == StepKind.External)
            .Select(s =>
            {
                all.TryGetValue(s.Id, out var p);
                var moduleTitle = modules.TryGetValue(s.ModuleId, out var m) ? m.Title : s.ModuleId;
                return new CatalogItem(s, moduleTitle, p?.Status ?? ProgressStatus.NotStarted, p?.Notes, p?.CompletedAt);
            });

        if (filter.Platform is { } platform)
            items = items.Where(i => i.Step.Platform == platform);
        if (filter.Status is { } status)
            items = items.Where(i => i.Status == status);
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.Trim();
            items = items.Where(i =>
                i.Step.Title.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                i.Step.Topic.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                i.Step.Description.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        return items.OrderBy(i => modules.TryGetValue(i.Step.ModuleId, out var m) ? m.Order : int.MaxValue)
                    .ThenBy(i => i.Step.Order)
                    .ToList();
    }
}
