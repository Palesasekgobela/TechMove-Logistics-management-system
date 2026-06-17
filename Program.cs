using GLMS.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Auth handler
builder.Services.AddTransient<AuthHandler>();

// HTTP Client for API
builder.Services.AddHttpClient("GLMSApi", client =>
{
    var apiBaseUrl =
        builder.Configuration["ApiSettings:BaseUrl"]
        ?? "http://localhost:5077/";

    client.BaseAddress = new Uri(apiBaseUrl);
})
.AddHttpMessageHandler<AuthHandler>();

// Currency service
builder.Services.AddHttpClient<CurrencyService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// ONLY keep these if you actually use authentication
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();