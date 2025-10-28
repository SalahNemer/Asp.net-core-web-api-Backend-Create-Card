using CreateCard.DBContext;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CreateCard.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly Dbcontext _dbcontext;
        public StudentController(Dbcontext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        [HttpGet]
        public IActionResult get()
        {
            return Ok(_dbcontext.Students);
        }

    }
}
