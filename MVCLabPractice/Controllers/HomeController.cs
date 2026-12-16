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
        public ViewResult Display2()
        {
            List<string> Fruits = new List<string> { "mango", "orange", "banana", "apple", "guava", "pineapple" };
            ViewData["Fruits"] = Fruits;
            return View();

        }
        public ViewResult DisplayCity()
        {
            List<string> city = new List<string> { "hyderabad","bhopal","banglore","varanasi","lucknow"};
            ViewData["city"] = city;
            return View("~/Views/Home/Display3.cshtml");
            //return View("Display3");
        }
        public ViewResult Calculator()
        {
            ViewBag.a = 10;
            ViewBag.b = 20;
            return View();
        }
        public ViewResult Result()
        {
            ViewBag.sub1 = 10;
            ViewBag.sub2 = 50;
            ViewBag.sub3 = 80;
            return View();
        }
        public ViewResult Display4()
        {
            ViewData["title"] = "usig view data";
            ViewBag.Descriptions = "using view bag";
            return View();
        }
        public ViewResult Display5()
        {
            ViewData["city"] = "Hyderabad";
            ViewBag.Name = "Naresh IT";
            return View();
        }
        public ViewResult Demo()
        {
            ViewData["Name"] = "Aman";
            ViewBag.Name = "vsyadav";
            //int a = (int)ViewData["age"];
            ViewBag.message = "hello" + "message";
            ViewBag.Colors = new string[] { "Red", "Green", "Blue" };
            return View();
        }
    }
}