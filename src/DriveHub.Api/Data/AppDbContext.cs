using DriveHub.Api.Domain.Entities;
using DriveHub.Api.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace DriveHub.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Empresa>()
                .Property(e => e.Cnpj)
                .HasConversion(
                vo => vo.Numero,
                db => new Cnpj(db)
                );

        }
    }

}
