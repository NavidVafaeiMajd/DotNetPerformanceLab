using Bogus;

public static class ProductSeeder
{
    public static List<Product> Generate(int count, List<Category> categories)
    {
        var faker = new Faker<Product>()
            .RuleFor(x => x.Name, f => f.Commerce.ProductName())
            .RuleFor(x => x.Description, f => f.Commerce.ProductDescription())
            .RuleFor(x => x.Price, f => f.Random.Decimal(10, 5000))
            .RuleFor(x => x.Stock, f => f.Random.Int(0, 1000))
            .RuleFor(x => x.CategoryId, f => f.PickRandom(categories).Id);

        return faker.Generate(count);
    }
}
