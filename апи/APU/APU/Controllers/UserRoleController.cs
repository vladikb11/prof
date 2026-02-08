using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using APU.Models;
namespace APU.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserRoleController : GC<UserRole>
    {
        public UserRoleController(AppDbContext context) : base(context) { }    
    }
}
