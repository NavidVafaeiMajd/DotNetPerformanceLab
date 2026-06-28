using Bogus;

public static class OrderItemSeeder
{
    public static List<OrderItem> Generate(int count, List<Order> orders, List<Product> products)
    {
        var faker = new Faker<OrderItem>()
            .RuleFor(x => x.OrderId, f => f.PickRandom(orders).Id)
            .RuleFor(x => x.ProductId, f => f.PickRandom(products).Id)
            .RuleFor(x => x.Quantity, f => f.Random.Int(1, 10))
            .RuleFor(x => x.UnitPrice, f => f.Random.Decimal(10, 5000));

        return faker.Generate(count);
    }
}
