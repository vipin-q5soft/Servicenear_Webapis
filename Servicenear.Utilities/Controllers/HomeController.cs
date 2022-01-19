using Microsoft.AspNetCore.Mvc;

namespace Servicenear.UtilitesApi.Controllers
{
    public class HomeController : ControllerBase
    {
        public ActionResult Index()
        {

            return Ok("Home Page");
        } 
    }
}
