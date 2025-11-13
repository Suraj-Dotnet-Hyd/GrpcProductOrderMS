namespace ProductService.Services;

public record Product(int Id, string Name, double Price);

public interface IProductRepository
{
    Product? GetById(int id);
    IEnumerable<Product> GetAll();
}

public class InMemoryProductRepository : IProductRepository
{
    private readonly List<Product> _products = new()
    {
        new Product(1, "Laptop", 45000),
        new Product(2, "Mouse", 500),
        new Product(3, "Keyboard", 800)
    };

    public Product? GetById(int id) => _products.FirstOrDefault(p => p.Id == id);
    public IEnumerable<Product> GetAll() => _products;
}