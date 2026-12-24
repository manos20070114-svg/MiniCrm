using Microsoft.EntityFrameworkCore;
using MiniCrm.Domain.Entities;

namespace MiniCrm.Infrastructure.Persistence
{
    public class MiniCrmDbContext: DbContext
    {
        public DbSet<Contact> Contacts { get; private set; }

        public MiniCrmDbContext(DbContextOptions<MiniCrmDbContext> options)
        : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(MiniCrmDbContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }
    }
}
