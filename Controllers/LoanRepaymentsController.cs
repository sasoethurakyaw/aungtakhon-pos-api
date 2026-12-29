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
    public class LoanRepaymentsController : ODataController
    {
        private readonly ApplicationDbContext _context;

        public LoanRepaymentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [EnableQuery(PageSize = 15, MaxExpansionDepth = 10)]
        public IQueryable<LoanRepayment> Get()
        {
            return _context.LoanRepayments;
        }

        [EnableQuery]
        public SingleResult<LoanRepayment> Get([FromODataUri] Guid key)
        {
            var result = _context.LoanRepayments.Where(c => c.Id == key);
            return SingleResult.Create(result);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] LoanRepayment LoanRepayment)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _context.LoanRepayments.Add(LoanRepayment);
            await _context.SaveChangesAsync();

            return Created(LoanRepayment);
        }

        [EnableQuery]
        public async Task<IActionResult> Patch([FromODataUri] Guid key, Delta<LoanRepayment> LoanRepayment)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existing = await _context.LoanRepayments.FindAsync(key);
            if (existing == null)
            {
                return NotFound();
            }

            LoanRepayment.Patch(existing);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!LoanRepaymentExists(key))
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
            var existing = await _context.LoanRepayments.FindAsync(key);
            if (existing == null)
            {
                return NotFound();
            }

            _context.LoanRepayments.Remove(existing);
            await _context.SaveChangesAsync();
            return StatusCode(StatusCodes.Status204NoContent);
        }

        private bool LoanRepaymentExists(Guid id)
        {
            return _context.LoanRepayments.Any(e => e.Id == id);
        }
    }
}