using CrimePatrol.API.Data;
using CrimePatrol.API.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ======================================
// DATABASE CONNECTION
// ======================================

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString(
            "DefaultConnection")));

// ======================================
// ADD CONTROLLERS
// ======================================

builder.Services.AddControllers();

// ======================================
// SWAGGER
// ======================================

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

// ======================================
// EMAIL SERVICE
// ======================================

builder.Services.AddScoped<EmailService>();

// ======================================
// Blob SERVICE
// ======================================
builder.Services.AddScoped<AzureBlobService>();

// ======================================
// CORS
// ======================================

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

// ======================================
// MIDDLEWARE
// ======================================

app.UseSwagger();

app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();