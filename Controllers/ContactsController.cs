using Microsoft.AspNetCore.Mvc;

namespace ASPzaMastilo.Controllers
{
    // Този контролер само отваря страницата
    public class ContactsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
