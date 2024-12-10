using FundHopeBLL;
using FundHopeDAL;
using FundHopeBLL.Interface;
using FundHopeDAL.Interface;

var builder = WebApplication.CreateBuilder(args);

// Get connection string from configuration

// Register services for dependency injection

// Register data access services
builder.Services.AddScoped<IUserRepository>(_ => new UserRepository());
builder.Services.AddScoped<ICampaignRepository>(_ => new CampaignRepository());
builder.Services.AddScoped<IAdminPanelRepository>(_ => new AdminPanelRepository());


// Register business logic services
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ICampaignService, CampaignService>();
builder.Services.AddScoped<IAdminPanelService, AdminPanelService>();


// Register Razor Pages and session services
builder.Services.AddRazorPages();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Session timeout
    options.Cookie.HttpOnly = true;                // Secure session cookies
    options.Cookie.IsEssential = true;             // Essential cookies
});

var app = builder.Build();

// Middleware pipeline setup
app.UseHttpsRedirection();  // Redirect HTTP to HTTPS
app.UseStaticFiles();       // Serve static files (images, JS, CSS)
app.UseRouting();           // Enable routing
app.UseSession();           // Enable session middleware
app.UseAuthorization();     // Authorization middleware

// Map Razor Pages
app.MapRazorPages();        // Map all Razor Pages to their respective routes

// Run the application
app.Run();
