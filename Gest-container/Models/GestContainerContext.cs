using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace Gest_container.Models;

public partial class GestContainerContext : DbContext
{
    public GestContainerContext()
    {
    }

    public GestContainerContext(DbContextOptions<GestContainerContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Container> Containers { get; set; }

    public virtual DbSet<Decision> Decisions { get; set; }

    public virtual DbSet<Declaration> Declarations { get; set; }

    public virtual DbSet<Inspection> Inspections { get; set; }

    public virtual DbSet<Probleme> Problemes { get; set; }

    public virtual DbSet<Travaux> Travauxes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=172.16.252.201;user=root;password=Azerty1;database=Gest-Container", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.33-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Container>(entity =>
        {
            entity.HasKey(e => e.NumContainer).HasName("PRIMARY");

            entity.ToTable("CONTAINER");

            entity.Property(e => e.NumContainer).HasColumnName("numContainer");
            entity.Property(e => e.DateAchat).HasColumnName("dateAchat");
            entity.Property(e => e.DateDerniereInsp).HasColumnName("dateDerniereInsp");
            entity.Property(e => e.TypeContainer)
                .HasMaxLength(40)
                .HasColumnName("typeContainer");
        });

        modelBuilder.Entity<Decision>(entity =>
        {
            entity.HasKey(e => new { e.NumInspection, e.NumContainer, e.CodeTravaux })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0, 0 });

            entity.ToTable("DECISION");

            entity.HasIndex(e => e.CodeTravaux, "fk_numContainer_travaux");

            entity.Property(e => e.NumInspection).HasColumnName("numInspection");
            entity.Property(e => e.NumContainer).HasColumnName("numContainer");
            entity.Property(e => e.CodeTravaux)
                .HasMaxLength(4)
                .IsFixedLength()
                .HasColumnName("codeTravaux");
            entity.Property(e => e.CommentaireDecision)
                .HasMaxLength(100)
                .HasColumnName("commentaireDecision");
            entity.Property(e => e.DateEnvoie).HasColumnName("dateEnvoie");
            entity.Property(e => e.DateRetour).HasColumnName("dateRetour");

            entity.HasOne(d => d.CodeTravauxNavigation).WithMany(p => p.Decisions)
                .HasForeignKey(d => d.CodeTravaux)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_numContainer_travaux");

            entity.HasOne(d => d.Inspection).WithMany(p => p.Decisions)
                .HasForeignKey(d => new { d.NumInspection, d.NumContainer })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_numInspection");
        });

        modelBuilder.Entity<Declaration>(entity =>
        {
            entity.HasKey(e => e.CodeDeclaration).HasName("PRIMARY");

            entity.ToTable("DECLARATION");

            entity.HasIndex(e => e.CodeProbleme, "fk_codeProbleme");

            entity.HasIndex(e => e.NumContainer, "fk_numContainer");

            entity.Property(e => e.CodeDeclaration).HasColumnName("codeDeclaration");
            entity.Property(e => e.CodeDocker)
                .HasMaxLength(4)
                .IsFixedLength()
                .HasColumnName("codeDocker");
            entity.Property(e => e.CodeProbleme).HasColumnName("codeProbleme");
            entity.Property(e => e.CommentaireDeclaration)
                .HasMaxLength(100)
                .HasColumnName("commentaireDeclaration");
            entity.Property(e => e.DateDeclaration)
                .HasDefaultValueSql("curdate()")
                .HasColumnName("dateDeclaration");
            entity.Property(e => e.NumContainer).HasColumnName("numContainer");
            entity.Property(e => e.Traite).HasColumnName("traite");
            entity.Property(e => e.Urgence).HasColumnName("urgence");

            entity.HasOne(d => d.CodeProblemeNavigation).WithMany(p => p.Declarations)
                .HasForeignKey(d => d.CodeProbleme)
                .HasConstraintName("fk_codeProbleme");

            entity.HasOne(d => d.NumContainerNavigation).WithMany(p => p.Declarations)
                .HasForeignKey(d => d.NumContainer)
                .HasConstraintName("fk_numContainer");
        });

        modelBuilder.Entity<Inspection>(entity =>
        {
            entity.HasKey(e => new { e.NumInspection, e.NumContainer })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

            entity.ToTable("INSPECTION");

            entity.HasIndex(e => e.NumContainer, "fk_numContainer_inspection");

            entity.Property(e => e.NumInspection)
                .ValueGeneratedOnAdd()
                .HasColumnName("numInspection");
            entity.Property(e => e.NumContainer).HasColumnName("numContainer");
            entity.Property(e => e.Avis)
                .HasMaxLength(50)
                .HasColumnName("avis");
            entity.Property(e => e.CommentairePostInspection)
                .HasMaxLength(100)
                .HasColumnName("commentairePostInspection");
            entity.Property(e => e.DateInspection).HasColumnName("dateInspection");
            entity.Property(e => e.LibelleEtat)
                .HasMaxLength(40)
                .HasColumnName("libelleEtat");
            entity.Property(e => e.LibelleMotif)
                .HasMaxLength(40)
                .HasColumnName("libelleMotif");

            entity.HasOne(d => d.NumContainerNavigation).WithMany(p => p.Inspections)
                .HasForeignKey(d => d.NumContainer)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_numContainer_inspection");
        });

        modelBuilder.Entity<Probleme>(entity =>
        {
            entity.HasKey(e => e.CodeProbleme).HasName("PRIMARY");

            entity.ToTable("PROBLEME");

            entity.Property(e => e.CodeProbleme).HasColumnName("codeProbleme");
            entity.Property(e => e.LibelleProbleme)
                .HasMaxLength(40)
                .HasColumnName("libelleProbleme");
        });

        modelBuilder.Entity<Travaux>(entity =>
        {
            entity.HasKey(e => e.CodeTravaux).HasName("PRIMARY");

            entity.ToTable("TRAVAUX");

            entity.HasIndex(e => e.NumContainer, "fk_inspection_container");

            entity.HasIndex(e => e.NumInspection, "fk_inspection_numInspection");

            entity.Property(e => e.CodeTravaux)
                .HasMaxLength(4)
                .IsFixedLength()
                .HasColumnName("codeTravaux");
            entity.Property(e => e.DureeImmobilisation).HasColumnName("dureeImmobilisation");
            entity.Property(e => e.LibelleTravaux)
                .HasMaxLength(30)
                .HasColumnName("libelleTravaux");
            entity.Property(e => e.NumContainer).HasColumnName("numContainer");
            entity.Property(e => e.NumInspection).HasColumnName("numInspection");

            entity.HasOne(d => d.NumContainerNavigation).WithMany(p => p.Travauxes)
                .HasForeignKey(d => d.NumContainer)
                .HasConstraintName("fk_inspection_container");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
