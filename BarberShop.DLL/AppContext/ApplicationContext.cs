using BarberShop.Core.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BarberShop.DAL.AppContext
{
    public class ApplicationContext : IdentityDbContext<Usuario>
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options)
        {

        }

        public DbSet<Corte> Cortes { get; set; }

        public DbSet<Barbero> Barberos { get; set; }

        public DbSet<Cliente> Clientes { get; set; }

        public DbSet<Cita> Citas { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            #region User configuration
            builder.Entity<Usuario>()
                .Property(u => u.Cedula)
                .HasMaxLength(13);

            builder.Entity<Usuario>()
                .Property(u => u.Nombre)
                .HasMaxLength(50);

            builder.Entity<Usuario>()
                .Property(u => u.Apellido)
                .HasMaxLength(50);

            builder.Entity<Usuario>()
                .Property(u => u.Edad)
                .HasMaxLength(3);
            #endregion

            #region Cut configuration
            builder.Entity<Corte>()
                .HasKey(c => c.Id);

            builder.Entity<Corte>()
                .Property(c => c.Id)
                .ValueGeneratedOnAdd();

            builder.Entity<Corte>()
                .Property(c => c.Tipo)
                .HasMaxLength(30);

            builder.Entity<Corte>()
                .Property(c => c.Precio)
                .HasPrecision(10, 2);
            #endregion

            #region Barber configuration

            builder.Entity<Barbero>()
                .HasKey(b => b.Id);

            builder.Entity<Barbero>()
                .Property(b => b.Id)
                .ValueGeneratedOnAdd();

            builder.Entity<Barbero>()
                .HasMany(b => b.Clientes)
                .WithOne(c => c.BarberoAsignado)
                .HasConstraintName("FK__Barbero__Clientes")
                .HasPrincipalKey(b => b.Id)
                .HasForeignKey(c => c.Id)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Barbero>()
                .HasMany(b => b.Citas)
                .WithOne(c => c.BarberoAsignado)
                .HasConstraintName("FK__Barbero__Citas")
                .HasPrincipalKey(b => b.Id)
                .HasForeignKey(c => c.Id)
                .OnDelete(DeleteBehavior.Restrict);

            #endregion

            #region Client configuration

            builder.Entity<Cliente>()
                .HasKey(c => c.Id);

            builder.Entity<Cliente>()
                .Property(c => c.Id)
                .ValueGeneratedOnAdd();

            builder.Entity<Cliente>()
                .HasMany(c => c.HistorialDeCitas)
                .WithOne(c => c.ClienteAsignado)
                .HasConstraintName("FK__Cliente__HistorialDeCitas")
                .HasPrincipalKey(c => c.Id)
                .HasForeignKey(c => c.ClienteAsignadoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Cliente>()
                .HasOne(c => c.BarberoAsignado)
                .WithMany(b => b.Clientes)
                .HasConstraintName("FK__Cliente__BarberoAsignado")
                .HasPrincipalKey(b => b.Id)
                .HasForeignKey(c => c.BarberoAsignadoId)
                .OnDelete(DeleteBehavior.Restrict);

            #endregion

            #region Appointment configuration

            builder.Entity<Cita>()
                .HasKey(c => c.Id);

            builder.Entity<Cita>()
                .Property(c => c.Id)
                .ValueGeneratedOnAdd();

            builder.Entity<Cita>()
                .HasOne(c => c.ClienteAsignado)
                .WithMany(c => c.HistorialDeCitas)
                .HasConstraintName("FK__Cita__ClienteAsignado")
                .HasForeignKey(c => c.ClienteAsignadoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Cita>()
                .HasOne(c => c.BarberoAsignado)
                .WithMany(b => b.Citas)
                .HasConstraintName("FK__Cita__BarberoAsignado")
                .HasForeignKey(c => c.BarberoAsignadoId)
                .OnDelete(DeleteBehavior.Restrict);
            
            builder.Entity<Cita>()
                .Property(c => c.PrecioTotal)
                .HasPrecision(10, 2);

            #endregion


            foreach (var entityType in builder.Model.GetEntityTypes())
            {
                if (typeof(AuditEntity).IsAssignableFrom(entityType.ClrType))
                {
                    var modelbuilder = builder.Entity(entityType.ClrType);
                    builder.Entity(entityType.ClrType)
                        .Property(nameof(AuditEntity.CreationDate))
                        .HasColumnName("Creation_Date")
                        .HasDefaultValueSql("GETDATE()")
                        .HasColumnType("datetime");

                    builder.Entity(entityType.ClrType)
                        .Property(nameof(AuditEntity.ModificationDate))
                        .HasColumnName("Modification_Date")
                        .HasDefaultValueSql("GETDATE()")
                        .HasColumnType("datetime");

                    builder.Entity(entityType.ClrType)
                        .Property(nameof(AuditEntity.IsDeleted))
                        .HasColumnName("Is_Deleted")
                        .HasDefaultValue(false);

                    builder.Entity(entityType.ClrType)
                        .Property(nameof(AuditEntity.CreatedBy))
                        .IsRequired(false)
                        .HasColumnName("Created_By")
                        .HasMaxLength(70);

                    var parameter = Expression.Parameter(entityType.ClrType, "e");
                    var deletedProp = Expression.Property(parameter, nameof(AuditEntity.IsDeleted));
                    var condition = Expression.Equal(deletedProp, Expression.Constant(false));
                    var lambda = Expression.Lambda(condition, parameter);
                    builder.Entity(entityType.ClrType)
                        .HasQueryFilter(lambda);
                }
            }

            SeedRoles(builder);
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            ApplyAuditRules();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void ApplyAuditRules()
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.Entity is AuditEntity && (e.State == EntityState.Added || e.State == EntityState.Modified));

            foreach (var entry in entries)
            {
                var auditEntity = (AuditEntity)entry.Entity;
                if (entry.State == EntityState.Added)
                {
                    auditEntity.SetCreationDate();
                }
                auditEntity.SetModificationDate();
            }   
        }

        public void SoftDelete<TEntity>(TEntity entity) where TEntity : AuditEntity
        {
            var entry = ChangeTracker.Entries<TEntity>().FirstOrDefault(e => e.Entity == entity);
            if (entry != null)
            {
                entry.State = EntityState.Modified;
                entity.IsDeleted = true;
                entity.SetModificationDate();
            }
        }

        private void SeedRoles(ModelBuilder builder)
        {
            builder.Entity<IdentityRole>()
                .HasData(
                    new IdentityRole() { Id = "a4b8f9c2-9a0e-4f24-a678-b24530ea89d1", Name = "Cliente", NormalizedName = "CLIENTE", ConcurrencyStamp = "1" },
                    new IdentityRole() { Id = "cf365c82-eaff-4dd5-9eae-e77a9aa39f3b", Name = "Barbero", NormalizedName = "BARBERO", ConcurrencyStamp = "2" },
                    new IdentityRole() { Id = "81e949b6-4e5c-4a56-9f48-ffc9cb5a5e52", Name = "Admin", NormalizedName = "ADMIN", ConcurrencyStamp = "3" }
                );
        }
    }
}
