using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Db.Interfaces;
using OnlineShop.Db.Models;
using OnlineShopWebApp.Helpers;
using OnlineShopWebApp.ViewModels;
using System.Globalization;

namespace OnlineShopWebApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ProductController(IBooksStorage BooksStorage) : Controller
    {
        private readonly IBooksStorage booksStorage = BooksStorage;

        [HttpPost]
        public async Task<IActionResult> CreateBook(BookViewModel bookViewModel)
        {
            ModelState.Remove("Cost"); // перестраховка 

            var costValue = HttpContext.Request.Form["Cost"].FirstOrDefault();
            if (string.IsNullOrEmpty(costValue)) ModelState.AddModelError("Cost", "Не указана стоимость.");

            else
            {
                var normalized = costValue.Replace(',', '.');
                if (!decimal.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out var cost))
                    ModelState.AddModelError("Cost", "Стоимость должна быть числом от 0 до 1_000_000.");

                else if (cost < 0 || cost > 1_000_000)
                    ModelState.AddModelError("Cost", "Стоимость может быть от 0 до 1_000_000.");

                else bookViewModel.Cost = cost;
            }

            ModelState.Remove("NumberOfPages"); // Удаляет автоматическую ошибку привязки (это нужно если число больше int)

            var pagesValue = HttpContext.Request.Form["NumberOfPages"].FirstOrDefault();

            if (!string.IsNullOrEmpty(pagesValue))
            {
                if (!int.TryParse(pagesValue, out var pages) || pages < 1 || pages > 1000)
                    ModelState.AddModelError("NumberOfPages", "Количество страниц должно быть целым числом от 1 до 1000.");

                else bookViewModel.NumberOfPages = pages;
            }

            if (this.ModelStateIsNotValid() is { } error) // конструкция x is { } y - Проверяет, что x не null - { }, и если да — присваивает его значение переменной y.
                return error;

            await booksStorage.AddAsync(bookViewModel.ToBook());
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteBookById(int bookId)
        {
            Book? book = await booksStorage.TryGetByIdAsync(bookId);

            if (book == null)
                return Json(new { success = false, message = $"Книга с Id - \"{bookId}\" не найдена." }); 

            await booksStorage.DeleteByIdAsync(bookId);
            return Json(new { success = true });
        }

        [HttpPost]  
        public async Task<IActionResult> ChangeBook(BookViewModel bookViewModel)
        {
            ModelState.Remove("Cost"); // перестраховка 

            var costValue = HttpContext.Request.Form["Cost"].FirstOrDefault();
            if (string.IsNullOrEmpty(costValue)) ModelState.AddModelError("Cost", "Не указана стоимость.");

            else
            {
                var normalized = costValue.Replace(',', '.');

                if (!decimal.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out var cost))
                    ModelState.AddModelError("Cost", "Стоимость должна быть числом от 0 до 1_000_000.");
                
                else if (cost < 0 || cost > 1_000_000)
                    ModelState.AddModelError("Cost", "Стоимость может быть от 0 до 1_000_000.");

                else bookViewModel.Cost = cost;
            }

            ModelState.Remove("NumberOfPages"); // Удаляет автоматическую ошибку привязки (это нужно если число больше int)

            var pagesValue = HttpContext.Request.Form["NumberOfPages"].FirstOrDefault();

            if (!string.IsNullOrEmpty(pagesValue))
            {
                if (!int.TryParse(pagesValue, out var pages) || pages < 1 || pages > 1000)
                    ModelState.AddModelError("NumberOfPages", "Количество страниц должно быть целым числом от 1 до 1000.");

                else bookViewModel.NumberOfPages = pages;
            }

            if (this.ModelStateIsNotValid() is { } error) // конструкция x is { } y - Проверяет, что x не null - { }, и если да — присваивает его значение переменной y.
                return error;

            Book? book = await booksStorage.TryGetByIdAsync(bookViewModel.Id); 
            if (book == null)
                return NotFound($"Книга с Id - \"{bookViewModel.Id}\" не найдена.");

            book.Name = bookViewModel.Name;
            book.Author = bookViewModel.Author ?? "Не указан";
            book.NumberOfPages = bookViewModel.NumberOfPages ?? 1;
            book.Cost = bookViewModel.Cost ?? decimal.Zero;
            book.Description = bookViewModel.Description;
            book.Cover = bookViewModel.Cover ?? book.Cover;
            book.Genre = bookViewModel.Genre ?? book.Genre;

            await booksStorage.SaveChangesAsync(book);
            return Json(new { success = true });
        }
    }
}
