using System;
using System.Collections.Generic;
using ConsoleApp1.Models;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp1.Data { 

public partial class HogwartsContext : DbContext
{
    public HogwartsContext()
    {
    }

    public HogwartsContext(DbContextOptions<HogwartsContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<HousePoint> HousePoints { get; set; }

    public virtual DbSet<MaraudersMapLog> MaraudersMapLogs { get; set; }
  

    public virtual DbSet<Subject> Subjects { get; set; }

    public virtual DbSet<VGryffindorSquad> VGryffindorSquads { get; set; }

    public virtual DbSet<Wand> Wands { get; set; }

    public virtual DbSet<Wizard> Wizards { get; set; }
        // я поміняв connection string щоб створити міграцію на іншій базі)
    public virtual DbSet<WizardWandView> WizardWandsView { get; set; } // дз
        protected override void OnConfiguring(
        DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=OLEZHE\\SQLEXPRESS;" +
                "Database=HogwartsMigrationsDB;" +
                "Trusted_Connection=True;" +
                "TrustServerCertificate=True;");
        } 
    
        protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__AuditLog__3214EC0700C1A1DA");

            entity.Property(e => e.DateTriggered)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.LogMessage).HasMaxLength(256);
        });

        modelBuilder.Entity<HousePoint>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__HousePoi__3214EC07884FADC3");

            entity.ToTable(tb => tb.HasTrigger("trg_ProtectGryffindor"));

            entity.Property(e => e.DateRecorded)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Subject).WithMany(p => p.HousePoints)
                .HasForeignKey(d => d.SubjectId)
                .HasConstraintName("FK__HousePoin__Subje__778AC167");

            entity.HasOne(d => d.Wizard).WithMany(p => p.HousePoints)
                .HasForeignKey(d => d.WizardId)
                .HasConstraintName("FK__HousePoin__Wizar__76969D2E");
        });

        modelBuilder.Entity<MaraudersMapLog>(entity =>
        {
            entity.HasKey(e => e.TrackId).HasName("PK__Marauder__7A74F8E0F7F3E9B4");

            entity.Property(e => e.Location).HasMaxLength(100);
            entity.Property(e => e.MovementTime).HasColumnType("datetime");
            entity.Property(e => e.WizardName).HasMaxLength(100);
        });

        modelBuilder.Entity<Subject>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Subjects__3214EC2778ECACA7");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Teacher).HasMaxLength(100);
        });

        modelBuilder.Entity<WizardWandView>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("vw_WizardWands");

                entity.Property(e => e.WizardName)
                    .HasColumnName("WizardName");

                entity.Property(e => e.House)
                    .HasColumnName("House");

                entity.Property(e => e.CoreMaterial)
                    .HasColumnName("CoreMaterial");
            });
        modelBuilder.Entity<VGryffindorSquad>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_GryffindorSquad");

            entity.Property(e => e.BloodStatus)
                .HasMaxLength(30)
                .HasColumnName("Blood_Status");
            entity.Property(e => e.CoreMaterial)
                .HasMaxLength(100)
                .HasColumnName("Core_Material");
            entity.Property(e => e.GryffindorStudent)
                .HasMaxLength(100)
                .HasColumnName("Gryffindor_Student");
            entity.Property(e => e.WandLength)
                .HasColumnType("decimal(4, 1)")
                .HasColumnName("Wand_Length");
        });

        modelBuilder.Entity<Wand>(entity =>
        {
            entity.HasKey(e => e.WandId).HasName("PK__Wands__BB49E3C82B61AE38");

            entity.HasIndex(e => e.WizardId, "UQ_Wands_WizardId").IsUnique();

            entity.Property(e => e.CoreMaterial).HasMaxLength(100);
            entity.Property(e => e.Length).HasColumnType("decimal(4, 1)");

            entity.HasOne(d => d.Wizard).WithOne(p => p.Wand)
                .HasForeignKey<Wand>(d => d.WizardId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Wands_Wizards");
        });

        modelBuilder.Entity<Wizard>(entity =>
        {
            entity.HasKey(e => e.WizardId).HasName("PK__Wizards__EB46AA855394CE64");

            entity.Property(e => e.BloodStatus)
                .HasMaxLength(30)
                .HasDefaultValue("Unknown", "DF_Wizards_BloodStatus");
            entity.Property(e => e.House).HasMaxLength(50);
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
}