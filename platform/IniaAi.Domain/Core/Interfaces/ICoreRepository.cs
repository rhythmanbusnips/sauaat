// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
using IniaAi.Domain.Persistence.UserData.Repositories;

namespace IniaAi.Domain.Core.Interfaces;

/// <summary>
/// Repository interface specifically for Core context entities
/// </summary>
public interface ICoreRepository<T> : IRepository<T> where T : class
{
}
