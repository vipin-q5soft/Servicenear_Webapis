using Microsoft.AspNetCore.Mvc;

namespace Servicenear.MBillAPI.Controllers
{
    public class HomeController : ControllerBase
    {
        public ActionResult Index()
        {

            return Ok("Home Page");
        } 
    }
}
