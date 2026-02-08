using APU.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace APU.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MachinesController : GC<VendingMachine>
    {
        public MachinesController(AppDbContext context) : base(context) { }
    }
}
