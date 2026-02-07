var builder = WebApplication.CreateBuilder(args);

//Set up services
builder.Services.AddControllersWithViews(); //MVC

var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    // Set default route to Home controller and Index action
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
