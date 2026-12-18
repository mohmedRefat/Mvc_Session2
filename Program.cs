using GymApp.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var app = builder.Build();

app.UseStaticFiles();

app.UseMiddleware<RequestTimeMiddleware>();

app.Use(async (context, next) =>
{
    Console.WriteLine("Hello");
    await next.Invoke(context);
    Console.WriteLine("Bye Bye");
});

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id:int?}");

app.MapControllerRoute(
    name: "gym",
    pattern: "gym/{controller}/{action}");

app.Run();
