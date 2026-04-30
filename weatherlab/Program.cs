var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// –егистраци€ репозитори€ в DI-контейнере 
// »спользуем Scoped Ц один экземпл€р на HTTP-запрос
// –егистраци€ репозитори€ в DI-контейнере (раздел 1.4)
// »спользуем AddScoped Ц один экземпл€р на HTTP-запрос
builder.Services.AddScoped<weatherlab.Repositories.IBookRepository, weatherlab.Repositories.InMemoryBookRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

//  астомный маршрут (пример дополнительной обычной маршрутизации)
app.MapControllerRoute(
    name: "weatherToday",
    pattern: "today",
    defaults: new { controller = "Weather", action = "Today" });
app.Run();
