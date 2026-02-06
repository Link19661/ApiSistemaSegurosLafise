using Microsoft.EntityFrameworkCore;
using segurosApi.Models;

namespace segurosApi.Data
{
    public class SegurosContext: DbContext
    {
        public SegurosContext(DbContextOptions<SegurosContext> options)
            : base(options)
        {

        }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Plan> Planes { get; set; }
        public DbSet<Poliza> Polizas { get; set; }
        public DbSet<Pago> Pagos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Poliza>()
                .HasOne(p => p.Cliente)
                .WithMany(c => c.Polizas)
                .HasForeignKey(p => p.ClienteId);

            modelBuilder.Entity<Poliza>()
                .HasOne(p => p.Plan)
                .WithMany(pl => pl.Polizas)
                .HasForeignKey(p => p.PlanId);

            modelBuilder.Entity<Pago>()
                .HasOne(p => p.Poliza)
                .WithMany(po => po.Pagos)
                .HasForeignKey(p => p.PolizaId);
        }
    }
}
