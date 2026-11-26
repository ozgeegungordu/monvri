using Microsoft.EntityFrameworkCore;

namespace Monvri.Infrastructure.Persistence;

public class MonvriDbContext : DbContext
{
    public MonvriDbContext(
        DbContextOptions<MonvriDbContext> options)
        : base(options)
    {
    }
}