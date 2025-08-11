using DotNetPractical.Data.Models;
using Microsoft.AspNetCore.Mvc;

namespace DotNetPractical.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseController : ControllerBase
    {
        internal IActionResult GetResult(ResponseModel response)
        {
            return StatusCode(response.StatusCode, response);            
        }
    }
}
