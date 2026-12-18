using CapNotesApp.Data;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<NotesData>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Login";
    });

var app = builder.Build();

var logDirectory = Path.Combine(app.Environment.ContentRootPath, "Logs");
var logFile = Path.Combine(logDirectory, "requests.log");

app.Use(async (context, next) =>
{
    await next();
    try
    {
        Directory.CreateDirectory(logDirectory);
        await File.AppendAllTextAsync(logFile, "[" + DateTime.UtcNow + "] (" + context.Request.Method + "): " + context.Request.Path + " -> " + context.Response.StatusCode);
    } catch (IOException ex)
    {
        Console.WriteLine("Failed to log a reqeust: " + ex.Message);
    }
});

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
