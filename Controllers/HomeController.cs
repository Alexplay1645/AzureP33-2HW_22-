using AzureP33.Models.Home;
using Microsoft.AspNetCore.Mvc;

namespace AzureP33.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        public IActionResult Index(HomeIndexFormModel? formModel)
        {
            var viewModel = new HomeIndexViewModel();

            // ❗ Если нет передачи данных — НИЧЕГО не выводим
            if (formModel?.Action == null)
            {
                return View(viewModel);
            }

            // Данные переданы — сохраняем форму
            viewModel.FormModel = formModel;

            // ❌ Нет текста
            if (string.IsNullOrWhiteSpace(formModel.OriginalText))
            {
                viewModel.ErrorMessage =
                    "Помилка: введіть текст для перекладу";
            }
            else
            {
                // ✅ Заглушка перевода (по заданию)
                viewModel.ResultText = "Зразок перекладу";
            }

            return View(viewModel);
        }
    }
}

/* Реалізувати валідацію даних форми перекладача:
 * Якщо є передача даних, але немає введеного тексту - видавати повідомлення про помилку
 * Якщо немає передачі даних - нічого не виводити, початкова форма вважається валідною
 */