using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPizzeria.Models;

namespace RazorPizzeria.Pages.Forms
{
    public class CustomPizzaModel : PageModel
    {
        [BindProperty]
        public PizzasModel Pizza { get; set; }
        public float PizzaPrice { get; set; }
        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            PizzaPrice = new PizzasModel().BasePrice; // never the price the browser sends

            if (Pizza.TomatoSauce) { PizzaPrice += 1; }
			if (Pizza.Cheese) { PizzaPrice += 1; }
			if (Pizza.Peperoni) { PizzaPrice += 1; }
			if (Pizza.Mushroom) { PizzaPrice += 1; }
			if (Pizza.Tuna) { PizzaPrice += 1; }
			if (Pizza.Pineapple) { PizzaPrice += 10; }
			if (Pizza.Ham) { PizzaPrice += 1; }
			if (Pizza.Beef) { PizzaPrice += 1; }

            // TempData is encrypted by the server, so the price cannot be changed on the way to the checkout
            TempData["CustomPizzaPrice"] = PizzaPrice.ToString(System.Globalization.CultureInfo.InvariantCulture);
            return RedirectToPage("/Checkout/Checkout", new {Pizza.PizzaName});
		}
    }
}
