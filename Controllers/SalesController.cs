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
    public class SalesController : ODataController
    {
        private readonly ApplicationDbContext _context;

        public SalesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [EnableQuery(PageSize = 15, MaxExpansionDepth = 10)]
        public IQueryable<Sale> Get()
        {
            return _context.Sales;
        }

        [EnableQuery]
        public SingleResult<Sale> Get([FromODataUri] Guid key)
        {
            var result = _context.Sales.Where(c => c.Id == key);
            return SingleResult.Create(result);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Sale Sale)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _context.Sales.Add(Sale);
            await _context.SaveChangesAsync();

            return Created(Sale);
        }

        [EnableQuery]
        public async Task<IActionResult> Patch([FromODataUri] Guid key, Delta<Sale> Sale)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existing = await _context.Sales.FindAsync(key);
            if (existing == null)
            {
                return NotFound();
            }

            Sale.Patch(existing);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SaleExists(key))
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
            var existing = await _context.Sales.FindAsync(key);
            if (existing == null)
            {
                return NotFound();
            }

            _context.Sales.Remove(existing);
            await _context.SaveChangesAsync();
            return StatusCode(StatusCodes.Status204NoContent);
        }

        private bool SaleExists(Guid id)
        {
            return _context.Sales.Any(e => e.Id == id);
        }
    }
}