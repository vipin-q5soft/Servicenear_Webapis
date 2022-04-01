using Microsoft.AspNetCore.Mvc;

namespace Servicenear.SMSQueue.Controllers
{
    public class HomeController : ControllerBase
    {
        public ActionResult Index()
        {

            return Ok("Home Page");
        } 
    }
}
