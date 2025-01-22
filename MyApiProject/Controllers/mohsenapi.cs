using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MyApiProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class mohsenapi : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Ceci est une nouvelle API !");
        }

        [HttpPost]
        public IActionResult Post([FromBody] string value)
        {
            return Ok($"Valeur reçue : {value}");
        }
    
}
}
