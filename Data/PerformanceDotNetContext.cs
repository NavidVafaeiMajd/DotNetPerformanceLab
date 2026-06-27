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

        modelBuilder.Entity<User>().HasIndex(x => x.Email).IsUnique();

        modelBuilder.Entity<Product>().HasIndex(x => x.Name);

        modelBuilder.Entity<Order>().HasIndex(x => x.UserId);

        modelBuilder.Entity<OrderItem>().HasIndex(x => x.ProductId);
    }
}
