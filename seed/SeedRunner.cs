using Microsoft.EntityFrameworkCore;
public class DataSeeder
{
    private readonly PerformanceDotNetContext _db;

    public DataSeeder(PerformanceDotNetContext db)
    {
        _db = db;
    }

    public async Task SeedAsync()
    {
        var shouldSeedCategories = !await _db.Categories.AnyAsync();
        var shouldSeedUsers = !await _db.Users.AnyAsync();
        var shouldSeedProducts = !await _db.Products.AnyAsync();
        var shouldSeedOrders = !await _db.Orders.AnyAsync();
        var shouldSeedOrderItems = !await _db.OrderItems.AnyAsync();

        if (
            !shouldSeedCategories
            && !shouldSeedUsers
            && !shouldSeedProducts
            && !shouldSeedOrders
            && !shouldSeedOrderItems
        )
        {
            Console.WriteLine("Database already seeded, skipping.");
            return;
        }

        if (shouldSeedCategories)
        {
            Console.WriteLine("Seeding Categories...");
            var categories = CategorySeeder.Generate(100);
            await InsertInBatches(categories);
        }

        var allCategories = await _db.Categories.ToListAsync();

        if (shouldSeedUsers)
        {
            Console.WriteLine("Seeding Users...");
            var users = UserSeeder.Generate(50_000);
            await InsertInBatches(users);
        }

        if (shouldSeedProducts)
        {
            Console.WriteLine("Seeding Products...");
            var products = ProductSeeder.Generate(100_000, allCategories);
            await InsertInBatches(products);
        }

        var allUsers = await _db.Users.ToListAsync();
        var allProducts = await _db.Products.ToListAsync();

        if (shouldSeedOrders)
        {
            Console.WriteLine("Seeding Orders...");
            var orders = OrderSeeder.Generate(200_000, allUsers);
            await InsertInBatches(orders);
        }

        var allOrders = await _db.Orders.ToListAsync();

        if (shouldSeedOrderItems)
        {
            Console.WriteLine("Seeding OrderItems...");
            var orderItems = OrderItemSeeder.Generate(500_000, allOrders, allProducts);
            await InsertInBatches(orderItems);
        }

        Console.WriteLine("Seeding Completed");
    }

    private async Task InsertInBatches<T>(IEnumerable<T> entities, int batchSize = 5000)
        where T : class
    {
        foreach (var batch in entities.Chunk(batchSize))
        {
            _db.Set<T>().AddRange(batch);

            await _db.SaveChangesAsync();

            _db.ChangeTracker.Clear();
        }
    }
}
