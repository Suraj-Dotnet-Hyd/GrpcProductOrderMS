using Grpc.Core;

using ProductServiceGRPC;

namespace ProductService.Services;

public class ProductGrpcService : ProductProtoService.ProductProtoServiceBase
{
    private readonly IProductRepository _repo;

    public ProductGrpcService(IProductRepository repo)
    {
        _repo = repo;
    }

    public override Task<ProductResponse> GetProductById(GetProductRequest request, ServerCallContext context)
    {
        var p = _repo.GetById(request.Id);
        if (p == null)
        {
            // return a default or throw RPC exception
            throw new RpcException(new Status(StatusCode.NotFound, $"Product with id {request.Id} not found"));
        }

        var resp = new ProductResponse
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price
        };

        return Task.FromResult(resp);
    }

    public override Task<ProductListResponse> GetAllProducts(GetAllProductsRequest request, ServerCallContext context)
    {
        var list = new ProductListResponse();
        foreach (var p in _repo.GetAll())
        {
            list.Products.Add(new ProductResponse { Id = p.Id, Name = p.Name, Price = p.Price });
        }
        return Task.FromResult(list);
    }
}