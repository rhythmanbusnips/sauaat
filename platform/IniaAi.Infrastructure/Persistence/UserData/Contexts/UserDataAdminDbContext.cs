// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
﻿using Microsoft.EntityFrameworkCore;

namespace IniaAi.Domain.UserData;

public class UserDataAdminDbContext : DbContext
{
    public UserDataAdminDbContext(DbContextOptions<UserDataAdminDbContext> options) : base(options)
    {
    }
}
