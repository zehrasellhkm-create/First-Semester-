using LabAccess.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LabAccess.Api.Data;

// DbContext — «какие таблицы видит программа».
// Строки — varchar(n) через HasMaxLength, как в db/schema.sql (Issue 9.1).
// Имена таблиц и столбцов заданы явно, чтобы совпадать с db/schema.sql (snake_case):
//   C# Id -> id, LaboratoryId -> laboratory_id, CreatedAt -> created_at,
//   CreatedByUserId -> created_by_user_id, AssigneeUserId -> assignee_user_id, PasswordHash -> password_hash
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<AccessRequest> AccessRequests => Set<AccessRequest>();
    public DbSet<Laboratory> Laboratories => Set<Laboratory>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Laboratory>(e =>
        {
            e.ToTable("laboratories");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
            e.HasIndex(x => x.Name).IsUnique();

            // Справочник лабораторий (как в db/seed.sql)
            e.HasData(
                new Laboratory { Id = 1, Name = "Лаборатория электротехники" },
                new Laboratory { Id = 2, Name = "Лаборатория микроконтроллеров" },
                new Laboratory { Id = 3, Name = "Лаборатория релейной защиты" });
        });

        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("users", t =>
                t.HasCheckConstraint("users_role_check", "role IN ('Student', 'Head', 'Engineer')"));
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Login).HasColumnName("login").HasMaxLength(50).IsRequired();
            e.Property(x => x.FullName).HasColumnName("full_name").HasMaxLength(150).IsRequired();
            e.Property(x => x.Role).HasColumnName("role").HasMaxLength(20).IsRequired();
            e.Property(x => x.PasswordHash).HasColumnName("password_hash").HasMaxLength(255).IsRequired();
            e.HasIndex(x => x.Login).IsUnique();

            // Учебные пользователи. Пароль у всех Passw0rd!, в базе только hash
            // (PasswordHasher из ASP.NET Identity), не открытый текст и не Base64.
            e.HasData(
                new User { Id = 1, Login = "student", FullName = "Студент Иванов И. И.", Role = UserRole.Student,
                    PasswordHash = "AQAAAAIAAYagAAAAEIviXvj+GqC7s/qqrmJ1SaIZo/IXELbOGpynV/zMXwID8mKn8EzVMn7tEjDMGazMMQ==" },
                new User { Id = 2, Login = "head", FullName = "Заведующий Петров П. П.", Role = UserRole.Head,
                    PasswordHash = "AQAAAAIAAYagAAAAEAYfCg81ASCiboNyW52a8MQvi2KP4Ge5vwXO3DXEhB/dC94NOZd2/BcXF1TOmEIxvA==" },
                new User { Id = 3, Login = "engineer", FullName = "Инженер Сидоров С. С.", Role = UserRole.Engineer,
                    PasswordHash = "AQAAAAIAAYagAAAAECu//Fd2lKfJo2ixuYziUW7nsaateDvUYEW+9/T12uvoLiTJ1+9GqycQOSkNRI41+g==" },
                new User { Id = 4, Login = "engineer2", FullName = "Инженер Кузнецов К. К.", Role = UserRole.Engineer,
                    PasswordHash = "AQAAAAIAAYagAAAAEJx3bB5Dq+1zEw4XHgI2XmcugXAbvExVEolGQSvpGve6T1nnUSd0VsV4MWPak/mpTQ==" });
        });

        modelBuilder.Entity<AccessRequest>(e =>
        {
            e.ToTable("access_requests", t =>
            {
                t.HasCheckConstraint("access_requests_status_check",
                    "status IN ('New', 'InProgress', 'Closed', 'Cancelled')");
                t.HasCheckConstraint("access_requests_title_check", "char_length(title) >= 5");
                t.HasCheckConstraint("access_requests_description_check", "char_length(description) >= 10");
            });
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.Number).HasColumnName("number").HasMaxLength(20).IsRequired();
            e.Property(x => x.Title).HasColumnName("title").HasMaxLength(80).IsRequired();
            e.Property(x => x.Description).HasColumnName("description").HasMaxLength(500).IsRequired();
            e.Property(x => x.LaboratoryId).HasColumnName("laboratory_id");
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(20).IsRequired();
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("timestamptz");
            e.Property(x => x.CreatedByUserId).HasColumnName("created_by_user_id");
            e.Property(x => x.AssigneeUserId).HasColumnName("assignee_user_id");

            e.HasIndex(x => x.Number).IsUnique();
            // Зачем: фильтр списка по статусу и сводка GROUP BY status
            e.HasIndex(x => x.Status).HasDatabaseName("access_requests_status_idx");
            // Зачем: JOIN с laboratories и фильтр по лаборатории
            e.HasIndex(x => x.LaboratoryId).HasDatabaseName("access_requests_laboratory_id_idx");
            // Зачем: список «назначенные мне» для инженера
            e.HasIndex(x => x.AssigneeUserId).HasDatabaseName("access_requests_assignee_user_id_idx");

            // Внешние ключи (FK). Удаления в курсе нет, поэтому Restrict.
            e.HasOne<Laboratory>().WithMany().HasForeignKey(x => x.LaboratoryId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<User>().WithMany().HasForeignKey(x => x.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<User>().WithMany().HasForeignKey(x => x.AssigneeUserId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
