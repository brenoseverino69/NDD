using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NDD.Models;

namespace NDD.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Gestor> Gestors { get; set; } = default!;
        public DbSet<Cliente> Clientes { get; set; } = default!;
        public DbSet<Empresa> Empresas { get; set; } = default!;
        public DbSet<TerceiroSetor> TerceiroSetors { get; set; } = default!;
        public DbSet<DocumentoTemporario> DocumentoTemporarios { get; set; } = default!;
        public DbSet<DocumentoDefinitivo> DocumentoDefinitivoes { get; set; } = default!;
    }
}
