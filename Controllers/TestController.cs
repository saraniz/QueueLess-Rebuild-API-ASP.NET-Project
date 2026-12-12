using Microsoft.AspNetCore.Mvc;

namespace QueueLess.Controllers
{
    [ApiController] // mark this class as the api controller 
    [Route("api/[controller]")] // this define the url pattern...in here use the controller name without the Controller suffix...so it will be api/test

    // Provides useful functionality for building APIs, including methods for returning HTTP responses.
    public class TestController : ControllerBase
    {
        [HttpGet] //specifies this action handle the get requests

        // IActionResult Represents an HTTP action result. It allows you to return different response types and status codes. Ok() return http 200 ok
        public IActionResult GetMessage()
        {
            return Ok("QueueLess API is Working!");
        }
    }
}