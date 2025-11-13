using ProductServiceGRPC;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using Grpc.Net.ClientFactory;

// Add the following using directive for gRPC client factory support
//using Grpc.Net.ClientFactory;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Configure typed gRPC client (point to ProductService address)
builder.Services.AddGrpcClient<ProductProtoService.ProductProtoServiceClient>(o =>
{
    o.Address = new Uri("https://localhost:7106/"); // match ProductService port
});

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.MapGet("/", () => "OrderService: talk to /api/order endpoints which internally call Product gRPC");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
