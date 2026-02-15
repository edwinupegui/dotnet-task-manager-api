namespace TaskManagement.Api.Data;

using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{

  public DbSet<User> Users => Set<User>();
  public DbSet<TaskItem> TaskItems => Set<TaskItem>();
  public AppDbContext(DbContextOptions<AppDbContext> options)
      : base(options)
  {
  }

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<User>(entity =>
    {
      entity.ToTable("Users");
      entity.HasKey(u => u.Id);
      entity.Property(u => u.Name).IsRequired().HasMaxLength(100);
      entity.Property(u => u.Email).IsRequired().HasMaxLength(200);
    });

    modelBuilder.Entity<TaskItem>(entity =>
    {
      entity.ToTable("TaskItems");
      entity.HasKey(t => t.Id);
      entity.Property(t => t.Title).IsRequired().HasMaxLength(200);
      entity.Property(t => t.IsCompleted).IsRequired();
      entity.HasOne(t => t.User)
            .WithMany(u => u.TaskItems)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    });
  }
}
