using Microsoft.AspNetCore.Mvc;

namespace WebMVCDemo.Controllers
{
    public class WebsiteController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
