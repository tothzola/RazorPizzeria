using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPizzeria.Data;
using RazorPizzeria.Models;

namespace RazorPizzeria.Pages.Checkout
{
    public class CheckoutModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public string? PizzaName { get; set; }
        [BindProperty(SupportsGet = true)]
        public string? ImageTitle { get; set; }
        // Worked out here, never taken from the address
        public float PizzaPrice { get; private set; }

        private readonly ApplicationDbContext _context;
        public CheckoutModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            if (TempData["CustomPizzaPrice"] is string custom)
            {
                PizzaPrice = float.Parse(custom, System.Globalization.CultureInfo.InvariantCulture);
            }
            else
            {
                var pizza = PizzaModel.Menu.FirstOrDefault(p => p.PizzaName == PizzaName);
                if (pizza == null)
                {
                    return RedirectToPage("/Pizza");
                }
                PizzaPrice = pizza.FinalPrice;
            }

            if (string.IsNullOrWhiteSpace(PizzaName))
            {
                PizzaName = "Custom";
            }
            if(string.IsNullOrWhiteSpace(ImageTitle))
            {
                ImageTitle = "Create";
            }

            PizzaOrder pizzaOrder = new PizzaOrder();
            pizzaOrder.PizzaName = PizzaName;
            pizzaOrder.BasePrice = PizzaPrice;

            _context.PizzaOrders.Add(pizzaOrder);
            _context.SaveChanges();
            return Page();

        }
    }
}
