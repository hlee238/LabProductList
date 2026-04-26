public interface IProductRepository {
    Task<IEnumerable<Product>> GetAllProductsAsync();
}

// Implementation uses a static list or DB, but the API doesn't care!
public class ProductRepository : IProductRepository {
    private static readonly List<Product> _products = new() {
        new Product { Id = 1, Name = "Laptop", Price = 999.99, Stock = 10 },
        new Product { Id = 2, Name = "Smartphone", Price = 499.99, Stock = 20 },
        new Product { Id = 3, Name = "Headphones", Price = 199.99, Stock = 15 }
    };

    public Task<IEnumerable<Product>> GetAllProductsAsync() {
        return Task.FromResult(_products.AsEnumerable());
    }
}