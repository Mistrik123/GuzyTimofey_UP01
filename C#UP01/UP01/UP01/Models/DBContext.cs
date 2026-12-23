using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace up01.Models;

public partial class DBContext : DbContext
{
    public DBContext()
    {
    }

    public DBContext(DbContextOptions<DBContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<PrihodTovar> PrihodTovars { get; set; }

    public virtual DbSet<Proizvodstvo> Proizvodstvos { get; set; }

    public virtual DbSet<Razmer> Razmers { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<SostavZakaz> SostavZakazs { get; set; }

    public virtual DbSet<Status> Statuses { get; set; }

    public virtual DbSet<Subcategory> Subcategories { get; set; }

    public virtual DbSet<Tovar> Tovars { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Zakaz> Zakazs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost; Database=UP01_1; Username=postgres; Password=postgres");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("category_pkey");

            entity.ToTable("category");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");
        });

        modelBuilder.Entity<PrihodTovar>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("prihod_tovar_pkey");

            entity.ToTable("prihod_tovar");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Kolichestvo).HasColumnName("kolichestvo");
            entity.Property(e => e.RazmerId).HasColumnName("razmer_id");
            entity.Property(e => e.TovarId).HasColumnName("tovar_id");

            entity.HasOne(d => d.Razmer).WithMany(p => p.PrihodTovars)
                .HasForeignKey(d => d.RazmerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_razmer");

            entity.HasOne(d => d.Tovar).WithMany(p => p.PrihodTovars)
                .HasForeignKey(d => d.TovarId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tovar");
        });

        modelBuilder.Entity<Proizvodstvo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("proizvodstvo_pkey");

            entity.ToTable("proizvodstvo");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Razmer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("razmer_pkey");

            entity.ToTable("razmer");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .IsFixedLength()
                .HasColumnName("name");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("role_pkey");

            entity.ToTable("role");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");
        });

        modelBuilder.Entity<SostavZakaz>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("sostav_zakaz_pkey");

            entity.ToTable("sostav_zakaz");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Kolichestvo).HasColumnName("kolichestvo");
            entity.Property(e => e.RazmerId).HasColumnName("razmer_id");
            entity.Property(e => e.TovarId).HasColumnName("tovar_id");
            entity.Property(e => e.ZakazId).HasColumnName("zakaz_id");

            entity.HasOne(d => d.Razmer).WithMany(p => p.SostavZakazs)
                .HasForeignKey(d => d.RazmerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_razmer");

            entity.HasOne(d => d.Tovar).WithMany(p => p.SostavZakazs)
                .HasForeignKey(d => d.TovarId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_tovar");

            entity.HasOne(d => d.Zakaz).WithMany(p => p.SostavZakazs)
                .HasForeignKey(d => d.ZakazId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_zakaz");
        });

        modelBuilder.Entity<Status>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("status_pkey");

            entity.ToTable("status");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Subcategory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_subcategory");

            entity.ToTable("subcategory");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");

            entity.HasOne(d => d.Category).WithMany(p => p.Subcategories)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_category");
        });

        modelBuilder.Entity<Tovar>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("tovar_pkey");

            entity.ToTable("tovar");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Image)
                .HasMaxLength(500)
                .HasColumnName("image");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");
            entity.Property(e => e.Opisanie)
                .HasMaxLength(500)
                .HasColumnName("opisanie");
            entity.Property(e => e.ProizvodstvoId).HasColumnName("proizvodstvo_id");
            entity.Property(e => e.Sostav)
                .HasMaxLength(500)
                .HasColumnName("sostav");
            entity.Property(e => e.Stoimost)
                .HasPrecision(10, 2)
                .HasColumnName("stoimost");
            entity.Property(e => e.SubcategoryId).HasColumnName("subcategory_id");

            entity.HasOne(d => d.Proizvodstvo).WithMany(p => p.Tovars)
                .HasForeignKey(d => d.ProizvodstvoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_proizvodstvo");

            entity.HasOne(d => d.Subcategory).WithMany(p => p.Tovars)
                .HasForeignKey(d => d.SubcategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_subcategory");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("user_pkey");

            entity.ToTable("user");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Familia)
                .HasMaxLength(150)
                .HasColumnName("familia");
            entity.Property(e => e.Imya)
                .HasMaxLength(150)
                .HasColumnName("imya");
            entity.Property(e => e.Login)
                .HasMaxLength(150)
                .HasColumnName("login");
            entity.Property(e => e.Otchestvo)
                .HasMaxLength(150)
                .HasColumnName("otchestvo");
            entity.Property(e => e.RoleId).HasColumnName("role_id");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_role");
        });

        modelBuilder.Entity<Zakaz>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("zakaz_pkey");

            entity.ToTable("zakaz");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ClientId).HasColumnName("client_id");
            entity.Property(e => e.DateAndTimeStart)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("date_and_time_start");
            entity.Property(e => e.StatusId).HasColumnName("status_id");
            entity.Property(e => e.Sum)
                .HasPrecision(10, 2)
                .HasColumnName("sum");

            entity.HasOne(d => d.Client).WithMany(p => p.Zakazs)
                .HasForeignKey(d => d.ClientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_user");

            entity.HasOne(d => d.Status).WithMany(p => p.Zakazs)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_status");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
