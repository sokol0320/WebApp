using Microsoft.AspNetCore.Mvc;
using WebApp.Entities;

namespace WebApp.Controllers
{
    public class AboutController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult ContactUs()
        {
            return View();
        }

        [HttpPost] 
        public ViewResult SaveClientMessage(ClientMessage clientMessage)
        {
            if(ModelState.IsValid)
            {
                // save to db
                return View("Thanks", clientMessage);
            } else
            {
                return View("ContactUs");
            }
        }
    }
}
