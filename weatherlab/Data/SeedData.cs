using weatherlab.Models;

namespace weatherlab.Data
{
    // Класс для начального заполнения базы данных тестовыми книгами.
    public static class SeedData
    {
        // Метод проверяет, есть ли уже книги в базе, и если нет — добавляет три штуки.
        public static async Task InitializeAsync(AppDbContext context)
        {
            // Если хоть одна книга есть, пропускаем заполнение.
            if (context.Books.Any())
                return;

            // Создаём массив книг для вставки.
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
                }
            };

            // AddRangeAsync добавляет все книги за раз, что быстрее.
            await context.Books.AddRangeAsync(books);
            // Сохраняем изменения в базе.
            await context.SaveChangesAsync();
        }
    }
}