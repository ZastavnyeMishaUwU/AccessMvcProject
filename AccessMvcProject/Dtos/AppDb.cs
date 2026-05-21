using AccessMvcProject.Models;

namespace AccessMvcProject.Data;

public static class AppDb
{
    public static List<User> Users { get; } = new();

    public static List<Product> Products { get; } = new()
    {
        new Product
        {
            Id = 1,
            Name = "Laptop",
            Description = "Ноутбук для навчання та роботи",
            Price = 25000,
            Quantity = 5
        },
        new Product
        {
            Id = 2,
            Name = "Phone",
            Description = "Смартфон з хорошою камерою",
            Price = 15000,
            Quantity = 10
        },
        new Product
        {
            Id = 3,
            Name = "Headphones",
            Description = "Бездротові навушники",
            Price = 3000,
            Quantity = 15
        }
    };
}