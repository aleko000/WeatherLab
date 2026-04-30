using Microsoft.AspNetCore.Mvc;
using weatherlab.Models;        // Наша модель Book
using weatherlab.Repositories; // Наш интерфейс репозитория

namespace weatherlab.Controllers
{
    /// <summary>
    /// Контроллер для управления книгами.
    /// Демонстрирует CRUD-операции, внедрение зависимости и валидацию.
    /// </summary>
    public class BooksController : Controller
    {
        private readonly IBookRepository _repository;

        // Внедрение зависимости через конструктор (Dependency Injection – теория 1.4)
        public BooksController(IBookRepository repository)
        {
            _repository = repository;
        }

        // GET: /Books
        public IActionResult Index()
        {
            var books = _repository.GetAll();
            return View(books);
        }

        // GET: /Books/Details/5
        public IActionResult Details(int id)
        {
            var book = _repository.GetById(id);
            if (book == null) return NotFound();
            return View(book);
        }

        // GET: /Books/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Books/Create
        [HttpPost]
        [ValidateAntiForgeryToken] // Защита от CSRF-атак
        public IActionResult Create(Book book)
        {
            // Серверная валидация: ModelState проверяет все атрибуты модели
            if (ModelState.IsValid)
            {
                _repository.Add(book);
                TempData["SuccessMessage"] = "Книга успешно добавлена!"; // TempData живёт до следующего запроса
                return RedirectToAction(nameof(Index));
            }
            // Если модель невалидна, возвращаем форму с сообщениями об ошибках
            return View(book);
        }

        // GET: /Books/Edit/5
        public IActionResult Edit(int id)
        {
            var book = _repository.GetById(id);
            if (book == null) return NotFound();
            return View(book);
        }

        // POST: /Books/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Book book)
        {
            if (id != book.Id) return BadRequest();

            if (ModelState.IsValid)
            {
                try
                {
                    _repository.Update(book);
                    TempData["SuccessMessage"] = "Книга успешно обновлена!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }
            return View(book);
        }

        // GET: /Books/Delete/5
        public IActionResult Delete(int id)
        {
            var book = _repository.GetById(id);
            if (book == null) return NotFound();
            return View(book);
        }

        // POST: /Books/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _repository.Delete(id);
            TempData["SuccessMessage"] = "Книга удалена!";
            return RedirectToAction(nameof(Index));
        }
    }
}