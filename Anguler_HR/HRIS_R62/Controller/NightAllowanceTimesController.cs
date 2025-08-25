using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HRIS_R62.Models;
using HRIS_R62.Models.Attendance_Required;

namespace HRIS_R62.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class NightAllowanceTimesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public NightAllowanceTimesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/NightAllowanceTimes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<NightAllowanceTime>>> GetNightAllowanceTimes()
        {
            return await _context.NightAllowanceTimes.ToListAsync();
        }

        // GET: api/NightAllowanceTimes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<NightAllowanceTime>> GetNightAllowanceTime(string id)
        {
            var nightAllowanceTime = await _context.NightAllowanceTimes.FindAsync(id);

            if (nightAllowanceTime == null)
            {
                return NotFound();
            }

            return nightAllowanceTime;
        }

        // PUT: api/NightAllowanceTimes/5
        
        [HttpPut("{id}")]
        public async Task<IActionResult> PutNightAllowanceTime(string id, NightAllowanceTime nightAllowanceTime)
        {
            if (id != nightAllowanceTime.NightAllowanceTimeID)
            {
                return BadRequest();
            }

            _context.Entry(nightAllowanceTime).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!NightAllowanceTimeExists(id))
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

        // POST: api/NightAllowanceTimes
        // To protect from overposting attacks, see
        [HttpPost]
        public async Task<ActionResult<NightAllowanceTime>> PostNightAllowanceTime(NightAllowanceTime nightAllowanceTime)
        {
            _context.NightAllowanceTimes.Add(nightAllowanceTime);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (NightAllowanceTimeExists(nightAllowanceTime.NightAllowanceTimeID))
                {
                    return Conflict();
                }
                else
                {
                    throw;
                }
            }

            return CreatedAtAction("GetNightAllowanceTime", new { id = nightAllowanceTime.NightAllowanceTimeID }, nightAllowanceTime);
        }

        // DELETE: api/NightAllowanceTimes/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNightAllowanceTime(string id)
        {
            var nightAllowanceTime = await _context.NightAllowanceTimes.FindAsync(id);
            if (nightAllowanceTime == null)
            {
                return NotFound();
            }

            _context.NightAllowanceTimes.Remove(nightAllowanceTime);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool NightAllowanceTimeExists(string id)
        {
            return _context.NightAllowanceTimes.Any(e => e.NightAllowanceTimeID == id);
        }
    }
}
