using System.Web.Mvc;

namespace TempDataAndCookie.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        public RedirectToRouteResult Index1(int? id, string name, double? price)
        {
            ViewData["Id"] = id;
            ViewBag.Name = name;
            TempData["Price"] = price;
            return RedirectToAction("Index2");
        }
        public ViewResult Index2()
        {
            return View();
        }
        public ViewResult Create(int? id, string name)
        {
            TempData["id"] = id;
            TempData["name"] = name;
            return View();
        }
        public ViewResult Index()
        {
            return View();
        }
    }
}