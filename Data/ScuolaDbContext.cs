using System;
using System.Collections.Generic;
using Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Data;

public partial class ScuolaDbContext : DbContext
{
    public ScuolaDbContext()
    {
    }

    public ScuolaDbContext(DbContextOptions<ScuolaDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Aule> Aule { get; set; }

    public virtual DbSet<Corsi> Corsi { get; set; }

    public virtual DbSet<Docenti> Docenti { get; set; }

    public virtual DbSet<DocentiCorso> DocentiCorso { get; set; }

    public virtual DbSet<Iscrizioni> Iscrizioni { get; set; }

    public virtual DbSet<Lezioni> Lezioni { get; set; }

    public virtual DbSet<Studenti> Studenti { get; set; }

    public virtual DbSet<VwCorsi> VwCorsi { get; set; }
    public virtual DbSet<VwCorsiStato> VwCorsiStato { get; set; }

    public virtual DbSet<VwStudenti> VwStudenti { get; set; }

    public virtual DbSet<VwStudentiStato> VwStudentiStato { get; set; }     
    /*
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    #warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=PC-SHIKAFAX\\SQLEXPRESS;Initial Catalog=ScuolaDB;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
    */

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Aule>(entity =>
        {
            entity.HasKey(e => e.AulaId).HasName("PK__Aule__A8529A1812B815C9");

            entity.ToTable("Aule");

            entity.Property(e => e.AulaId).HasColumnName("AulaID");
            entity.Property(e => e.NomeAula).HasMaxLength(150);
        });

        modelBuilder.Entity<Corsi>(entity =>
        {
            entity.HasKey(e => e.CorsoId).HasName("PK__Corso__9F217D0BC0E5E2B8");

            entity.ToTable("Corsi");

            entity.Property(e => e.CorsoId).HasColumnName("CorsoID");
            entity.Property(e => e.DescrizioneCorso).HasMaxLength(250);
            entity.Property(e => e.NomeCorso).HasMaxLength(250);
        });

        modelBuilder.Entity<Docenti>(entity =>
        {
            entity.HasKey(e => e.DocenteId).HasName("PK__Docenti__9CB7A9416586FBCE");

            entity.ToTable("Docenti");

            entity.HasIndex(e => e.Email, "UQ__Docenti__A9D105345A56DA12").IsUnique();

            entity.Property(e => e.DocenteId).HasColumnName("DocenteID");
            entity.Property(e => e.Cognome).HasMaxLength(50);
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.Nome).HasMaxLength(50);
            entity.Property(e => e.Specializzazione).HasMaxLength(100);
        });

        modelBuilder.Entity<DocentiCorso>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__DocentiC__3214EC27AF01C535");

            entity.ToTable("DocentiCorso");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CorsoId).HasColumnName("CorsoID");
            entity.Property(e => e.DocenteId).HasColumnName("DocenteID");

            entity.HasOne(d => d.Corso).WithMany(p => p.DocentiCorsos)
                .HasForeignKey(d => d.CorsoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DocentiCo__Corso__05D8E0BE");

            entity.HasOne(d => d.Docente).WithMany(p => p.DocentiCorsos)
                .HasForeignKey(d => d.DocenteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DocentiCo__Docen__04E4BC85");
        });

        modelBuilder.Entity<Iscrizioni>(entity =>
        {
            entity.HasKey(e => e.IscrizioneId).HasName("PK__Iscrizio__FB468DA342D0D228");

            entity.ToTable("Iscrizioni");

            entity.Property(e => e.IscrizioneId).HasColumnName("IscrizioneID");
            entity.Property(e => e.CorsoId).HasColumnName("CorsoID");
            entity.Property(e => e.StudenteId).HasColumnName("StudenteID");

            entity.HasOne(d => d.Corso).WithMany(p => p.Iscrizionis)
                .HasForeignKey(d => d.CorsoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Iscrizion__Corso__0A9D95DB");

            entity.HasOne(d => d.Studente).WithMany(p => p.Iscrizionis)
                .HasForeignKey(d => d.StudenteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Iscrizion__Stude__09A971A2");
        });

        modelBuilder.Entity<Lezioni>(entity =>
        {
            entity.HasKey(e => e.LezioneId).HasName("PK__Lezioni__5244DD09C5ACF791");

            entity.ToTable("Lezioni");

            entity.HasOne(d => d.Aula).WithMany(p => p.Lezionis)
                .HasForeignKey(d => d.AulaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Lezioni__AulaId__70DDC3D8");

            entity.HasOne(d => d.Corso).WithMany(p => p.Lezionis)
                .HasForeignKey(d => d.CorsoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Lezioni__OraFine__6FE99F9F");
        });

        modelBuilder.Entity<Studenti>(entity =>
        {
            entity.HasKey(e => e.StudenteId).HasName("PK__Studenti__EBE2AD8D2E8FCCA6");

            entity.ToTable("Studenti");

            entity.HasIndex(e => e.Telefono, "UQ__Studenti__4EC504800DF00875").IsUnique();

            entity.HasIndex(e => e.CodiceFiscale, "UQ__Studenti__86E1BBF777396D7F").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__Studenti__A9D105347780134B").IsUnique();

            entity.Property(e => e.StudenteId).HasColumnName("StudenteID");
            entity.Property(e => e.CodiceFiscale)
                .HasMaxLength(16)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Cognome).HasMaxLength(50);
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.Genere)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Nome).HasMaxLength(100);
            entity.Property(e => e.Telefono)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VwCorsi>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_Corsi");

            entity.Property(e => e.CorsoId)
                .ValueGeneratedOnAdd()
                .HasColumnName("CorsoID");
            entity.Property(e => e.Crediti).HasMaxLength(30);
            entity.Property(e => e.DecrizioneCorso)
                .HasMaxLength(250)
                .HasColumnName("Decrizione Corso");
            entity.Property(e => e.NomeDelCorso)
                .HasMaxLength(250)
                .HasColumnName("Nome del Corso");
        });

        modelBuilder.Entity<VwCorsiStato>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_Corsi_Stato");

            entity.Property(e => e.NomeCorso).HasMaxLength(250);
            entity.Property(e => e.StatoCorso)
                .HasMaxLength(14)
                .IsUnicode(false);
            entity.Property(e => e.TotaleStudenti).HasColumnName("Totale Studenti");
        });

        modelBuilder.Entity<VwStudenti>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_Studenti");

            entity.Property(e => e.CodiceFiscale)
                .HasMaxLength(16)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Cognome).HasMaxLength(50);
            entity.Property(e => e.DataDiNascita)
                .HasMaxLength(30)
                .HasColumnName("Data di Nascita");
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.Genere)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.NomeDelloStudente)
                .HasMaxLength(151)
                .HasColumnName("Nome dello Studente");
            entity.Property(e => e.StudenteId)
                .ValueGeneratedOnAdd()
                .HasColumnName("StudenteID");
            entity.Property(e => e.Telefono)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VwStudentiStato>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vw_Studenti_Stato");

            entity.Property(e => e.NomeStudente)
                .HasMaxLength(151)
                .HasColumnName("Nome Studente");
            entity.Property(e => e.Stato)
                .HasMaxLength(7)
                .IsUnicode(false);
            entity.Property(e => e.StudenteId)
                .ValueGeneratedOnAdd()
                .HasColumnName("StudenteID");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
