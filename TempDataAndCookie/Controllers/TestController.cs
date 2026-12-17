using System.Web.Mvc;

namespace TempDataAndCookie.Controllers
{
    public class TestController : Controller
    {
        // GET: Test
        //public RedirectToRouteResult Index1(int? id, string name, double? price)
        //{
        //    TempData["Id"] = id;
        //    ViewBag.Name = name;
        //    TempData["Price"] = price;
        //    return RedirectToAction("Index2");
        //}
        public ViewResult Index1()
        {
            return View();
        }

    }
}