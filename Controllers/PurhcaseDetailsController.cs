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
    public class PurchaseDetailsController : ODataController
    {
        private readonly ApplicationDbContext _context;

        public PurchaseDetailsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [EnableQuery(PageSize = 15, MaxExpansionDepth = 10)]
        public IQueryable<PurchaseDetail> Get()
        {
            return _context.PurchaseDetails;
        }

        [EnableQuery]
        public SingleResult<PurchaseDetail> Get([FromODataUri] Guid key)
        {
            var result = _context.PurchaseDetails.Where(c => c.Id == key);
            return SingleResult.Create(result);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PurchaseDetail PurchaseDetail)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _context.PurchaseDetails.Add(PurchaseDetail);
            await _context.SaveChangesAsync();

            return Created(PurchaseDetail);
        }

        [EnableQuery]
        public async Task<IActionResult> Patch([FromODataUri] Guid key, Delta<PurchaseDetail> PurchaseDetail)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existing = await _context.PurchaseDetails.FindAsync(key);
            if (existing == null)
            {
                return NotFound();
            }

            PurchaseDetail.Patch(existing);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PurchaseDetailExists(key))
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
            var existing = await _context.PurchaseDetails.FindAsync(key);
            if (existing == null)
            {
                return NotFound();
            }

            _context.PurchaseDetails.Remove(existing);
            await _context.SaveChangesAsync();
            return StatusCode(StatusCodes.Status204NoContent);
        }

        private bool PurchaseDetailExists(Guid id)
        {
            return _context.PurchaseDetails.Any(e => e.Id == id);
        }
    }
}