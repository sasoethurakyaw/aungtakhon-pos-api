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
    public class LoansController : ODataController
    {
        private readonly ApplicationDbContext _context;

        public LoansController(ApplicationDbContext context)
        {
            _context = context;
        }

        [EnableQuery(PageSize = 15, MaxExpansionDepth = 10)]
        public IQueryable<Loan> Get()
        {
            return _context.Loans;
        }

        [EnableQuery]
        public SingleResult<Loan> Get([FromODataUri] Guid key)
        {
            var result = _context.Loans.Where(c => c.Id == key);
            return SingleResult.Create(result);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Loan Loan)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _context.Loans.Add(Loan);
            await _context.SaveChangesAsync();

            return Created(Loan);
        }

        [EnableQuery]
        public async Task<IActionResult> Patch([FromODataUri] Guid key, Delta<Loan> Loan)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existing = await _context.Loans.FindAsync(key);
            if (existing == null)
            {
                return NotFound();
            }

            Loan.Patch(existing);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!LoanExists(key))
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
            var existing = await _context.Loans.FindAsync(key);
            if (existing == null)
            {
                return NotFound();
            }

            _context.Loans.Remove(existing);
            await _context.SaveChangesAsync();
            return StatusCode(StatusCodes.Status204NoContent);
        }

        private bool LoanExists(Guid id)
        {
            return _context.Loans.Any(e => e.Id == id);
        }
    }
}