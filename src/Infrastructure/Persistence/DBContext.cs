using Catasa.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Catasa.Infrastructure.Persistence;

    public class DBContext:IdentityDbContext<Empleado>
    {
        public DBContext(DbContextOptions<DBContext> options) : base(options)
        {
        }
       
protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Fichaje>(entity =>
            {
                entity.HasOne(f => f.Empleado)
                    .WithMany(e => e.Fichajes)
                    .HasForeignKey(f => f.EmpleadoId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<Vacaciones>(entity =>
            {
                entity.HasOne(e => e.Empleado)
                    .WithMany(e => e.Vacaciones)
                    .HasForeignKey(e => e.EmpleadoId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<Ausencia>(entity =>
            {
                entity.HasOne(a => a.Empleado)
                    .WithMany(e => e.Ausencias)
                    .HasForeignKey(e => e.EmpleadoId)
                    .OnDelete(DeleteBehavior.Restrict);
    
                entity.HasOne(a => a.TipoAusencia)
                    .WithMany(e => e.Ausencias)
                    .HasForeignKey(a => a.TipoAusenciaId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Configuración adicional de las entidades
                modelBuilder.Entity<Empleado>(entity =>
                {
                    entity.Property(e => e.Nombre).HasMaxLength(30).IsUnicode(false);
                    entity.Property(e => e.Apellidos).HasMaxLength(100).IsUnicode(false);
                });
                modelBuilder.Entity<TipoAusencia>(entity =>
                {
                    entity.Property(e => e.Description).HasMaxLength(100).IsUnicode(false);
                });
                
        }

        public DbSet<TipoAusencia> TipoAusencias { get; set; }
        public DbSet<Vacaciones> Vacaciones { get; set; }   
        public DbSet<Fichaje> Fichajes { get; set; }
        public DbSet<Ausencia> Ausencias { get; set; }



    }
