using BookmarkApi.Data;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);


builder.Services.AddHealthChecks();
/// <summary>
/// Register controllers and Swagger.
/// </summary>
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Bookmark API", Version = "v1" });
});



/// <summary>
/// Configure EF Core with SQL Server using the DefaultConnection.
/// </summary>
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
    sql =>
        {
            sql.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(10),
                errorNumbersToAdd: null
            );
            sql.CommandTimeout(30);
        }
        ));


/// <summary>
/// Allow all CORS requests (for Blazor frontend).
/// </summary>
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});


var app = builder.Build();


/// <summary>
/// Configure Swagger for development.
/// </summary>
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Bookmark API v1");
    });
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}


app.UseCors("AllowAll");

/// <summary>
/// Map controller endpoints.
/// </summary>
app.MapControllers();

app.MapHealthChecks("/health");


/// <summary>
/// Health-check endpoint.
/// </summary>
app.MapGet("/", () => "Hello from Bookmark API!");


/// <summary>
/// Ensure database is created on startup.
/// </summary>
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();
}


app.Run();

