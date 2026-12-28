using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPizzeria.Data;
using RazorPizzeria.Models;

namespace RazorPizzeria.Pages
{
    public class OrdersModel : PageModel
    {
        public List<PizzaOrder> PizzaOrders = new List<PizzaOrder>();

        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;
        public OrdersModel(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public IActionResult OnGet()
        {
            // The demo has no accounts, so everyone's orders are shown only while developing
            if (!_environment.IsDevelopment())
            {
                return NotFound();
            }

            PizzaOrders = _context.PizzaOrders.ToList();
            return Page();

        }
    }
}
