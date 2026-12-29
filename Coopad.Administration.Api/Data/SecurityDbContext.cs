using Coopad.Administration.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Coopad.Administration.Api.Data
{
    public class SecurityDbContext : DbContext
    {
        public SecurityDbContext(
            DbContextOptions<SecurityDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();

        public DbSet<Role> Roles => Set<Role>();

        public DbSet<Permission> Permissions => Set<Permission>();

        public DbSet<UserRole> UserRoles => Set<UserRole>();

        public DbSet<RolePermission> RolePermissions => Set<RolePermission>();

        public DbSet<CashFlowProjection> CashFlowProjections => Set<CashFlowProjection>();

        public DbSet<FechasRango> FechasRango => Set<FechasRango>();
  
        public DbSet<SorteoNumero> SorteoNumeros => Set<SorteoNumero>();

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);




            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.Username)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(x => x.DisplayName)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(x => x.Email)
                    .HasMaxLength(200);

                entity.Property(x => x.IsActive)
                    .HasDefaultValue(true);

                entity.Property(x => x.CreatedAt)
                    .HasDefaultValueSql("SYSDATETIME()");

                entity.HasIndex(x => x.Username)
                    .IsUnique();
            });



            modelBuilder.Entity<Role>(entity =>
            {
                entity.ToTable("Roles");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.Name)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(x => x.Description)
                    .HasMaxLength(250);

                entity.Property(x => x.IsActive)
                    .HasDefaultValue(true);

                entity.Property(x => x.IsDefault)
                    .HasDefaultValue(false);

                entity.HasIndex(x => x.Name)
                    .IsUnique();

                entity.HasIndex(x => x.IsDefault)
                    .HasFilter("[IsDefault] = 1")
                    .IsUnique();
            });




            modelBuilder.Entity<Permission>(entity =>
            {
                entity.ToTable("Permissions");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.Name)
                    .HasMaxLength(150)
                    .IsRequired();

                entity.Property(x => x.Description)
                    .HasMaxLength(250);

                entity.Property(x => x.IsActive)
                    .HasDefaultValue(true);

                entity.HasIndex(x => x.Name)
                    .IsUnique();
            });




            modelBuilder.Entity<UserRole>(entity =>
            {
                entity.ToTable("UserRoles");

                entity.HasKey(x => new
                {
                    x.UserId,
                    x.RoleId
                });

                entity.HasOne(x => x.User)
                    .WithMany(x => x.UserRoles)
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(x => x.Role)
                    .WithMany(x => x.UserRoles)
                    .HasForeignKey(x => x.RoleId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(x => x.RoleId);
            });



            modelBuilder.Entity<RolePermission>(entity =>
            {
                entity.ToTable("RolePermissions");

                entity.HasKey(x => new
                {
                    x.RoleId,
                    x.PermissionId
                });

                entity.HasOne(x => x.Role)
                    .WithMany(x => x.RolePermissions)
                    .HasForeignKey(x => x.RoleId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(x => x.Permission)
                    .WithMany(x => x.RolePermissions)
                    .HasForeignKey(x => x.PermissionId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(x => x.PermissionId);
            });


            modelBuilder.Entity<CashFlowProjection>(entity =>
            {
                entity.ToTable("CashFlowProjections");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.Id)
                    .ValueGeneratedOnAdd();

                entity.Property(x => x.Anio)
                    .IsRequired();

                entity.Property(x => x.Mes)
                    .IsRequired();


                entity.Property(x => x.Semana)
                    .IsRequired();

                entity.Property(x => x.TipoSaldo)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(x => x.Tipo)
                    .HasMaxLength(20)
                    .IsRequired();

                entity.Property(x => x.SaldoInicial)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

                entity.Property(x => x.Proyeccion)
                    .HasColumnType("decimal(18,2)")
                    .IsRequired();


                entity.Property(x => x.SaldoActual)
                    .HasColumnType("decimal(18,2)");


                entity.Property(x => x.CreatedAt)
                    .HasDefaultValueSql("SYSDATETIME()")
                    .IsRequired();

                entity.Property(x => x.UpdatedAt);
            });


            modelBuilder.Entity<FechasRango>(entity =>
            {

                entity.HasKey(x => x.Id);

                entity.Property(x => x.Id)
                    .ValueGeneratedOnAdd();

                entity.Property(x => x.Anio)
                    .IsRequired();

                entity.Property(x => x.Mes)
                    .IsRequired();


                entity.Property(x => x.Semana)
                    .IsRequired();

                entity.Property(x => x.FechaInicio)
                 .HasColumnType("date")
                 .IsRequired();

                entity.Property(x => x.FechaFin)
                    .HasColumnType("date")
                    .IsRequired();
            });




            modelBuilder.Entity<SorteoNumero>(entity =>
            {
                entity.ToTable("SorteoNumeros", "dbo");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.Numero)
                    .IsRequired();

                entity.Property(x => x.Tipo)
                    .HasColumnType("char(1)")
                    .IsRequired();

                entity.Property(x => x.Estado)
                    .HasColumnType("bit")
                    .IsRequired();

                entity.HasIndex(x => x.Numero)
                    .IsUnique();
            });




        }
    }
}