// Здесь Fluent API дублирует атрибуты из модели Book. 


using Microsoft.EntityFrameworkCore;
using weatherlab.Models; // Подключаем нашу модель Book

namespace weatherlab.Data
{
    // Это главный класс для работы с базой данных.
    // Он наследуется от DbContext, который даёт EF Core.
    public class AppDbContext : DbContext
    {
        // Конструктор принимает параметры подключения.
        // Их передаст система внедрения зависимостей (DI).
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // DbSet - это как таблица в базе данных.
        // Свойство Books будет соответствовать таблице с книгами.
        public DbSet<Book> Books { get; set; }

        // Метод OnModelCreating позволяет настроить таблицы не атрибутами,
        // а через Fluent API. Это считается более гибким способом.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Настраиваем таблицу для Book
            modelBuilder.Entity<Book>(entity =>
            {
                // Указываем, что Id - первичный ключ.
                entity.HasKey(b => b.Id);

                // Название обязательно и макс. 200 символов.
                entity.Property(b => b.Title)
                      .IsRequired()
                      .HasMaxLength(200);

                // Автор обязателен, длина до 100.
                entity.Property(b => b.Author)
                      .IsRequired()
                      .HasMaxLength(100);

                // ISBN обязательный, макс. 20 символов (хватит под формат).
                entity.Property(b => b.ISBN)
                      .IsRequired()
                      .HasMaxLength(20);

                // Жанр обязательный, 50 символов.
                entity.Property(b => b.Genre)
                      .IsRequired()
                      .HasMaxLength(50);

                // Цена с точностью 2 знака после запятой (как в деньгах).
                // У нас в модели Book пока нет Price, но если бы был...
                // Для нашей модели лишнее, но оставим как пример настройки.
                // Ниже просто укажем настройки для остальных полей:
                entity.Property(b => b.Pages);
                entity.Property(b => b.Year);
                entity.Property(b => b.IsAvailable);

                // Можно создать индекс для быстрого поиска по году.
                entity.HasIndex(b => b.Year)
                      .HasDatabaseName("IX_Books_Year");
            });
        }
    }
}