using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;

namespace EmpSecurityApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DemoController : ControllerBase
    {
        [HttpGet("hello")]
        public IActionResult SayHello()
        {
            return Ok("Hello World");
        }
        [HttpPost("create")]
        public IActionResult Post()
        {
            return Ok("Post Method executed");
        }
        [HttpPut("update")]
        public IActionResult Put()
        {
            return Ok("Updated");
        }
        [HttpDelete("delete")]
        public IActionResult Delete()
        {
            return Ok("Deleted");
        }


    }
}
