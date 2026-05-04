using System.Collections.Generic;
using weatherlab.Models;

namespace weatherlab.Repositories
{
    public interface IBookRepository
    {
        // Старые методы из лабораторных 2 и 3
        IEnumerable<Book> GetAll();
        Book? GetById(int id);
        void Add(Book book);
        void Update(Book book);
        void Delete(int id);

        IEnumerable<Book> GetByCategory(string category);
        IEnumerable<Book> GetInStock();

        // Новые LINQ-методы
        // Фильтрация по диапазону лет
        IEnumerable<Book> GetBooksByYearRange(int startYear, int endYear);

        // Топ N самых новых книг
        IEnumerable<Book> GetTopNewBooks(int count);

        // Поиск по тексту в названии, авторе и жанре
        IEnumerable<Book> SearchBooks(string searchTerm);

        // Статистика – общее количество книг
        int GetTotalCount();

        // Среднее количество страниц
        double GetAveragePages();

        // Диапазон страниц мин и макс
        int GetMinPages();
        int GetMaxPages();

        // Количество доступных книг
        int GetAvailableCount();

        // Группировка по жанру возвращает группы
        IEnumerable<IGrouping<string, Book>> GetBooksGroupedByGenre();

        // Пагинация
        IEnumerable<Book> GetBooksWithPagination(int page, int pageSize);
        int GetTotalPages(int pageSize);

        // Асинхронные версии некоторых методов
        Task<IEnumerable<Book>> GetAllAsync();
        Task<Book?> GetByIdAsync(int id);
        Task<IEnumerable<Book>> GetBooksByYearRangeAsync(int startYear, int endYear);
        Task<double> GetAveragePagesAsync();
        Task<int> GetTotalCountAsync();
    }
}