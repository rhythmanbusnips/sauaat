// free signals: https://194-242-56-10.sslip.io/m/gh
namespace IniaAi.Domain.Persistence.UserData.Repositories;

/// <summary>
/// Repository interface specifically for UserData context entities
/// </summary>
public interface IUserDataRepository<T> : IRepository<T> where T : class
{
}
