using DriveHub.Api.Domain.Entities;
using DriveHub.Api.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace DriveHub.Api.Data
{
    public class AppDbContext : DbContext
    {
        public Guid CurrentEmpresaId { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Empresa> Empresas { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Funcionario> Funcionarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //Empresa    
            modelBuilder.Entity<Empresa>()
                .Property(e => e.Cnpj)
                .HasConversion(
                vo => vo.Numero,
                db => new Cnpj(db)
                );

            modelBuilder.Entity<Usuario>()
                .Property(u => u.Email)
                .HasConversion(
                vo => vo.Endereco,
                db => new Email(db)
                );

            modelBuilder.Entity<Usuario>()
               .Property(u => u.Senha)
               .HasConversion(
               vo => vo.Hash,
               db => Senha.Restaurar(db)
               );

            //FILTRO GLOBAL DE MULTI-TENANCY
            modelBuilder.Entity<Usuario>()
                .HasQueryFilter(u => u.EmpresaId == CurrentEmpresaId);

            //Funcionario--------
            modelBuilder.Entity<Funcionario>()
                .HasQueryFilter(f => f.EmpresaId == CurrentEmpresaId);

            modelBuilder.Entity<Funcionario>()
                .HasOne(f => f.Usuario)
                .WithOne()
                .HasForeignKey<Funcionario>(f => f.UsuarioId);


        }
    }

}
