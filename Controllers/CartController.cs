
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using LXR_The_Tavern_Order_Management_System.Data;
using LXR_The_Tavern_Order_Management_System.Models;

namespace LXR_The_Tavern_Order_Management_System.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _db;

        public CartController(ApplicationDbContext db)
        {
            _db = db;
        }

        private string GetGuestSessionId()
        {
            var sessionId = HttpContext.Session.GetString("GuestSessionId");

            if (string.IsNullOrEmpty(sessionId))
            {
                sessionId = Guid.NewGuid().ToString();
                HttpContext.Session.SetString("GuestSessionId", sessionId);
            }

            return sessionId;
        }

        public IActionResult Index()
        {
            var sessionId = GetGuestSessionId();

            var cartItems = _db.CartItems
                .Where(c => c.SessionId == sessionId)
                .ToList();

            return View(cartItems);
        }

        [HttpGet]
        public IActionResult Checkout()
        {
            var sessionId = GetGuestSessionId();

            if (!_db.CartItems.Any(c => c.SessionId == sessionId))
                return RedirectToAction("Index");

            return View(new CheckoutViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Checkout(CheckoutViewModel model)
        {
            var sessionId = GetGuestSessionId();

            var cartItems = _db.CartItems
                .Where(c => c.SessionId == sessionId)
                .ToList();

            if (!cartItems.Any())
                return RedirectToAction("Index");

            if (!ModelState.IsValid)
                return View(model);

            var orderNumber = "LXR-" + DateTime.Now.ToString("yyyyMMddHHmmss")
                + "-" + Guid.NewGuid().ToString("N").Substring(0, 4).ToUpper();

            var order = new Order
            {
                Name = model.Name,
                PaymentMethod = model.PaymentMethod,
                OrderNumber = orderNumber,
                OrderDate = DateTime.Now,
                TotalAmount = cartItems.Sum(item => item.Price * item.Quantity),
                OrderItems = cartItems.Select(item => new OrderItem
                {
                    MenuItemID = item.MenuItemID,
                    MenuItemName = item.MenuItemName,
                    Price = item.Price,
                    Quantity = item.Quantity
                }).ToList()
            };

            _db.Orders.Add(order);
            _db.CartItems.RemoveRange(cartItems);
            _db.SaveChanges();

            return RedirectToAction("Confirmation", "Orders", new { id = order.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(int menuItemId)
        {
            var sessionId = GetGuestSessionId();

            var menuItem = _db.MenuItems.Find(menuItemId);

            if (menuItem == null || !menuItem.IsAvailable)
                return RedirectToAction("Index", "MenuItems");

            var item = _db.CartItems
                .FirstOrDefault(c =>
                    c.MenuItemID == menuItemId &&
                    c.SessionId == sessionId);

            if (item == null)
            {
                _db.CartItems.Add(new CartItem
                {
                    SessionId = sessionId,
                    MenuItemID = menuItem.Id,
                    MenuItemName = menuItem.Name,
                    Price = menuItem.Price,
                    Quantity = 1
                });
            }
            else
            {
                item.Quantity++;
            }

            _db.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateQuantity(int id, int quantity)
        {
            var sessionId = GetGuestSessionId();

            var item = _db.CartItems.FirstOrDefault(c =>
                c.ID == id && c.SessionId == sessionId);

            if (item != null)
            {
                item.Quantity = quantity < 1 ? 1 : quantity;
                _db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int id)
        {
            var sessionId = GetGuestSessionId();

            var item = _db.CartItems.FirstOrDefault(c =>
                c.ID == id && c.SessionId == sessionId);

            if (item != null)
            {
                _db.CartItems.Remove(item);
                _db.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
