using SmartFactory_C_.Enums;

namespace SmartFactory_C_.Models;

public class Product
{
    public int Id { get; }
    public string Name { get; }
    public ProductStatus Status { get; set; }

    public Product(int id, string name)
    {
        Id = id;
        Name = name;
        Status = ProductStatus.Created;
    }
}