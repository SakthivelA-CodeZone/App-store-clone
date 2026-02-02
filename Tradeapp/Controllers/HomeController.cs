using Microsoft.AspNetCore.Mvc;
using Tradeapp.Model;

namespace Tradeapp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {

            List<Class1>content= new List<Class1>();
            content.Add(new Class1 { Name="iPhone and AirPods", Price = 1200 });
            content.Add(new Class1 { Name = "iPhone 17 Pro", Price = 120000 });


            ViewBag.ContentList = content;

            return View();
        }
        public IActionResult About()
        {
            return View();  
        }
       
    }
}
