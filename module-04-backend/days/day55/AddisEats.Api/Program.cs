using AddisEats.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// ---- 1. Register services
builder.Services.AddScoped<IRestaurantService, RestaurantService>();

builder.Services.AddCors(options =>
    options.AddPolicy("frontend", policy =>
        policy.WithOrigins("http://localhost:5173") // Vite / Module 3 React frontend
            .AllowAnyHeader()
            .AllowAnyMethod()));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ---- 2. Build the middleware pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("frontend"); // Must run before MapControllers
app.UseAuthorization();
app.MapControllers();

app.Run();