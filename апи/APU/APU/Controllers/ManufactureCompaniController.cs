using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using APU.Models;
namespace APU.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ManufactureCompaniController : GC<ManufactureCompani>
    {
        public ManufactureCompaniController(AppDbContext context) : base(context) { }    
    }
}
