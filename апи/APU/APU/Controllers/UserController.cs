using APU.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace APU.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : GC<User>
    {
        public UserController(AppDbContext context) : base(context) { }
    }
}
