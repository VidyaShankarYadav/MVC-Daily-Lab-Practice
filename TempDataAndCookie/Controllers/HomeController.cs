using System.Web.Mvc;

namespace TempDataAndCookie.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        #region TEMPDATA
        public RedirectToRouteResult Index1(int? id, string name, double? price)
        {
            TempData["Id"] = id;
            ViewBag.Name = name;
            TempData["Price"] = price;
            return RedirectToAction("Index2");
        }
        public ViewResult Index2()
        {
            return View();
        }
        #endregion


        public RedirectToRouteResult Index3(int? id, string name, double? price)
        {
            TempData["Id"] = id;
            ViewBag.Name = name;
            TempData["Price"] = price;
            return RedirectToAction("Index1","Test");
        }
       


    }
}