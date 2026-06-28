using Bogus;

public static class UserSeeder
{
    public static List<User> Generate(int count)
    {
        var faker = new Faker<User>()
            .RuleFor(x => x.FirstName, f => f.Name.FirstName())
            .RuleFor(x => x.LastName, f => f.Name.LastName())
            .RuleFor(x => x.Email, f => $"{Guid.NewGuid():N}@example.com");
        return faker.Generate(count);
    }
}
