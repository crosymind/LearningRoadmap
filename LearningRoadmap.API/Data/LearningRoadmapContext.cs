using System;
using System.Collections.Generic;
using LearningRoadmap.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LearningRoadmap.API.Data;

public partial class LearningRoadmapContext : DbContext
{
    public LearningRoadmapContext()
    {
    }

    public LearningRoadmapContext(DbContextOptions<LearningRoadmapContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Bookmark> Bookmarks { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<NodeEdge> NodeEdges { get; set; }

    public virtual DbSet<NodeResource> NodeResources { get; set; }

    public virtual DbSet<RefreshToken> RefreshTokens { get; set; }

    public virtual DbSet<Roadmap> Roadmaps { get; set; }

    public virtual DbSet<RoadmapNode> RoadmapNodes { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserProgress> UserProgresses { get; set; }

    public virtual DbSet<UserRoadmap> UserRoadmaps { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=localhost;Initial Catalog=LearningRoadmap;User ID=sa;Password=123456;Encrypt=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Bookmark>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bookmark__3214EC078A7C47D6");

            entity.HasIndex(e => new { e.UserId, e.ResourceId }, "UQ_Bookmarks").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");

            entity.HasOne(d => d.Resource).WithMany(p => p.Bookmarks)
                .HasForeignKey(d => d.ResourceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Bookmarks_Resources");

            entity.HasOne(d => d.User).WithMany(p => p.Bookmarks)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Bookmarks_Users");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Categori__3214EC075AAB3643");

            entity.HasIndex(e => e.Slug, "UQ__Categori__BC7B5FB60CE649E5").IsUnique();

            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.IconUrl).HasMaxLength(500);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Slug).HasMaxLength(100);
        });

        modelBuilder.Entity<NodeEdge>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__NodeEdge__3214EC07F94A1911");

            entity.Property(e => e.EdgeType)
                .HasMaxLength(20)
                .HasDefaultValue("Prerequisite");

            entity.HasOne(d => d.Roadmap).WithMany(p => p.NodeEdges)
                .HasForeignKey(d => d.RoadmapId)
                .HasConstraintName("FK_NodeEdges_Roadmaps");

            entity.HasOne(d => d.SourceNode).WithMany(p => p.NodeEdgeSourceNodes)
                .HasForeignKey(d => d.SourceNodeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_NodeEdges_Source");

            entity.HasOne(d => d.TargetNode).WithMany(p => p.NodeEdgeTargetNodes)
                .HasForeignKey(d => d.TargetNodeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_NodeEdges_Target");
        });

        modelBuilder.Entity<NodeResource>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__NodeReso__3214EC07D478B555");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.ResourceType)
                .HasMaxLength(20)
                .HasDefaultValue("Article");
            entity.Property(e => e.Title).HasMaxLength(300);
            entity.Property(e => e.Url).HasMaxLength(1000);

            entity.HasOne(d => d.Node).WithMany(p => p.NodeResources)
                .HasForeignKey(d => d.NodeId)
                .HasConstraintName("FK_NodeResources_Nodes");
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__RefreshT__3214EC075607AD69");

            entity.HasIndex(e => e.Token, "IX_RefreshTokens_Token");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.Token).HasMaxLength(500);

            entity.HasOne(d => d.User).WithMany(p => p.RefreshTokens)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_RefreshTokens_Users");
        });

        modelBuilder.Entity<Roadmap>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Roadmaps__3214EC07D7E7681A");

            entity.HasIndex(e => e.CategoryId, "IX_Roadmaps_CategoryId");

            entity.HasIndex(e => e.Slug, "IX_Roadmaps_Slug");

            entity.HasIndex(e => e.Slug, "UQ__Roadmaps__BC7B5FB6528E63AF").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.Description).HasMaxLength(2000);
            entity.Property(e => e.Slug).HasMaxLength(200);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Draft");
            entity.Property(e => e.ThumbnailUrl).HasMaxLength(500);
            entity.Property(e => e.Title).HasMaxLength(200);
            entity.Property(e => e.Type)
                .HasMaxLength(20)
                .HasDefaultValue("Role");

            entity.HasOne(d => d.Category).WithMany(p => p.Roadmaps)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Roadmaps_Categories");

            entity.HasOne(d => d.CreatedByUser).WithMany(p => p.Roadmaps)
                .HasForeignKey(d => d.CreatedByUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Roadmaps_Users");
        });

        modelBuilder.Entity<RoadmapNode>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__RoadmapN__3214EC07CEE561DB");

            entity.HasIndex(e => e.RoadmapId, "IX_RoadmapNodes_RoadmapId");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.NodeType)
                .HasMaxLength(20)
                .HasDefaultValue("Topic");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Required");
            entity.Property(e => e.Title).HasMaxLength(200);

            entity.HasOne(d => d.ParentNode).WithMany(p => p.InverseParentNode)
                .HasForeignKey(d => d.ParentNodeId)
                .HasConstraintName("FK_RoadmapNodes_Parent");

            entity.HasOne(d => d.Roadmap).WithMany(p => p.RoadmapNodes)
                .HasForeignKey(d => d.RoadmapId)
                .HasConstraintName("FK_RoadmapNodes_Roadmaps");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Roles__3214EC07741C0009");

            entity.HasIndex(e => e.Name, "UQ__Roles__737584F6B119CD99").IsUnique();

            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Users__3214EC070CBCFA3F");

            entity.HasIndex(e => e.Email, "IX_Users_Email");

            entity.HasIndex(e => e.Email, "UQ__Users__A9D105345BE84841").IsUnique();

            entity.Property(e => e.AvatarUrl).HasMaxLength(500);
            entity.Property(e => e.Bio).HasMaxLength(1000);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.PasswordHash).HasMaxLength(500);
            entity.Property(e => e.RoleId).HasDefaultValue(3);

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Users_Roles");
        });

        modelBuilder.Entity<UserProgress>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__UserProg__3214EC07515523FD");

            entity.ToTable("UserProgress");

            entity.HasIndex(e => new { e.UserId, e.NodeId }, "UQ_UserProgress").IsUnique();

            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("NotStarted");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(getutcdate())");

            entity.HasOne(d => d.Node).WithMany(p => p.UserProgresses)
                .HasForeignKey(d => d.NodeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserProgress_Nodes");

            entity.HasOne(d => d.User).WithMany(p => p.UserProgresses)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_UserProgress_Users");
        });

        modelBuilder.Entity<UserRoadmap>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__UserRoad__3214EC0792126495");

            entity.HasIndex(e => new { e.UserId, e.RoadmapId }, "UQ_UserRoadmaps").IsUnique();

            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.StartedAt).HasDefaultValueSql("(getutcdate())");

            entity.HasOne(d => d.Roadmap).WithMany(p => p.UserRoadmaps)
                .HasForeignKey(d => d.RoadmapId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserRoadmaps_Roadmaps");

            entity.HasOne(d => d.User).WithMany(p => p.UserRoadmaps)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_UserRoadmaps_Users");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
