namespace ProductService.Services;

public interface IProductService
{
    IEnumerable<string> GetProducts();
}

public class ProductServiceImpl : IProductService
{
    public IEnumerable<string> GetProducts()
    {
        return new List<string>
        {
            "Keyboard",
            "Mouse",
            "Monitor"
        };
    }
}