using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Hotelmanagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class testtController : ControllerBase
    {


        [HttpGet]
        public IActionResult Get()
        {
            return Ok("APi is working !");
        }

        [HttpPost]
        public IActionResult Addnew ()
        {
            return Ok("APi is working !");
        }

    }
}