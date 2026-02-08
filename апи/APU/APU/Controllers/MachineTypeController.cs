using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using APU.Models;
namespace APU.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MachineTypeControler : GC<MachineType>
    {
        public MachineTypeControler(AppDbContext context) : base(context) { }    
    }
}
