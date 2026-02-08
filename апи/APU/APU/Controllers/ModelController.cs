using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using APU.Models;
namespace APU.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ModelController : GC<Model>
    {
        public ModelController(AppDbContext context) : base(context) { }    
    }
}
