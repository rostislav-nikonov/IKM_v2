using IKM_v2.Data;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;

/// <summary>
/// Точка входа приложения ASP.NET Core MVC
/// Настраивает сервисы, middleware и инициализирует базу данных
/// </summary>
var builder = WebApplication.CreateBuilder(args);

/// <summary>
/// Регистрация MVC сервисов (Controllers + Views)
/// </summary>
builder.Services.AddControllersWithViews();

/// <summary>
/// Настройка Entity Framework Core для работы с MariaDB/MySQL
/// </summary>
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(10, 11, 0))));

var app = builder.Build();

/// <summary>
/// Настройка обработки ошибок для production окружения
/// </summary>
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

/// <summary>
/// Настройка HTTP pipeline: HTTPS редирект, статические файлы, маршрутизация, авторизация
/// </summary>
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

/// <summary>
/// Настройка маршрутизации по умолчанию: {controller}/{action}/{id?}
/// </summary>
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

/// <summary>
/// Инициализация базы данных и заполнение тестовыми данными при первом запуске
/// </summary>
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        context.Database.EnsureCreated();
        DbInitializer.Initialize(context);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Произошла ошибка при создании базы данных");
    }
}

app.Run();
