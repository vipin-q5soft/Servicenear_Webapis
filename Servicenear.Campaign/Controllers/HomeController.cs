using Microsoft.AspNetCore.Mvc;

namespace Servicenear.CampaignApi.Controllers
{
    public class HomeController : ControllerBase
    {
        public ActionResult Index()
        {

            return Ok("Home Page");
        } 
    }
}
