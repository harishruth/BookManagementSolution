using BookManagementAPI.Data;
using BookManagementAPI.Services;
using FastEndpoints;
using FastEndpoints.Swagger;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Add DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Add Custom BookService
builder.Services.AddScoped<BookService>();

// 3. Add FastEndpoints & Swagger
builder.Services.AddFastEndpoints();
builder.Services.AddSwaggerDocument();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseAuthorization();
app.UseFastEndpoints(ct =>
{
    ct.Endpoints.RoutePrefix = "api";
});
app.UseSwaggerGen();

app.Run();

// This line is for testing and EF tools, leave it here.
public partial class Program { }