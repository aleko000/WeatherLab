using Microsoft.AspNetCore.Mvc;
using weatherlab.Models;
using weatherlab.Repositories;
using weatherlab.Models.ViewModels; // модели представлений создадим позже

namespace weatherlab.Controllers
{
    public class BooksController : Controller
    {
        private readonly IBookRepository _repository;

        public BooksController(IBookRepository repository)
        {
            _repository = repository;
        }

        // ----- СТАРЫЕ МЕТОДЫ (не изменяются) -----
        public IActionResult Index()
        {
            var books = _repository.GetAll();
            return View(books);
        }

        // ... все остальные старые методы: Details, Create, Edit, Delete ...
        // Я их не копирую, чтобы не раздувать, но они у тебя есть в проекте.

        // ----- НОВЫЕ МЕТОДЫ ДЛЯ ЛАБОРАТОРНОЙ 4 -----

        // Фильтрация по диапазону годов
        public IActionResult ByYear(int startYear = 1900, int endYear = 2026)
        {
            var books = _repository.GetBooksByYearRange(startYear, endYear);
            ViewBag.StartYear = startYear;
            ViewBag.EndYear = endYear;
            ViewBag.Title = $"Книги от {startYear} до {endYear}";
            return View(books);
        }

        // Топ N самых новых книг
        public IActionResult TopNew(int count = 5)
        {
            var books = _repository.GetTopNewBooks(count);
            ViewBag.Title = $"Топ {count} самых новых книг";
            ViewBag.Count = count;
            return View(books);
        }

        // Поиск по тексту
        public IActionResult Search(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return RedirectToAction(nameof(Index));

            var books = _repository.SearchBooks(term);
            ViewBag.SearchTerm = term;
            ViewBag.Title = $"Результаты поиска: {term}";
            ViewBag.ResultCount = books.Count();
            return View(books);
        }

        // Статистика книг
        public IActionResult Statistics()
        {
            var stats = new BookStatisticsViewModel
            {
                TotalCount = _repository.GetTotalCount(),
                AvailableCount = _repository.GetAvailableCount(),
                AveragePages = _repository.GetAveragePages(),
                MinPages = _repository.GetMinPages(),
                MaxPages = _repository.GetMaxPages(),
                // Группировка по жанру с помощью LINQ на коллекции из GetAll
                Genres = _repository.GetAll()
                    .GroupBy(b => b.Genre)
                    .Select(g => new GenreStatViewModel
                    {
                        Genre = g.Key,
                        Count = g.Count(),
                        AveragePages = g.Average(b => b.Pages)
                    })
                    .OrderBy(g => g.Genre)
                    .ToList()
            };
            return View(stats);
        }

        // Группировка книг по жанру (показываем список, сгруппированный на представлении)
        public IActionResult GroupedByGenre()
        {
            var books = _repository.GetAll(); // все книги, сгруппируем в представлении
            // Альтернатива: использовать репозиторий GetBooksGroupedByGenre
            // Но для простоты сгруппируем во View через GroupBy
            return View(books);
        }

        // Пагинация
        public IActionResult Paginated(int page = 1, int pageSize = 3)
        {
            var books = _repository.GetBooksWithPagination(page, pageSize);
            var totalPages = _repository.GetTotalPages(pageSize);

            ViewBag.CurrentPage = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalPages = totalPages;
            ViewBag.HasPreviousPage = page > 1;
            ViewBag.HasNextPage = page < totalPages;

            return View(books);
        }
    }
}