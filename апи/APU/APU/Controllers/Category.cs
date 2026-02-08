using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using APU.Models;
namespace APU.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : GC<Category>
    {
        public CategoryController(AppDbContext context) : base(context) { }
    }
}
