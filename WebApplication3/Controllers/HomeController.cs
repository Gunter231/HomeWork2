using Microsoft.AspNetCore.Mvc;
using WebApplication2.Models;

namespace WebApplication3.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var c = new Products[]
            {
                new Products(1, "Product A", 10.2),
                new Products(2, "Product B", 15.6),
                new Products(3, "Product C", 7.8)
            };
            string result = "";
            for (int i = 0; i < c.Length; i++)
            {
                result += $"{c[i].Id}\n{c[i].Name}\n{c[i].Cost}\n\n";
            }
            return Content(result);
        }
    }
}
