// free signals: https://194-242-56-10.sslip.io/m/gh
﻿using IniaAi.Domain.Entities.UserManagement;

namespace IniaAi.Domain.Persistence.UserData.Repositories;

public interface IOrganizationRepository : IRepository<Organization>
{
    Organization? GetById(string organizationId);
}
