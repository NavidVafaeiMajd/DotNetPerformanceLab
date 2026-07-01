using Microsoft.EntityFrameworkCore;

public class PerformanceDotNetContext : DbContext
{
    public PerformanceDotNetContext(DbContextOptions<PerformanceDotNetContext> options)
        : base(options) { }

    public DbSet<User> Users => Set<User>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Order> Orders => Set<Order>();

    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Order>().HasIndex(o => o.UserId);

        modelBuilder.Entity<User>().HasIndex(u => u.Id);
    }
}
