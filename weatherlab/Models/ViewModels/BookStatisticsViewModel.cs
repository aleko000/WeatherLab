using System.Collections.Generic;

namespace weatherlab.Models.ViewModels
{
    // Эта модель для страницы статистики
    public class BookStatisticsViewModel
    {
        // Общее количество книг
        public int TotalCount { get; set; }

        // Количество доступных книг
        public int AvailableCount { get; set; }

        // Среднее количество страниц
        public double AveragePages { get; set; }

        // Минимальное число страниц
        public int MinPages { get; set; }

        // Максимальное число страниц
        public int MaxPages { get; set; }

        // Список статистики по жанрам
        public IEnumerable<GenreStatViewModel> Genres { get; set; }
    }

    // Статистика по одному жанру
    public class GenreStatViewModel
    {
        public string Genre { get; set; }
        public int Count { get; set; }
        public double AveragePages { get; set; }
    }
}