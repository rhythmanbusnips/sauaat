// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using IniaAi.Domain.Entities.Workflows.Templates;
using IniaAi.WebApi.Contracts.Responses.DocumentCategories;

namespace IniaAi.Application.Mappers;

public static class DocumentCategoryDtoMapper
{
    public static DocumentCategoryDto ToDto(DocumentCategory category)
    {
        return new DocumentCategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            DisplayOrder = category.DisplayOrder,
            CreatedAt = category.CreatedAt,
        };
    }
}
