using IKM_v2.Data;
using IKM_v2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IKM_v2.Controllers
{
    /// <summary>
    /// Контроллер для работы с товарами
    /// </summary>
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Инициализирует новый экземпляр контроллера товаров
        /// </summary>
        /// <param name="context">Контекст базы данных</param>
        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Просмотр списка товаров
        /// </summary>
        public async Task<IActionResult> Index()
        {
            return View(await _context.Products.ToListAsync());
        }

        /// <summary>
        /// Просмотр деталей товара
        /// </summary>
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.OrderItems)
                .ThenInclude(oi => oi.Order)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        /// <summary>
        /// Форма создания нового товара
        /// </summary>
        public IActionResult Create()
        {
            return View();
        }

        /// <summary>
        /// Создание нового товара
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Description,Price,StockQuantity,Category")] Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Add(product);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Товар успешно добавлен";
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }

        /// <summary>
        /// Форма редактирования товара
        /// </summary>
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        /// <summary>
        /// Редактирование товара
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,Price,StockQuantity,Category")] Product product)
        {
            if (id != product.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(product);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Товар успешно обновлен";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(product.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }

        /// <summary>
        /// Форма подтверждения удаления товара
        /// </summary>
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.OrderItems)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        /// <summary>
        /// Удаление товара
        /// </summary>
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                var hasOrderItems = await _context.OrderItems.AnyAsync(oi => oi.ProductId == id);
                if (hasOrderItems)
                {
                    TempData["ErrorMessage"] = "Невозможно удалить товар, который используется в заказах";
                    return RedirectToAction(nameof(Index));
                }

                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Товар успешно удален";
            }

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Проверяет существование товара с указанным идентификатором
        /// </summary>
        /// <param name="id">Идентификатор товара</param>
        /// <returns>True, если товар существует, иначе False</returns>
        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.Id == id);
        }
    }
}
