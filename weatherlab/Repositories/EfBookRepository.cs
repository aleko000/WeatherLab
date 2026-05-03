using Microsoft.EntityFrameworkCore;
using weatherlab.Data;
using weatherlab.Models;

namespace weatherlab.Repositories
{
    // Репозиторий, который работает с реальной базой данных через EF Core.
    // Он заменяет InMemoryBookRepository, но интерфейс тот же IBookRepository.
    public class EfBookRepository : IBookRepository
    {
        // Контекст базы данных, через который идут все операции.
        private readonly AppDbContext _context;

        // Конструктор принимает контекст через внедрение зависимостей.
        public EfBookRepository(AppDbContext context)
        {
            _context = context;
        }

        // Получить все книги из таблицы.
        public IEnumerable<Book> GetAll()
        {
            // ToList выполняет запрос SELECT * FROM Books и возвращает копии объектов.
            return _context.Books.ToList();
        }

        // Найти книгу по идентификатору.
        public Book? GetById(int id)
        {
            // Find ищет по первичному ключу, может вернуть null.
            return _context.Books.Find(id);
        }

        // Добавить новую книгу.
        public void Add(Book book)
        {
            // Add добавляет объект в отслеживание.
            _context.Books.Add(book);
            // SaveChanges генерирует INSERT и применяет его к базе.
            _context.SaveChanges();
        }

        // Обновить существующую книгу.
        public void Update(Book book)
        {
            // Update помечает объект как изменённый, SaveChanges генерирует UPDATE.
            _context.Books.Update(book);
            _context.SaveChanges();
        }

        // Удалить книгу.
        public void Delete(int id)
        {
            var book = GetById(id);
            if (book != null)
            {
                _context.Books.Remove(book);
                _context.SaveChanges();
            }
        }
    }
}