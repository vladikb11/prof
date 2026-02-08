using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using APU.Models;
namespace APU.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrandController : GC<Brand>
    {
        public BrandController(AppDbContext context) : base(context) { }    
    }
}
