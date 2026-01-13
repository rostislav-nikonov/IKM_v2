using IKM_v2.Data;
using IKM_v2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IKM_v2.Controllers
{
    /// <summary>
    /// Контроллер для работы с клиентами
    /// </summary>
    public class CustomersController : Controller
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Инициализирует новый экземпляр контроллера клиентов
        /// </summary>
        /// <param name="context">Контекст базы данных</param>
        public CustomersController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Просмотр списка клиентов
        /// </summary>
        public async Task<IActionResult> Index()
        {
            return View(await _context.Customers.ToListAsync());
        }

        /// <summary>
        /// Просмотр деталей клиента
        /// </summary>
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer = await _context.Customers
                .Include(c => c.Orders)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }

        /// <summary>
        /// Форма создания нового клиента
        /// </summary>
        public IActionResult Create()
        {
            return View();
        }

        /// <summary>
        /// Создание нового клиента
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,FirstName,LastName,Email,Phone,Address")] Customer customer)
        {
            if (ModelState.IsValid)
            {
                if (await _context.Customers.AnyAsync(c => c.Email == customer.Email))
                {
                    ModelState.AddModelError("Email", "Клиент с таким email уже существует");
                    return View(customer);
                }

                _context.Add(customer);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Клиент успешно добавлен";
                return RedirectToAction(nameof(Index));
            }
            return View(customer);
        }

        /// <summary>
        /// Форма редактирования клиента
        /// </summary>
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound();
            }
            return View(customer);
        }

        /// <summary>
        /// Редактирование клиента
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FirstName,LastName,Email,Phone,Address")] Customer customer)
        {
            if (id != customer.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (await _context.Customers.AnyAsync(c => c.Email == customer.Email && c.Id != customer.Id))
                    {
                        ModelState.AddModelError("Email", "Клиент с таким email уже существует");
                        return View(customer);
                    }

                    _context.Update(customer);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Клиент успешно обновлен";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CustomerExists(customer.Id))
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
            return View(customer);
        }

        /// <summary>
        /// Форма подтверждения удаления клиента
        /// </summary>
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer = await _context.Customers
                .Include(c => c.Orders)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }

        /// <summary>
        /// Удаление клиента
        /// </summary>
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer != null)
            {
                var hasOrders = await _context.Orders.AnyAsync(o => o.CustomerId == id);
                if (hasOrders)
                {
                    TempData["ErrorMessage"] = "Невозможно удалить клиента, у которого есть заказы";
                    return RedirectToAction(nameof(Index));
                }

                _context.Customers.Remove(customer);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Клиент успешно удален";
            }

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Проверяет существование клиента с указанным идентификатором
        /// </summary>
        /// <param name="id">Идентификатор клиента</param>
        /// <returns>True, если клиент существует, иначе False</returns>
        private bool CustomerExists(int id)
        {
            return _context.Customers.Any(e => e.Id == id);
        }
    }
}
