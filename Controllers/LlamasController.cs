using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LamasAPI.Models;

namespace LamasAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LlamasController : ControllerBase
    {
        private readonly LamaDbContext _context;

        public LlamasController(LamaDbContext context)
        {
            _context = context;
        }

        // GET: api/Llamas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Llama>>> GetLlamas()
        {
            return await _context.Llamas.ToListAsync();
        }

        // GET: api/Llamas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Llama>> GetLlama(int id)
        {
            var llama = await _context.Llamas.FindAsync(id);

            if (llama == null)
            {
                return NotFound();
            }

            return llama;
        }

        // PUT: api/Llamas/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutLlama(int id, Llama llama)
        {
            if (id != llama.Id)
            {
                return BadRequest();
            }

            _context.Entry(llama).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!LlamaExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Llamas
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Llama>> PostLlama(Llama llama)
        {
            _context.Llamas.Add(llama);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetLlama", new { id = llama.Id }, llama);
        }

        // DELETE: api/Llamas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLlama(int id)
        {
            var llama = await _context.Llamas.FindAsync(id);
            if (llama == null)
            {
                return NotFound();
            }

            _context.Llamas.Remove(llama);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool LlamaExists(int id)
        {
            return _context.Llamas.Any(e => e.Id == id);
        }
    }
}
