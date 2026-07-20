using Microsoft.AspNetCore.Mvc;

namespace StudentExchange.Controllers
{
    public class BookManagementController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
