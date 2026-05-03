using System;
using System.ComponentModel.DataAnnotations;

// Пространство имён соответствует твоему проекту - weatherlab
namespace weatherlab.Models
{
    /// <summary>
    /// Модель "Книга" – описывает сущность предметной области.
    /// Содержит свойства, бизнес-логику и правила валидации.
    /// </summary>
    public class Book
    {
        // Конструктор инициализирует строковые поля, чтобы избежать null
        public Book()
        {
            Title = string.Empty;
            Author = string.Empty;
            ISBN = string.Empty;
            Genre = string.Empty;
        }

        // Первичный ключ (не требует валидации, генерируется репозиторием)
        public int Id { get; set; }

        // --- Атрибуты валидации  ---

        [Required(ErrorMessage = "Название книги обязательно")]
        [StringLength(200, MinimumLength = 1, ErrorMessage = "Название должно быть от 1 до 200 символов")]
        [Display(Name = "Название")]  // [Display] задаёт подпись поля в представлениях и ошибках
        public string Title { get; set; }

        [Required(ErrorMessage = "Автор обязателен")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Имя автора должно быть от 3 до 100 символов")]
        [Display(Name = "Автор")]
        public string Author { get; set; }

        // ISBN: формат XXX-X-XX-XXXXXX-X (например, 978-3-16-148410-0)
        [Required(ErrorMessage = "ISBN обязателен")]
        [RegularExpression(@"^\d{3}-\d-\d{2}-\d{6}-\d$", ErrorMessage = "Формат ISBN: XXX-X-XX-XXXXXX-X")]
        [Display(Name = "ISBN")]
        public string ISBN { get; set; }

        [Range(1, 5000, ErrorMessage = "Количество страниц должно быть от 1 до 5000")]
        [Display(Name = "Страницы")]
        public int Pages { get; set; }

        [Required(ErrorMessage = "Жанр обязателен")]
        [StringLength(50)]
        [Display(Name = "Жанр")]
        public string Genre { get; set; }

        [Range(1900, 2026, ErrorMessage = "Год должен быть от 1900 до текущего")]
        [Display(Name = "Год издания")]
        public int Year { get; set; }

        [Display(Name = "Доступна")]
        public bool IsAvailable { get; set; }

        // Бизнес-логика: расчёт времени чтения (количество 30-минутных блоков)
        public double GetReadingTime()
        {
            if (Pages <= 0) return 0;
            return Math.Round(Pages / 30.0, 1);
        }
    }
}