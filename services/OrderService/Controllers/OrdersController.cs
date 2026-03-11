using Microsoft.AspNetCore.Mvc;
using OrderService.Services;

namespace OrderService.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly ProductServiceClient _productClient;

    public OrdersController(ProductServiceClient productClient)
    {
        _productClient = productClient;
    }

    [HttpGet]
    public async Task<IActionResult> GetOrders()
    {
        var products = await _productClient.GetProductsAsync();

        var order = new
        {
            OrderId = 1,
            Products = products
        };

        return Ok(order);
    }
}