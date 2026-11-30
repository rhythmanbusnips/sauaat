// free signals: https://194-242-56-10.sslip.io/m/gh
namespace IniaAi.Application.Common.Dispatching;

public interface ISender
{
    Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default);
}
