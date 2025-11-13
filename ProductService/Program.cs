using Grpc.AspNetCore;
using ProductService.Services; // Add this using directive at the top of the file
using Grpc.Net.ClientFactory;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddGrpc();
builder.Services.AddScoped<IProductRepository, InMemoryProductRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.MapGrpcService<ProductGrpcService>();
app.MapGet("/", () => "Product gRPC Service is running. Use a gRPC client to talk to it.");

//app.MapGrpcService<ProductGrpcService>();
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
