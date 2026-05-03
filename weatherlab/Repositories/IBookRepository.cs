using System.Collections.Generic;
using weatherlab.Models;  // Ссылка на модели из нашего проекта

namespace weatherlab.Repositories
{
    /// <summary>
    /// Интерфейс репозитория – абстракция над источником данных (паттерн Repository, раздел 1.3).
    /// Определяет контракт для работы с книгами.
    /// </summary>
    public interface IBookRepository
    {
        IEnumerable<Book> GetAll();
        Book? GetById(int id);
        void Add(Book book);
        void Update(Book book);
        void Delete(int id);
    }
}