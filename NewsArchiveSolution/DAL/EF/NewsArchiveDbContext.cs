using DAL.EF.Tables;
using Microsoft.EntityFrameworkCore;

namespace DAL.EF;

public class NewsArchiveDbContext : DbContext
{
    public NewsArchiveDbContext(DbContextOptions<NewsArchiveDbContext> options)
        : base(options)
    {
    }

    public DbSet<Article> Articles { get; set; }

    public DbSet<Category> Categories { get; set; }

    public DbSet<Role> Roles { get; set; }

    public DbSet<User> Users { get; set; }

    public DbSet<Bookmark> Bookmarks { get; set; }

    public DbSet<ReadingHistory> ReadingHistory { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Roles");

            entity.HasIndex(e => e.RoleName, "UX_Roles_RoleName").IsUnique();

            entity.Property(e => e.RoleName).HasMaxLength(50);

            entity.HasData(
                new Role { Id = RoleIds.Admin, RoleName = "Admin" },
                new Role { Id = RoleIds.Reader, RoleName = "Reader" },
                new Role { Id = RoleIds.Author, RoleName = "Author" });
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK_Users");

            entity.HasIndex(e => e.Email, "UX_Users_Email").IsUnique();
            entity.HasIndex(e => e.RoleId, "IX_Users_RoleId");

            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
            entity.Property(e => e.AvatarPath).HasMaxLength(255);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");

            entity.HasOne<Role>().WithMany()
                .HasForeignKey(e => e.RoleId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Users_Roles");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("PK_Categories");

            entity.HasIndex(e => e.Name, "UX_Categories_Name").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.NameBn).HasMaxLength(100);
        });

        modelBuilder.Entity<Article>(entity =>
        {
            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Articles_StatusId", $"[StatusId] IN ({ArticleStatusIds.Draft}, {ArticleStatusIds.Published})");
                t.HasCheckConstraint("CK_Articles_LanguageCode", $"[LanguageCode] IN ('{LanguageCodes.English}', '{LanguageCodes.Bangla}')");
            });

            entity.HasKey(e => e.ArticleId).HasName("PK_Articles");

            entity.HasIndex(e => new { e.LanguageCode, e.StatusId, e.PublishDate }, "IX_Articles_LanguageCode_StatusId_PublishDate")
                .IsDescending(false, false, true);
            entity.HasIndex(e => e.CategoryId, "IX_Articles_CategoryId");
            entity.HasIndex(e => e.AuthorId, "IX_Articles_AuthorId");

            entity.Property(e => e.Title).HasMaxLength(200);
            entity.Property(e => e.Slug).HasMaxLength(200);
            entity.Property(e => e.Summary).HasMaxLength(500);
            entity.Property(e => e.PublishDate).HasColumnType("datetime");
            entity.Property(e => e.ImagePath).HasMaxLength(255);
            entity.Property(e => e.StatusId).HasDefaultValue(ArticleStatusIds.Draft);
            entity.Property(e => e.LanguageCode).HasMaxLength(5);

            entity.HasOne<Category>().WithMany()
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Articles_Categories");

            entity.HasOne<User>().WithMany()
                .HasForeignKey(e => e.AuthorId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Articles_Users");
        });

        modelBuilder.Entity<Bookmark>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.ArticleId }).HasName("PK_Bookmarks");

            entity.HasIndex(e => e.ArticleId, "IX_Bookmarks_ArticleId");
            entity.HasIndex(e => new { e.UserId, e.CreatedAt }, "IX_Bookmarks_UserId_CreatedAt").IsDescending(false, true);

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");

            entity.HasOne<User>().WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Bookmarks_Users");

            entity.HasOne(e => e.Article).WithMany()
                .HasForeignKey(e => e.ArticleId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Bookmarks_Articles");
        });

        modelBuilder.Entity<ReadingHistory>(entity =>
        {
            entity.ToTable("ReadingHistory", t => t.HasCheckConstraint("CK_ReadingHistory_ReadCount", "[ReadCount] >= 1"));

            entity.HasKey(e => new { e.UserId, e.ArticleId }).HasName("PK_ReadingHistory");

            entity.HasIndex(e => e.ArticleId, "IX_ReadingHistory_ArticleId");
            entity.HasIndex(e => new { e.UserId, e.LastReadAt }, "IX_ReadingHistory_UserId_LastReadAt").IsDescending(false, true);

            entity.Property(e => e.LastReadAt).HasColumnType("datetime");

            entity.HasOne<User>().WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_ReadingHistory_Users");

            entity.HasOne(e => e.Article).WithMany()
                .HasForeignKey(e => e.ArticleId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_ReadingHistory_Articles");
        });
    }
}
