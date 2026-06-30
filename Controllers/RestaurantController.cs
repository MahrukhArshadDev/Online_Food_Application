using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mahrukh_Arshad_IU05_0123_0529.Data;
using Mahrukh_Arshad_IU05_0123_0529.Models;

namespace Mahrukh_Arshad_IU05_0123_0529.Controllers
{
    public class RestaurantController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RestaurantController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // 1. FOOD MENU: View & Add Food Items
        // ==========================================
        
        // GET: /Restaurant/FoodMenu
        public async Task<IActionResult> FoodMenu()
        {
            var foodItems = await _context.FoodItems.ToListAsync();
            return View(foodItems);
        }

        // POST: /Restaurant/AddFoodItem
        [HttpPost]
        public async Task<IActionResult> AddFoodItem(FoodItem foodItem)
        {
            if (ModelState.IsValid)
            {
                _context.FoodItems.Add(foodItem);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(FoodMenu));
            }
            return RedirectToAction(nameof(FoodMenu));
        }

        // ==========================================
        // 2. ORDERS: Place, View, & Delete Orders
        // ==========================================

        // GET: /Restaurant/OrderForm
        public async Task<IActionResult> OrderForm()
        {
            // Pass the available food items to the view so the user can choose from a dropdown
            ViewBag.FoodItems = await _context.FoodItems.ToListAsync();
            return View();
        }

        // POST: /Restaurant/PlaceOrder
        [HttpPost]
        public async Task<IActionResult> PlaceOrder(Order order)
        {
            if (ModelState.IsValid)
            {
                _context.Orders.Add(order);
                await _context.SaveChangesAsync();
                
                // Redirect to the Summary page, passing the newly created OrderID
                return RedirectToAction(nameof(OrderSummary), new { id = order.OrderID });
            }

            ViewBag.FoodItems = await _context.FoodItems.ToListAsync();
            return View("OrderForm", order);
        }

        // GET: /Restaurant/OrderSummary/{id}
        public async Task<IActionResult> OrderSummary(int id)
        {
            var order = await _context.Orders
                .Include(o => o.FoodItem)
                .FirstOrDefaultAsync(o => o.OrderID == id);

            if (order == null) return NotFound();

            return View(order);
        }

        // GET: /Restaurant/ViewOrders
        public async Task<IActionResult> ViewOrders()
        {
            var orders = await _context.Orders.Include(o => o.FoodItem).ToListAsync();
            return View(orders);
        }

        // POST: /Restaurant/DeleteOrder/{id}
        [HttpPost]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(ViewOrders));
        }
    }
}
