// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using IniaAi.Core.Dto.Exa.Search;

namespace IniaAi.Core.AugmentedSearch.Exa.Interfaces;

public interface IExaSearchService
{
    Task<ExaSearchResponse?> SearchAsync(ExaSearchRequest request, CancellationToken cancellationToken = default);
}
