using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace demo26.Models;

public partial class Demo26Context : DbContext
{
    public Demo26Context()
    {
    }

    public Demo26Context(DbContextOptions<Demo26Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Apartment> Apartments { get; set; }

    public virtual DbSet<House> Houses { get; set; }

    public virtual DbSet<ResidentialComplex> ResidentialComplexes { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=.;Database=demo26;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Apartment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_APARTMENTS");

            entity.ToTable("Apartment");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.HouseId).HasColumnName("HouseID");
            entity.Property(e => e.Number)
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.HasOne(d => d.House).WithMany(p => p.Apartments)
                .HasForeignKey(d => d.HouseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("apartments_fk0");
        });

        modelBuilder.Entity<House>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_HOUSES");

            entity.ToTable("House");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Number)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ResidentialComplexId).HasColumnName("ResidentialComplexID");
            entity.Property(e => e.Street)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasOne(d => d.ResidentialComplex).WithMany(p => p.Houses)
                .HasForeignKey(d => d.ResidentialComplexId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("houses_fk0");
        });

        modelBuilder.Entity<ResidentialComplex>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_RESIDENTIAL_COMPLEXES");

            entity.ToTable("ResidentialComplex");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.City)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(15)
                .IsUnicode(false);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_USERS_SIMPLE");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Password)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Role)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("user");
            entity.Property(e => e.Username)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
