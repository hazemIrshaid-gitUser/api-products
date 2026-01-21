using M02.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ProductRepository>();

builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();

app.Run();
