using Shared.Entities;
using Shared.Repositories;

namespace Business.Services;

public class LabCategoryService
{
    private readonly ILabCategoryRepository _categories;

    public LabCategoryService(ILabCategoryRepository categories)
    {
        _categories = categories;
    }

    public async Task<IReadOnlyList<LabCategoryTrainingRequirement>> GetRequirementsAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default)
    {
        var category = await _categories.GetByIdAsync(categoryId, cancellationToken)
            ?? throw new InvalidOperationException($"Lab category {categoryId} was not found.");

        return category.RequiredTrainings.ToList();
    }
}
