using Microsoft.AspNetCore.Mvc;
using WebApplication2.Models;

namespace WebApplication3.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index(int id)
        {
            var c = new Products(id, "Product A", 10.2, "продукт А ну да");
            string result = "";
            result += $"{c.Id}\n{c.Name}\n{c.Cost}";
            return Content(result);
        }
    }
}
