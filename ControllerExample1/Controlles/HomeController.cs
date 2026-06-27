using ControllerExample1.Models;
using Microsoft.AspNetCore.Mvc;

namespace ControllerExample1.Controlles
{
    public class HomeController:Controller
    {
        [Route("sayhello")]
        [Route("/")]
        public string Index()
        {
            return "Hello from HomeController!";
        }
        [Route("about")]
        public string About()
        {
            return "This is the About page of HomeController.";
        }
        [Route("contact/{id?}")]
        public string Contact(int? id)
        {
           

            return $"This is the Contact page of HomeController {id}.";

        }
        [Route("ContentResultExample")]
        public ContentResult ContentResult()
        {

            //return new ContentResult()
            //{
            //    Content = "This is a ContentResult from HomeController.",
            //    ContentType = "text/plain",
            //};
            //return Content("sameplecontent", "text/plain"); 




            return Content("<h1>this is a sample html type of content</h1>", "text/html");
        }




        [Route("samplejson")]
        public JsonResult sampleJson()
        {
            Person person = new Person()
            {
                Id = Guid.NewGuid(),
                Name = "John Doe",
               Age = 30
            };
            return Json(person);    
        }
        //file result example   
        [Route("samplefile")]
        public VirtualFileResult sampleFile()
        {
          return new VirtualFileResult("schdule.pdf", "application/pdf");
        }

        [Route("samplefilecontentresult")]
        public FileContentResult sampleFileContentResult()
        {
            var bytes = System.IO.File.ReadAllBytes(@"D:\maa schedule\schdule.pdf"); 
            return new FileContentResult(bytes,"application/pdf");
            
        }














    }
}
