using AddisEats.Api.Options;
using AddisEats.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// ---- 1. Register services (before Build)
builder.Services.Configure<MenuOptions>(
    builder.Configuration.GetSection("Menu"));

builder.Services.AddScoped<IMenuService, MenuService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ---- 2. Build the middleware pipeline (after Build)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();