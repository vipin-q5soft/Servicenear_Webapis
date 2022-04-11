using Microsoft.AspNetCore.Mvc;

namespace Servicenear.AccountsApi.Controllers
{
    public class HomeController : ControllerBase
    {
        public ActionResult Index()
        {

            return Ok("Home Page");
        } 
    }
}
