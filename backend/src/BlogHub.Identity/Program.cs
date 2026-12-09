using BlogHub.Identity;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddIdentityConfiguration(builder.Configuration);
builder.Services.AddControllersWithViews();

var app = builder.Build();

if (app.Environment.IsDevelopment() &&
    app.Configuration.GetValue("Database:AutoMigrate", true))
{
    await app.Services.ApplyMigrationsAsync();
}

app.UseStaticFiles();
app.UseRouting();
app.UseCors("Frontend");
app.UseAuthentication();
app.UseIdentityServer();
app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
