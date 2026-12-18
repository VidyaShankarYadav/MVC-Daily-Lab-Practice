using System;
using System.Web;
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
        public RedirectToRouteResult Index3(int? id, string name, double? price)
        {
            TempData["Id"] = id;
            ViewBag.Name = name;
            TempData["Price"] = price;
            return RedirectToAction("Index1","Test");
        }
        #endregion

        #region COOKIES
        public string Index4(int? id, string name, double? price)
        {
            HttpCookie cookie = new HttpCookie("LoginCookies");
            cookie["id"] = id.ToString();
            cookie["name"] = name;
            cookie["price"] = price.ToString();
            cookie.Expires = DateTime.Now.AddDays(3);
            Response.Cookies.Add(cookie);
            return "coookie added";
        }
        public ViewResult Index5()
        {
            return View();
        }
        public string Index6(int? id, string name, double? price)
        {
            HttpCookie cookie = new HttpCookie("ProductCookie"); cookie["Id"] = id.ToString();
            cookie["Name"] = name;
            cookie["Price"] = price.ToString();
            //cookie.Expires = DateTime.Now.AddDays(3);
            Response.Cookies.Add(cookie);
            return "Cookie stored on client machine.";
        }
        public ViewResult Index7()
        {
            return View();
        }


        #endregion
    }
}