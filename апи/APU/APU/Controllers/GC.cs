using APU.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APU.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GC<T> : ControllerBase where T : class
    {
        protected readonly AppDbContext _context;
        public GC(AppDbContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<T>>> Get()
            => await _context.Set<T>().ToListAsync();


        [HttpGet("{id}")]
        public async Task<ActionResult<T>> Get(int id)
            => await _context.Set<T>().FindAsync(id) ?? (ActionResult<T>)NotFound();

        [HttpPost]
        public async Task<ActionResult<T>> Post(T entity)
        {
            _context.Set<T>().Add(entity);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new {id = GetId (entity)}, entity);

        }
        [HttpPut("{id}")]
        public async Task<ActionResult<T>> Put(int id, T entity)
        {
            if (id!=GetId(entity)) return BadRequest();
            _context.Entry(entity).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }                                                               
        [HttpDelete("{id}")]
        public async Task<ActionResult<T>> Delet(int id)
        {
            var entity = await _context.Set<T>().FindAsync(id);
            if (entity == null) return NotFound();
            _context.Set<T>().Remove(entity);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        private int GetId (T entity) => (int)typeof(T).GetProperties().First(p  => p.Name.EndsWith("id")).GetValue(entity);
    }
}
