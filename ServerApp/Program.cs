var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMemoryCache();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {

        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();

    });

});

var app = builder.Build();

app.UseCors();

app.MapGet("/api/productlist", async (IProductRepository repo, IMemoryCache cache) =>
{
    const string Key = "products_all";
    return await cache.GetOrCreateAsync(Key, entry => {
        entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10);
        return repo.GetAllProductsAsync();
    });
});


app.Run();