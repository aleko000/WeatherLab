using Microsoft.EntityFrameworkCore;
using weatherlab.Data;
using weatherlab.Models;

namespace weatherlab.Repositories
{
    // Репозиторий работающий с настоящей базой через EF Core.
    // Добавлены LINQ-методы для лабораторной работы 4.
    public class EfBookRepository : IBookRepository
    {
        private readonly AppDbContext _context;

        public EfBookRepository(AppDbContext context)
        {
            _context = context;
        }

        // ---------- Базовые CRUD методы ----------
        public IEnumerable<Book> GetAll()
        {
            return _context.Books.ToList();
        }

        public Book? GetById(int id)
        {
            return _context.Books.Find(id);
        }

        public void Add(Book book)
        {
            _context.Books.Add(book);
            _context.SaveChanges();
        }

        public void Update(Book book)
        {
            _context.Books.Update(book);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var book = GetById(id);
            if (book != null)
            {
                _context.Books.Remove(book);
                _context.SaveChanges();
            }
        }

        public IEnumerable<Book> GetByCategory(string category)
        {
            return _context.Books
                .Where(b => b.Genre == category)
                .ToList();
        }

        public IEnumerable<Book> GetInStock()
        {
            return _context.Books.Where(b => b.IsAvailable).ToList();
        }

        // ---------- Новые LINQ методы ----------

        // Книги по диапазону годов
        public IEnumerable<Book> GetBooksByYearRange(int startYear, int endYear)
        {
            // Where с двумя условиями отфильтрует года
            return _context.Books
                .Where(b => b.Year >= startYear && b.Year <= endYear)
                .OrderBy(b => b.Year)
                .ToList();
        }

        // Топ N самых новых книг
        public IEnumerable<Book> GetTopNewBooks(int count)
        {
            // Сортировка по году по убыванию и Take нужного числа
            return _context.Books
                .OrderByDescending(b => b.Year)
                .Take(count)
                .ToList();
        }

        // Поиск по тексту
        public IEnumerable<Book> SearchBooks(string searchTerm)
        {
            // Ищем вхождение строки в название, автора или жанр
            return _context.Books
                .Where(b => b.Title.Contains(searchTerm)
                         || b.Author.Contains(searchTerm)
                         || b.Genre.Contains(searchTerm))
                .OrderBy(b => b.Title)
                .ToList();
        }

        // Общее количество книг в базе
        public int GetTotalCount()
        {
            // Count без условий возвращает число строк
            return _context.Books.Count();
        }

        // Среднее число страниц
        public double GetAveragePages()
        {
            // Average вычислит среднее значение Pages
            return _context.Books.Average(b => b.Pages);
        }

        // Минимальное число страниц
        public int GetMinPages()
        {
            return _context.Books.Min(b => b.Pages);
        }

        // Максимальное число страниц
        public int GetMaxPages()
        {
            return _context.Books.Max(b => b.Pages);
        }

        // Количество книг в наличии
        public int GetAvailableCount()
        {
            return _context.Books.Count(b => b.IsAvailable);
        }

        // Группировка по жанру
        public IEnumerable<IGrouping<string, Book>> GetBooksGroupedByGenre()
        {
            // GroupBy возвращает коллекцию групп
            return _context.Books
                .GroupBy(b => b.Genre)
                .OrderBy(g => g.Key)
                .ToList();
        }

        // Пагинация: получить книги для указанной страницы
        public IEnumerable<Book> GetBooksWithPagination(int page, int pageSize)
        {
            // Обязательно сортируем перед Skip и Take
            return _context.Books
                .OrderBy(b => b.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();
        }

        // Общее количество страниц при заданном размере страницы
        public int GetTotalPages(int pageSize)
        {
            int totalItems = _context.Books.Count();
            // Округление вверх
            return (int)Math.Ceiling(totalItems / (double)pageSize);
        }

        // ---------- Асинхронные версии ----------

        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            return await _context.Books.ToListAsync();
        }

        public async Task<Book?> GetByIdAsync(int id)
        {
            return await _context.Books.FindAsync(id);
        }

        public async Task<IEnumerable<Book>> GetBooksByYearRangeAsync(int startYear, int endYear)
        {
            return await _context.Books
                .Where(b => b.Year >= startYear && b.Year <= endYear)
                .OrderBy(b => b.Year)
                .ToListAsync();
        }

        public async Task<double> GetAveragePagesAsync()
        {
            return await _context.Books.AverageAsync(b => b.Pages);
        }

        public async Task<int> GetTotalCountAsync()
        {
            return await _context.Books.CountAsync();
        }
    }
}