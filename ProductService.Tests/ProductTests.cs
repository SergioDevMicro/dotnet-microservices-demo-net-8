using Moq;
using Xunit;
using FluentAssertions;
using ProductService.Services;

public class ProductTests
{
    [Fact]
    public void GetProducts_ReturnsProductList()
    {
        var service = new ProductServiceImpl();

        var result = service.GetProducts();

        Assert.NotNull(result);
        Assert.Contains("Keyboard", result);
    }
}