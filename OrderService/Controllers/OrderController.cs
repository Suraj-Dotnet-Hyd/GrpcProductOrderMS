//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace OrderService.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class OrderController : ControllerBase
//    {
//    }
//}


using Microsoft.AspNetCore.Mvc;
using ProductServiceGRPC;

namespace OrderService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    private readonly ProductProtoService.ProductProtoServiceClient _productClient;

    public OrderController(ProductProtoService.ProductProtoServiceClient productClient)
    {
        _productClient = productClient;
    }

    [HttpGet("product/{id}")]
    public async Task<IActionResult> GetProduct(int id)
    {
        try
        {
            var resp = await _productClient.GetProductByIdAsync(new GetProductRequest { Id = id });
            return Ok(resp);
        }
        catch (Grpc.Core.RpcException ex) when (ex.StatusCode == Grpc.Core.StatusCode.NotFound)
        {
            return NotFound(new { message = ex.Status.Detail });
        }
    }

    [HttpGet("products")]
    public async Task<IActionResult> GetAll()
    {
        var resp = await _productClient.GetAllProductsAsync(new GetAllProductsRequest());
        return Ok(resp.Products);
    }
}
