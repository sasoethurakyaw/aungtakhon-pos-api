using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Deltas;
using Microsoft.AspNetCore.OData.Formatter;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Results;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.EntityFrameworkCore;
using AungTaKhonPOSAPI.Data;
using AungTaKhonPOSAPI.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace moov_api.Controllers
{
    public class InterestAccrualsController : ODataController
    {
        private readonly ApplicationDbContext _context;

        public InterestAccrualsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [EnableQuery(PageSize = 15, MaxExpansionDepth = 10)]
        public IQueryable<InterestAccrual> Get()
        {
            return _context.InterestAccruals;
        }

        [EnableQuery]
        public SingleResult<InterestAccrual> Get([FromODataUri] Guid key)
        {
            var result = _context.InterestAccruals.Where(c => c.Id == key);
            return SingleResult.Create(result);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] InterestAccrual InterestAccrual)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _context.InterestAccruals.Add(InterestAccrual);
            await _context.SaveChangesAsync();

            return Created(InterestAccrual);
        }

        [EnableQuery]
        public async Task<IActionResult> Patch([FromODataUri] Guid key, Delta<InterestAccrual> InterestAccrual)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existing = await _context.InterestAccruals.FindAsync(key);
            if (existing == null)
            {
                return NotFound();
            }

            InterestAccrual.Patch(existing);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!InterestAccrualExists(key))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return Updated(existing);
        }

        [EnableQuery]
        public async Task<IActionResult> Delete([FromODataUri] Guid key)
        {
            var existing = await _context.InterestAccruals.FindAsync(key);
            if (existing == null)
            {
                return NotFound();
            }

            _context.InterestAccruals.Remove(existing);
            await _context.SaveChangesAsync();
            return StatusCode(StatusCodes.Status204NoContent);
        }

        private bool InterestAccrualExists(Guid id)
        {
            return _context.InterestAccruals.Any(e => e.Id == id);
        }
    }
}