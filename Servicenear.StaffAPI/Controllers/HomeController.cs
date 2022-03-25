using Microsoft.AspNetCore.Mvc;

namespace Servicenear.StaffAPI.Controllers
{
    public class HomeController : ControllerBase
    {
        public ActionResult Index()
        {

            return Ok("Home Page");
        } 
    }
}
