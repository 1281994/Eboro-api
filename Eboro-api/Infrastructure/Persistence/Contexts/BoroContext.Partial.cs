using Microsoft.EntityFrameworkCore;

namespace Eboro_api.Infrastructure.Persistence.Contexts;

public partial class BoroContext
{
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        _ = modelBuilder.Model;
    }
}


