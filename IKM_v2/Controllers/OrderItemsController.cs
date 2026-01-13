using IKM_v2.Data;
using IKM_v2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace IKM_v2.Controllers
{
    /// <summary>
    /// Контроллер для работы с позициями заказа
    /// </summary>
    public class OrderItemsController : Controller
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Инициализирует новый экземпляр контроллера позиций заказа
        /// </summary>
        /// <param name="context">Контекст базы данных</param>
        public OrderItemsController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Просмотр списка позиций заказа
        /// </summary>
        public async Task<IActionResult> Index()
        {
            var orderItems = await _context.OrderItems
                .Include(oi => oi.Order)
                .ThenInclude(o => o!.Customer)
                .Include(oi => oi.Product)
                .ToListAsync();

            return View(orderItems);
        }

        /// <summary>
        /// Просмотр деталей позиции заказа
        /// </summary>
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var orderItem = await _context.OrderItems
                .Include(oi => oi.Order)
                .ThenInclude(o => o!.Customer)
                .Include(oi => oi.Product)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (orderItem == null)
            {
                return NotFound();
            }

            return View(orderItem);
        }

        /// <summary>
        /// Форма создания новой позиции заказа
        /// </summary>
        public async Task<IActionResult> Create(int? orderId = null)
        {
            var orders = await _context.Orders
                .Include(o => o.Customer)
                .ToListAsync();
            ViewData["OrderId"] = new SelectList(orders.Select(o => new { 
                o.Id, 
                DisplayText = $"Заказ #{o.Id} - {o.Customer?.FullName} ({o.OrderDate:dd.MM.yyyy})" 
            }), "Id", "DisplayText", orderId);
            ViewData["ProductId"] = new SelectList(await _context.Products.ToListAsync(), "Id", "Name");
            
            // Если передан orderId, создаем модель с предзаполненным заказом
            var orderItem = new OrderItem();
            if (orderId.HasValue)
            {
                orderItem.OrderId = orderId.Value;
            }
            return View(orderItem);
        }

        /// <summary>
        /// Создание новой позиции заказа
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,OrderId,ProductId,Quantity,UnitPrice")] OrderItem orderItem)
        {
            if (ModelState.IsValid)
            {
                var product = await _context.Products.FindAsync(orderItem.ProductId);
                if (product != null && orderItem.Quantity > product.StockQuantity)
                {
                    ModelState.AddModelError("Quantity", $"Недостаточно товара на складе. Доступно: {product.StockQuantity}");
                    var orders = await _context.Orders.Include(o => o.Customer).ToListAsync();
                    ViewData["OrderId"] = new SelectList(orders.Select(o => new { 
                        o.Id, 
                        DisplayText = $"Заказ #{o.Id} - {o.Customer?.FullName} ({o.OrderDate:dd.MM.yyyy})" 
                    }), "Id", "DisplayText", orderItem.OrderId);
                    ViewData["ProductId"] = new SelectList(await _context.Products.ToListAsync(), "Id", "Name", orderItem.ProductId);
                    return View(orderItem);
                }

                _context.Add(orderItem);
                await _context.SaveChangesAsync();

                var order = await _context.Orders.FindAsync(orderItem.OrderId);
                if (order != null)
                {
                    order.TotalAmount = await _context.OrderItems
                        .Where(oi => oi.OrderId == orderItem.OrderId)
                        .SumAsync(oi => oi.Quantity * oi.UnitPrice);
                    await _context.SaveChangesAsync();
                }
                TempData["SuccessMessage"] = "Позиция заказа успешно добавлена";
                return RedirectToAction(nameof(Index));
            }
            var ordersForView = await _context.Orders.Include(o => o.Customer).ToListAsync();
            ViewData["OrderId"] = new SelectList(ordersForView.Select(o => new { 
                o.Id, 
                DisplayText = $"Заказ #{o.Id} - {o.Customer?.FullName} ({o.OrderDate:dd.MM.yyyy})" 
            }), "Id", "DisplayText", orderItem.OrderId);
            ViewData["ProductId"] = new SelectList(await _context.Products.ToListAsync(), "Id", "Name", orderItem.ProductId);
            return View(orderItem);
        }

        /// <summary>
        /// Форма редактирования позиции заказа
        /// </summary>
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var orderItem = await _context.OrderItems.FindAsync(id);
            if (orderItem == null)
            {
                return NotFound();
            }
            var orders = await _context.Orders.Include(o => o.Customer).ToListAsync();
            ViewData["OrderId"] = new SelectList(orders.Select(o => new { 
                o.Id, 
                DisplayText = $"Заказ #{o.Id} - {o.Customer?.FullName} ({o.OrderDate:dd.MM.yyyy})" 
            }), "Id", "DisplayText", orderItem.OrderId);
            ViewData["ProductId"] = new SelectList(await _context.Products.ToListAsync(), "Id", "Name", orderItem.ProductId);
            return View(orderItem);
        }

        /// <summary>
        /// Редактирование позиции заказа
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,OrderId,ProductId,Quantity,UnitPrice")] OrderItem orderItem)
        {
            if (id != orderItem.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var product = await _context.Products.FindAsync(orderItem.ProductId);
                    if (product != null && orderItem.Quantity > product.StockQuantity)
                    {
                        ModelState.AddModelError("Quantity", $"Недостаточно товара на складе. Доступно: {product.StockQuantity}");
                        var orders = await _context.Orders.Include(o => o.Customer).ToListAsync();
                        ViewData["OrderId"] = new SelectList(orders.Select(o => new { 
                            o.Id, 
                            DisplayText = $"Заказ #{o.Id} - {o.Customer?.FullName} ({o.OrderDate:dd.MM.yyyy})" 
                        }), "Id", "DisplayText", orderItem.OrderId);
                        ViewData["ProductId"] = new SelectList(await _context.Products.ToListAsync(), "Id", "Name", orderItem.ProductId);
                        return View(orderItem);
                    }

                    _context.Update(orderItem);

                    var order = await _context.Orders.FindAsync(orderItem.OrderId);
                    if (order != null)
                    {
                        order.TotalAmount = await _context.OrderItems
                            .Where(oi => oi.OrderId == orderItem.OrderId)
                            .SumAsync(oi => oi.Quantity * oi.UnitPrice);
                    }

                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Позиция заказа успешно обновлена";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OrderItemExists(orderItem.Id))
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
            var ordersForEditView = await _context.Orders.Include(o => o.Customer).ToListAsync();
            ViewData["OrderId"] = new SelectList(ordersForEditView.Select(o => new { 
                o.Id, 
                DisplayText = $"Заказ #{o.Id} - {o.Customer?.FullName} ({o.OrderDate:dd.MM.yyyy})" 
            }), "Id", "DisplayText", orderItem.OrderId);
            ViewData["ProductId"] = new SelectList(await _context.Products.ToListAsync(), "Id", "Name", orderItem.ProductId);
            return View(orderItem);
        }

        /// <summary>
        /// Форма подтверждения удаления позиции заказа
        /// </summary>
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var orderItem = await _context.OrderItems
                .Include(oi => oi.Order)
                .ThenInclude(o => o!.Customer)
                .Include(oi => oi.Product)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (orderItem == null)
            {
                return NotFound();
            }

            return View(orderItem);
        }

        /// <summary>
        /// Удаление позиции заказа
        /// </summary>
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var orderItem = await _context.OrderItems.FindAsync(id);
            if (orderItem != null)
            {
                var orderId = orderItem.OrderId;
                _context.OrderItems.Remove(orderItem);

                var order = await _context.Orders.FindAsync(orderId);
                if (order != null)
                {
                    order.TotalAmount = await _context.OrderItems
                        .Where(oi => oi.OrderId == orderId)
                        .SumAsync(oi => oi.Quantity * oi.UnitPrice);
                }

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Позиция заказа успешно удалена";
            }

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Проверяет существование позиции заказа с указанным идентификатором
        /// </summary>
        /// <param name="id">Идентификатор позиции заказа</param>
        /// <returns>True, если позиция заказа существует, иначе False</returns>
        private bool OrderItemExists(int id)
        {
            return _context.OrderItems.Any(e => e.Id == id);
        }
    }
}
