using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using APU.Models;
namespace APU.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountriCOntroller : GC<Countri>
    {
        public CountriCOntroller(AppDbContext context) : base(context) { }    
    }
}
