using Persistence;
using Microsoft.EntityFrameworkCore;
using Application.Activities.Queries;
using Application.Core;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddCors();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<GetActivitityList.Handler>());
builder.Services.AddAutoMapper(cfg => cfg.LicenseKey = "eyJhbGciOiJSUzI1NiIsImtpZCI6Ikx1Y2t5UGVubnlTb2Z0d2FyZUxpY2Vuc2VLZXkvYmJiMTNhY2I1OTkwNGQ4OWI0Y2IxYzg1ZjA4OGNjZjkiLCJ0eXAiOiJKV1QifQ.eyJpc3MiOiJodHRwczovL2x1Y2t5cGVubnlzb2Z0d2FyZS5jb20iLCJhdWQiOiJMdWNreVBlbm55U29mdHdhcmUiLCJleHAiOiIxNzk5NTM5MjAwIiwiaWF0IjoiMTc2ODA1MTY1NiIsImFjY291bnRfaWQiOiIwMTliYTgxNmViMjI3N2RlOGNmMjk3YTVhNzFhNTBkYSIsImN1c3RvbWVyX2lkIjoiY3RtXzAxa2VtMWVqNWt3OTJraHN2c2hrbndld212Iiwic3ViX2lkIjoiLSIsImVkaXRpb24iOiIwIiwidHlwZSI6IjIifQ.eDLOmpRihBJZXv0fXsvw_E8w4Km30tVKLJ88HcSeJIZ17jMQMS82vgCYH-JExSL2A6g6FF36SzF3aE1OrvCOv2zt8PKCxcG1yrMojRrhkxFW6sMNXpR7z-8xUJlCvDJdPveWfxzMN-GG5jOAQVHNBneI5db_2v0Pg-XNrTS_6oxAhuwi0RmNf1QQtVV8HUPavEUzswyEy6AD6mBNU9JAnYE3aCiVt0-OenopbgSyzWWR3FVztoXzzYnHkoJLoiaDpJgmZGwP6IV8fl88czpm0HQORXqt9V_5thnq-3rdXn67OCa7nSgRY-yBIps7yeSmaZl3LweVMPeJ_GhF2XBkqA", typeof(MappingProfiles).Assembly);

var app = builder.Build();

app.UseCors(options => options.AllowAnyHeader()
    .AllowAnyMethod()
    .WithOrigins("http://localhost:3000", "https://localhost:3000"));
app.MapControllers();

using var scope = app.Services.CreateScope();
var services = scope.ServiceProvider;

try
{
    var context = services.GetRequiredService<AppDbContext>();
    await context.Database.MigrateAsync();
    await DbInitializer.SeedData(context);
} catch (Exception ex)
{
    var logger = services.GetRequiredService<ILogger<Program>>();
    logger.LogError(ex, "An error occurred during migration");
}
app.Run();
