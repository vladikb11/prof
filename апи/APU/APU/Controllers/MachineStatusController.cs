using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using APU.Models;
namespace APU.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MachineStatusController : GC<MachineStatus>
    {
        public MachineStatusController(AppDbContext context) : base(context) { }    
    }
}
