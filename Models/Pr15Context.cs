using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace pract_15.Models;

public partial class Pr15Context : DbContext
{
    public Pr15Context()
    {
    }

    public Pr15Context(DbContextOptions<Pr15Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Brand> Brands { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProductTag> ProductTags { get; set; }

    public virtual DbSet<Tag> Tags { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(
                "Server=(localdb)\\MSSQLLocalDB;Database=pr15;Trusted_Connection=True;TrustServerCertificate=True;",
                options =>
                {
                    options.CommandTimeout(300);
                    options.EnableRetryOnFailure(); 
                })
                .EnableSensitiveDataLogging()
                .EnableDetailedErrors();
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Brand>().ToTable("brands$", t => t.ExcludeFromMigrations());
        modelBuilder.Entity<Category>().ToTable("categories$", t => t.ExcludeFromMigrations());
        modelBuilder.Entity<Product>().ToTable("products$", t => t.ExcludeFromMigrations());
        modelBuilder.Entity<Tag>().ToTable("tags$", t => t.ExcludeFromMigrations());
        modelBuilder.Entity<ProductTag>().ToTable("product_tags$", t => t.ExcludeFromMigrations());

        modelBuilder.Entity<Brand>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BrandId).HasColumnName("brand_id");
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.CreatedAt)
                .HasColumnName("created_at");
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.Price).HasColumnName("price");
            entity.Property(e => e.Rating).HasColumnName("rating");
            entity.Property(e => e.Stock).HasColumnName("stock");

            entity.HasOne(d => d.Brand)
                .WithMany(p => p.Products)
                .HasForeignKey(d => d.BrandId)
                .HasConstraintName("FK_products$_brands$");

            entity.HasOne(d => d.Category)
                .WithMany(p => p.Products)
                .HasForeignKey(d => d.CategoryId)
                .HasConstraintName("FK_products$_categories$");
        });

        modelBuilder.Entity<ProductTag>(entity =>
        {
            entity.ToTable("product_tags$");

            entity.HasKey(e => new { e.ProductId, e.TagId });

            entity.Property(e => e.ProductId)
                .HasColumnName("product_id");

            entity.Property(e => e.TagId)
                .HasColumnName("tag_id");  

            entity.HasOne(d => d.Product)
                .WithMany()
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_product_tags$_products$");

            entity.HasOne(d => d.Tag)
                .WithMany()
                .HasForeignKey(d => d.TagId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_product_tags$_tags$");
        });

        modelBuilder.Entity<Tag>(entity =>
        {
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
        });

        OnModelCreatingPartial(modelBuilder);
    }
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
