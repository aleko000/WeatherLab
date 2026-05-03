using Microsoft.EntityFrameworkCore;
using weatherlab.Data;
using weatherlab.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Добавляем поддержку контроллеров с представлениями
builder.Services.AddControllersWithViews();

// ----- РЕГИСТРАЦИЯ КОНТЕКСТА БАЗЫ ДАННЫХ -----
// AddDbContext говорит DI-контейнеру создать пул соединений к базе.
// options.UseSqlServer берёт строку подключения из appsettings.json.
// LogTo выводит SQL-запросы в консоль для отладки.
// EnableSensitiveDataLogging показывает значения параметров (только для разработки!).
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
           .LogTo(Console.WriteLine, LogLevel.Information)
           .EnableSensitiveDataLogging()
);

// ----- РЕГИСТРАЦИЯ РЕПОЗИТОРИЯ -----
// Пока оставляем InMemory, скоро заменим на EF.
// builder.Services.AddScoped<IBookRepository, InMemoryBookRepository>();
// Но мы уже сразу заменим на EfBookRepository, который создадим далее.
// Поэтому раскомментируем следующую строку после создания класса.
// А пока можно оставить InMemory, чтобы не сломать сборку.
// (Я покажу ниже, как переключиться позже.)
// -------------------------------------------------
// Временно оставим так:
builder.Services.AddScoped<IBookRepository, EfBookRepository>();

var app = builder.Build();

// ----- Инициализация базы данных и заполнение тестовыми данными -----
// using создаёт область видимости, чтобы получить scoped-сервис (контекст)
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    // Вызовем SeedData для заполнения базы тестовыми книгами
    await SeedData.InitializeAsync(dbContext);
}

// ----- Конвейер обработки запросов (без изменений) -----
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();