using Bogus;

public static class OrderSeeder
{
    public static List<Order> Generate(int count, List<User> users)
    {
        var faker = new Faker<Order>()
            .RuleFor(x => x.UserId, f => f.PickRandom(users).Id)
            .RuleFor(x => x.Status, f => f.PickRandom<OrderStatus>())
            .RuleFor(x => x.TotalPrice, f => f.Random.Decimal(100, 50000));

        return faker.Generate(count);
    }
}
