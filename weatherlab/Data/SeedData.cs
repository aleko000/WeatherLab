using weatherlab.Models;

namespace weatherlab.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(AppDbContext context)
        {
            // Если хоть одна книга есть — выходим
            if (context.Books.Any())
                return;

            var books = new Book[]
            {
                new Book
                {
                    Title = "Война и мир",
                    Author = "Лев Толстой",
                    ISBN = "978-5-389-01234-5",
                    Pages = 1225,
                    Genre = "Роман",
                    Year = 1869,
                    IsAvailable = true
                },
                new Book
                {
                    Title = "Преступление и наказание",
                    Author = "Фёдор Достоевский",
                    ISBN = "978-5-17-089736-2",
                    Pages = 672,
                    Genre = "Роман",
                    Year = 1866,
                    IsAvailable = true
                },
                new Book
                {
                    Title = "Мастер и Маргарита",
                    Author = "Михаил Булгаков",
                    ISBN = "978-5-389-08888-7",
                    Pages = 480,
                    Genre = "Мистика",
                    Year = 1967,
                    IsAvailable = false
                },
                new Book
                {
                    Title = "Три товарища",
                    Author = "Эрих Мария Ремарк",
                    ISBN = "978-5-17-079874-1",
                    Pages = 448,
                    Genre = "Роман",
                    Year = 1936,
                    IsAvailable = true
                },
                new Book
                {
                    Title = "Убить пересмешника",
                    Author = "Харпер Ли",
                    ISBN = "978-5-17-085908-3",
                    Pages = 384,
                    Genre = "Драма",
                    Year = 1960,
                    IsAvailable = true
                },
                new Book
                {
                    Title = "Гарри Поттер и философский камень",
                    Author = "Джоан Роулинг",
                    ISBN = "978-5-389-16351-5",
                    Pages = 320,
                    Genre = "Фэнтези",
                    Year = 1997,
                    IsAvailable = true
                },
                new Book
                {
                    Title = "Код да Винчи",
                    Author = "Дэн Браун",
                    ISBN = "978-5-17-095398-1",
                    Pages = 576,
                    Genre = "Детектив",
                    Year = 2003,
                    IsAvailable = false
                },
                new Book
                {
                    Title = "Песнь льда и пламени",
                    Author = "Джордж Мартин",
                    ISBN = "978-5-17-088492-6",
                    Pages = 864,
                    Genre = "Фэнтези",
                    Year = 1996,
                    IsAvailable = true
                },
                new Book
                {
                    Title = "Шерлок Холмс: сборник",
                    Author = "Артур Конан Дойл",
                    ISBN = "978-5-17-108258-0",
                    Pages = 640,
                    Genre = "Детектив",
                    Year = 1892,
                    IsAvailable = true
                },
                new Book
                {
                    Title = "Алхимик",
                    Author = "Пауло Коэльо",
                    ISBN = "978-5-17-082513-4",
                    Pages = 224,
                    Genre = "Приключения",
                    Year = 1988,
                    IsAvailable = true
                }
            };

            await context.Books.AddRangeAsync(books);
            await context.SaveChangesAsync();
        }
    }
}