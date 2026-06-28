using Bogus;

public static class CategorySeeder
{
    public static List<Category> Generate(int count)
    {
        var faker = new Faker<Category>().RuleFor(x => x.Name, f => f.Commerce.Categories(1)[0]);

        return faker.Generate(count);
    }
}
