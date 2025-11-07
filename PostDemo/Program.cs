using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PostDemo.Services;

// Create the web application builder - this sets up configuration, logging, etc.
var builder = WebApplication.CreateBuilder(args);

// ========== DEPENDENCY INJECTION (DI) CONTAINER SETUP ==========
// Register MVC services (Controllers + Views support)
builder.Services.AddControllersWithViews();

// Register HttpClientFactory - allows creating HttpClient instances
// This is the recommended way to use HttpClient (avoids socket exhaustion)
builder.Services.AddHttpClient();

// Register our PostService as a Singleton
// Singleton = one instance for the entire application lifetime
// This is important so our in-memory _localPosts list persists across requests
// Without singleton, each request would get a new instance with an empty list
builder.Services.AddSingleton<IPostService, PostService>();

// Build the application with all registered services
var app = builder.Build();

// ========== MIDDLEWARE PIPELINE CONFIGURATION ==========
// Middleware executes in order for each HTTP request

// Use friendly error pages in production
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

// Enable serving static files (CSS, JS, images) from wwwroot folder
app.UseStaticFiles();

// Enable routing - matches incoming requests to controller actions
app.UseRouting();

// Define the default route pattern for MVC
// Pattern: {controller=Posts}/{action=Index}/{id?}
// Examples:
//   "/" -> PostsController.Index()
//   "/Posts" -> PostsController.Index()
//   "/Posts/Create" -> PostsController.Create()
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Posts}/{action=Index}/{id?}");

// Start the web server and listen for requests
app.Run();
