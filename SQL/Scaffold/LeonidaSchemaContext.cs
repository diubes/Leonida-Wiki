using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace SchemaDemo.Scaffold;

public partial class LeonidaSchemaContext : DbContext
{
    public LeonidaSchemaContext(DbContextOptions<LeonidaSchemaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Article> Articles { get; set; }

    public virtual DbSet<Line> Lines { get; set; }

    public virtual DbSet<Member> Members { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ProductCategory> ProductCategories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Line>(entity =>
        {
            entity.HasIndex(e => e.OrderId, "IX_Lines_OrderId");

            entity.HasIndex(e => e.ProductId, "IX_Lines_ProductId");

            entity.HasOne(d => d.Order).WithMany(p => p.Lines).HasForeignKey(d => d.OrderId);

            entity.HasOne(d => d.Product).WithMany(p => p.Lines)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Member>(entity =>
        {
            entity.HasIndex(e => e.Email, "IX_Members_Email").IsUnique();

            entity.HasIndex(e => e.IsAdmin, "IX_SingleOwner").IsUnique();
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasIndex(e => e.MemberId, "IX_Orders_MemberId");

            entity.HasOne(d => d.Member).WithMany(p => p.Orders)
                .HasForeignKey(d => d.MemberId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ProductCategory>(entity =>
        {
            entity.HasIndex(e => e.ProductId, "IX_ProductCategories_ProductId").IsUnique();

            entity.HasOne(d => d.Product).WithOne(p => p.ProductCategory).HasForeignKey<ProductCategory>(d => d.ProductId);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
