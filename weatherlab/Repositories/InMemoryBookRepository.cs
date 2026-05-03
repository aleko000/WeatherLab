using System;
using System.Collections.Generic;
using System.Linq;
using weatherlab.Models;  // Чтобы видеть класс Book

namespace weatherlab.Repositories
{
    /// <summary>
    /// Конкретная реализация репозитория, хранящая данные в оперативной памяти.
    /// Включает SeedData – начальное наполнение (требование лабораторной работы).
    /// </summary>
    public class InMemoryBookRepository : IBookRepository
    {
        private readonly List<Book> _books;
        private int _nextId = 1;

        public InMemoryBookRepository()
        {
            _books = new List<Book>();
            SeedData(); // Заполнение тестовыми данными
        }

        // Начальные тестовые данные (минимум 3 записи)
        private void SeedData()
        {
            Add(new Book
            {
                Title = "Война и мир",
                Author = "Лев Толстой",
                ISBN = "978-5-389-01234-5",
                Pages = 1225,
                Genre = "Роман",
                Year = 1869,
                IsAvailable = true
            });

            Add(new Book
            {
                Title = "Преступление и наказание",
                Author = "Фёдор Достоевский",
                ISBN = "978-5-17-089736-2",
                Pages = 672,
                Genre = "Роман",
                Year = 1866,
                IsAvailable = true
            });

            Add(new Book
            {
                Title = "Мастер и Маргарита",
                Author = "Михаил Булгаков",
                ISBN = "978-5-389-08888-7",
                Pages = 480,
                Genre = "Мистика",
                Year = 1967,
                IsAvailable = false
            });
        }

        public IEnumerable<Book> GetAll() => _books;

        public Book? GetById(int id) => _books.FirstOrDefault(b => b.Id == id);

        public void Add(Book book)
        {
            book.Id = _nextId++;
            _books.Add(book);
        }

        public void Update(Book book)
        {
            var existing = GetById(book.Id);
            if (existing != null)
            {
                existing.Title = book.Title;
                existing.Author = book.Author;
                existing.ISBN = book.ISBN;
                existing.Pages = book.Pages;
                existing.Genre = book.Genre;
                existing.Year = book.Year;
                existing.IsAvailable = book.IsAvailable;
                // CreatedDate мы не храним, поэтому не обновляем
            }
        }

        public void Delete(int id)
        {
            var book = GetById(id);
            if (book != null) _books.Remove(book);
        }
    }
}