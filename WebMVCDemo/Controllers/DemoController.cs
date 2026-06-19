using Microsoft.AspNetCore.Mvc;

namespace WebMVCDemo.Controllers
{
    //Routing 
    //https://localhost:7262
    //public interface IEmployee
    //{
    //    string Name { get; set; }
    //    int Age { get; set; }
    //}
    //public class Employee :IEmployee
    //{
    //    public string Name { get; set; }
    //    public int Age { get; set; }
    //}
    public class DemoController : Controller
    {
        //public IEmployee GetEmployee()
        //{
        //    return new Employee { Name = "Ahmed", Age = 30 };
        //}

        //https://localhost:7262/demo/index
        public IActionResult Index()
        {
            return View();
        }


        //https://localhost:7262/demo/sayhello
        public ActionResult<string> Sayhello()
        {
            return "Hello, World!";
        }

        //https://localhost:7262/demo/ShowContent
        public ActionResult ShowContent()
        {
            ContentResult result = new ContentResult();
            result.Content = "Welcome in MVC ";
            return result;
        }

        //https://localhost:7262/demo/ShowJson
        public IActionResult ShowJson()
        {
            var data = new { Name = "Ahmed", Age = 30 };
            return Json(data);
        }

        //https://localhost:7262/demo/ShowFile  
        public IActionResult ShowFile()
        {
            //System.IO.File.ReadAllText("wwwroot/sample.txt");
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "sample.txt");
            var fileBytes = System.IO.File.ReadAllBytes(filePath);
            return File(fileBytes, "text/plain", "sample.txt");
        }
        //ViewResult
        //https://localhost:7262/demo/ShowView
        public IActionResult ShowView()
        {
            return View("Views/MyView.cshtml");
        }
    }
}
