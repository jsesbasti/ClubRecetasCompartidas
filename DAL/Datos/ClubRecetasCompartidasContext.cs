using System;
using System.Collections.Generic;
using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Datos;

public partial class ClubRecetasCompartidasContext : DbContext
{
    public ClubRecetasCompartidasContext()
    {
    }

    public ClubRecetasCompartidasContext(DbContextOptions<ClubRecetasCompartidasContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Dificultad> Dificultad { get; set; }

    public virtual DbSet<Electrodomestico> Electrodomestico { get; set; }

    public virtual DbSet<Foto> Foto { get; set; }

    public virtual DbSet<Ingrediente> Ingrediente { get; set; }

    public virtual DbSet<Pais> Pais { get; set; }

    public virtual DbSet<Receta> Receta { get; set; }

    public virtual DbSet<RecetaElectrodomestico> RecetaElectrodomestico { get; set; }

    public virtual DbSet<RecetaIngrediente> RecetaIngrediente { get; set; }

    public virtual DbSet<RecetaTipoComida> RecetaTipoComida { get; set; }

    public virtual DbSet<TipoComida> TipoComida { get; set; }

    public virtual DbSet<TipoUsuario> TipoUsuario { get; set; }

    public virtual DbSet<Unidad> Unidad { get; set; }

    public virtual DbSet<Usuario> Usuario { get; set; }

    public virtual DbSet<UsuarioFavorito> UsuarioFavorito { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer(Configuracion.Cadena);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Dificultad>(entity =>
        {
            entity.HasKey(e => e.IdDificultad);

            entity.Property(e => e.Nombre)
                .HasMaxLength(10)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Electrodomestico>(entity =>
        {
            entity.HasKey(e => e.IdElectrodomestico);

            entity.HasIndex(e => e.Nombre, "Pk_Nombre_Electrodomestico").IsUnique();

            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Foto>(entity =>
        {
            entity.HasKey(e => e.IdRecetaFoto).HasName("PK_RecetaFoto");

            entity.Property(e => e.Nombre).HasMaxLength(50);

            entity.HasOne(d => d.FkRecetaNavigation).WithMany(p => p.Foto)
                .HasForeignKey(d => d.FkReceta)
                .HasConstraintName("FK_RecetaFoto_Receta");
        });

        modelBuilder.Entity<Ingrediente>(entity =>
        {
            entity.HasKey(e => e.IdIngrediente);

            entity.HasIndex(e => e.Nombre, "PK_Nombre").IsUnique();

            entity.Property(e => e.Nombre).HasMaxLength(50);
        });

        modelBuilder.Entity<Pais>(entity =>
        {
            entity.HasKey(e => e.IdPais);

            entity.HasIndex(e => e.Nombre, "PK_Nombre_Pais").IsUnique();

            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Receta>(entity =>
        {
            entity.HasKey(e => e.IdReceta);

            entity.Property(e => e.Elaboracion).HasColumnType("text");
            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("(getdate())", "DF_Receta_FechaCreacion");
            entity.Property(e => e.FkDificultad).HasDefaultValue(1);
            entity.Property(e => e.Nombre)
                .HasMaxLength(200)
                .IsUnicode(false);

            entity.HasOne(d => d.FkDificultadNavigation).WithMany(p => p.Receta)
                .HasForeignKey(d => d.FkDificultad)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Receta_Dificultad");

            entity.HasOne(d => d.FkUsuarioNavigation).WithMany(p => p.Receta)
                .HasForeignKey(d => d.FkUsuario)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Receta_Usuario");
        });

        modelBuilder.Entity<RecetaElectrodomestico>(entity =>
        {
            entity.HasKey(e => e.IdRecetaElectrodomestico);

            entity.HasOne(d => d.FkElectrodomesticoNavigation).WithMany(p => p.RecetaElectrodomestico)
                .HasForeignKey(d => d.FkElectrodomestico)
                .HasConstraintName("FK_RecetaElectrodomestico_Electrodomestico");

            entity.HasOne(d => d.FkRecetaNavigation).WithMany(p => p.RecetaElectrodomestico)
                .HasForeignKey(d => d.FkReceta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RecetaElectrodomestico_Receta");
        });

        modelBuilder.Entity<RecetaIngrediente>(entity =>
        {
            entity.HasKey(e => e.IdRecetaIngrediente);

            entity.HasOne(d => d.FkIngredienteNavigation).WithMany(p => p.RecetaIngrediente)
                .HasForeignKey(d => d.FkIngrediente)
                .HasConstraintName("FK_RecetaIngrediente_Ingrediente");

            entity.HasOne(d => d.FkRecetaNavigation).WithMany(p => p.RecetaIngrediente)
                .HasForeignKey(d => d.FkReceta)
                .HasConstraintName("FK_RecetaIngrediente_Receta");

            entity.HasOne(d => d.FkUnidadNavigation).WithMany(p => p.RecetaIngrediente)
                .HasForeignKey(d => d.FkUnidad)
                .HasConstraintName("FK_RecetaIngrediente_Unidades");
        });

        modelBuilder.Entity<RecetaTipoComida>(entity =>
        {
            entity.HasKey(e => e.IdRecetaTipoComida);

            entity.HasOne(d => d.FkRecetaNavigation).WithMany(p => p.RecetaTipoComida)
                .HasForeignKey(d => d.FkReceta)
                .HasConstraintName("FK_RecetaTipoComida_Receta");

            entity.HasOne(d => d.FkTipoComidaNavigation).WithMany(p => p.RecetaTipoComida)
                .HasForeignKey(d => d.FkTipoComida)
                .HasConstraintName("FK_RecetaTipoComida_TipoComida");
        });

        modelBuilder.Entity<TipoComida>(entity =>
        {
            entity.HasKey(e => e.IdtipoComida);

            entity.HasIndex(e => e.Nombre, "PK_Nombre_TipoComida").IsUnique();

            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsFixedLength();
        });

        modelBuilder.Entity<TipoUsuario>(entity =>
        {
            entity.HasKey(e => e.IdTipoUsuario);

            entity.HasIndex(e => e.Nombre, "PK_Nombre_TipoUsuario").IsUnique();

            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Unidad>(entity =>
        {
            entity.HasKey(e => e.IdUnidad).HasName("PK_Unidades");

            entity.HasIndex(e => e.Nombre, "PK_Unidad_Nombre").IsUnique();

            entity.Property(e => e.Nombre).HasMaxLength(50);
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario);

            entity.HasIndex(e => e.NickName, "PK_NickName_Usuario").IsUnique();

            entity.Property(e => e.Apellido)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.FkTipoUsuario).HasDefaultValue(3);
            entity.Property(e => e.NickName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .UseCollation("Modern_Spanish_CI_AI");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Password)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.FkPaisNavigation).WithMany(p => p.Usuario)
                .HasForeignKey(d => d.FkPais)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Usuario_Pais");

            entity.HasOne(d => d.FkTipoUsuarioNavigation).WithMany(p => p.Usuario)
                .HasForeignKey(d => d.FkTipoUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Usuario_TipoUsuario");
        });

        modelBuilder.Entity<UsuarioFavorito>(entity =>
        {
            entity.HasKey(e => e.IdUsuarioFavorito);

            entity.HasOne(d => d.FkRecetaNavigation).WithMany(p => p.UsuarioFavorito)
                .HasForeignKey(d => d.FkReceta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UsuarioFavorito_Receta");

            entity.HasOne(d => d.FkUsuarioNavigation).WithMany(p => p.UsuarioFavorito)
                .HasForeignKey(d => d.FkUsuario)
                .HasConstraintName("FK_UsuarioFavorito_Usuario");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
