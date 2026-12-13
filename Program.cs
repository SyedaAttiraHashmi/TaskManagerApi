using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using TaskManagerApi.Data;
using TaskManagerApi.Middleware;
using TaskManagerApi.Services;

var builder = WebApplication.CreateBuilder(args);

// ---------- 1. Register services (Dependency Injection) ----------
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Built-in OpenAPI document generator (.NET 9+): serves /openapi/v1.json
builder.Services.AddOpenApi();

// DbContext is registered as Scoped (one per HTTP request)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Our business service: Scoped, because it uses the scoped DbContext
builder.Services.AddScoped<ITaskService, TaskService>();

var app = builder.Build();

// ---------- 2. Middleware pipeline (order matters) ----------
app.UseMiddleware<ExceptionHandlingMiddleware>();   // first: catches errors from everything below
app.UseMiddleware<RequestTimingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();                                // the OpenAPI JSON document
    app.UseSwaggerUI(o =>                            // the Swagger UI page at /swagger
        o.SwaggerEndpoint("/openapi/v1.json", "Task Manager API v1"));
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
