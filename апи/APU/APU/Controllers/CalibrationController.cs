using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using APU.Models;
namespace APU.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CalibratuonController : GC<Calibration>
    {
        public CalibratuonController(AppDbContext context) : base(context) { }    
    }
}
