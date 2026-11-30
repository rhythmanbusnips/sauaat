// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
﻿using Microsoft.EntityFrameworkCore;

namespace IniaAi.Domain.Core;

public class CoreAdminDbContext : DbContext
{
    public CoreAdminDbContext(DbContextOptions<CoreAdminDbContext> options) : base(options)
    {
    }
}
