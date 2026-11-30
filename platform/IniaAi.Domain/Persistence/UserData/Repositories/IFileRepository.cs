// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
﻿using File = IniaAi.Domain.Entities.Documents.File;

namespace IniaAi.Domain.Persistence.UserData.Repositories;

/// <summary>
/// Represents a repository for managing files.
/// </summary>
public interface IFileRepository : IRepository<File>
{
}
