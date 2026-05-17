var builder = WebApplication.CreateBuilder(args);

// =====================================
// MVC SERVICES
// =====================================

builder.Services.AddControllersWithViews();

// =====================================
// SESSION SERVICES
// =====================================

builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout =
        TimeSpan.FromHours(2);

    options.Cookie.HttpOnly = true;

    options.Cookie.IsEssential = true;
});

// =====================================
// HTTP CLIENT FOR API
// =====================================

builder.Services.AddHttpClient(
    "API",
    client =>
    {
        client.BaseAddress =
            new Uri(
                "https://localhost:7275/");
    });

// =====================================
// BUILD APP
// =====================================

var app = builder.Build();

// =====================================
// ERROR HANDLING
// =====================================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");

    app.UseHsts();
}

// =====================================
// HTTPS
// =====================================

app.UseHttpsRedirection();

// =====================================
// STATIC FILES
// =====================================

app.UseStaticFiles();

// =====================================
// ROUTING
// =====================================

app.UseRouting();

// =====================================
// SESSION
// =====================================

app.UseSession();

// =====================================
// AUTHORIZATION
// =====================================

app.UseAuthorization();

// =====================================
// DEFAULT ROUTE
// =====================================

app.MapControllerRoute(
    name: "default",
    pattern:
    "{controller=Home}/{action=Index}/{id?}");

// =====================================
// RUN APP
// =====================================

app.Run();