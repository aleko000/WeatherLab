using Microsoft.AspNetCore.Mvc;

namespace WeatherLab.Controllers
{
    // Атрибутная маршрутизация: все методы начинаются с /weather
    [Route("weather")]
    public class WeatherController : Controller
    {
        // GET: /weather/forecast
        [Route("forecast")]
        public IActionResult Forecast()
        {
            // Использование ViewData для заголовка
            ViewData["Title"] = "Прогноз погоды на неделю";

            // Формируем демо-прогноз: 7 дней от сегодня
            var forecast = new List<dynamic>();
            string[] conditions = { "Солнечно", "Облачно", "Дождь", "Гроза", "Снег", "Туман", "Ясно" };
            var rnd = new Random();
            for (int i = 0; i < 7; i++)
            {
                forecast.Add(new
                {
                    Date = DateTime.Now.AddDays(i).ToString("dd.MM.yyyy (dddd)"),
                    Temp = rnd.Next(-5, 35),
                    Condition = conditions[i % conditions.Length]
                });
            }

            // Передаём прогноз через ViewBag
            ViewBag.Forecast = forecast;
            ViewBag.WeekStart = DateTime.Now.ToString("D");

            return View();
        }

        // GET: /weather/today
        [Route("today")]
        public IActionResult Today()
        {
            ViewData["Title"] = "Погода сегодня";

            // Демо-данные для сегодня
            var rnd = new Random();
            int temp = rnd.Next(-10, 38);
            string condition = temp > 25 ? "Солнечно и жарко" : (temp > 10 ? "Облачно" : "Прохладно");

            // ViewData для даты и температуры
            ViewData["Date"] = DateTime.Now.ToString("dd MMMM yyyy");
            ViewData["Temperature"] = temp;
            ViewData["Condition"] = condition;

            return View();
        }

        // GET: /weather/city?cityName=...
        [Route("city")]
        public IActionResult City(string cityName)
        {
            ViewData["Title"] = "Погода в городе";

            // Проверка параметра – обработка ошибки
            if (string.IsNullOrWhiteSpace(cityName))
            {
                ViewBag.ErrorMessage = "Вы не указали название города. Пожалуйста, используйте параметр cityName.";
                ViewBag.City = "неизвестный город";
                return View();
            }

            // Демо-данные для города (в реальности можно было бы запрашивать API)
            ViewBag.City = cityName;
            var rnd = new Random();
            int temp = rnd.Next(-20, 40);
            ViewBag.Temp = temp;
            ViewBag.Humidity = rnd.Next(30, 100);
            ViewBag.Pressure = rnd.Next(980, 1050);

            // Дополнительно используем ViewData для аналитики
            ViewData["CheckedDate"] = DateTime.Now.ToShortDateString();
            ViewData["Time"] = DateTime.Now.ToShortTimeString();

            return View();
        }
    }
}