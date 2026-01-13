using Microsoft.AspNetCore.Mvc;

namespace IKM_v2.Controllers
{
    /// <summary>
    /// Главный контроллер приложения
    /// </summary>
    public class HomeController : Controller
    {
        /// <summary>
        /// Главная страница
        /// </summary>
        public IActionResult Index()
        {
            return View();
        }
    }
}
