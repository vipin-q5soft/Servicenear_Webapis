using Microsoft.AspNetCore.Mvc;

namespace Servicenear.SuperadminAPI.Controllers
{
    public class HomeController : ControllerBase
    {
        public ActionResult Index()
        {

            return Ok("Home Page");
        } 
    }
}
