using System.Collections.Generic;
using System.Web.Mvc;

namespace MVCLabPractice.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        public ViewResult Index1()
        {
            ViewData["message"] = "welcome to mcv .net ";
            return View();
        }
        public ViewResult Index2()
        {
            ViewBag.Message = "welcoem to viewbag mvc";
            return View();
        }
        public ViewResult Student()
        {
            ViewData["id"] = 101;
            ViewData["name"] = "Ravi";
            ViewData["course"] = "Dot Net";
            return View();
        }
        public ViewResult Employee()
        {
            ViewBag.id = 101;
            ViewBag.Ename = "Raju";
            ViewBag.Salary = 250000;
            return View();
        }
        public ViewResult Display()
        {
            List<string> Fruit = new List<string> { "mango","orange","banana","apple","guava","pineapple" };
            ViewBag.Fruit = Fruit;
            return View();
        }
    }
}