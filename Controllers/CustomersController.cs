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
    public class CustomersController : ODataController
    {
        private readonly ApplicationDbContext _context;

        public CustomersController(ApplicationDbContext context)
        {
            _context = context;
        }

        [EnableQuery(PageSize = 15, MaxExpansionDepth = 10)]
        public IQueryable<Customer> Get()
        {
            return _context.Customers;
        }

        [EnableQuery]
        public SingleResult<Customer> Get([FromODataUri] Guid key)
        {
            var result = _context.Customers.Where(c => c.Id == key);
            return SingleResult.Create(result);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Customer Customer)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _context.Customers.Add(Customer);
            await _context.SaveChangesAsync();

            return Created(Customer);
        }

        [EnableQuery]
        public async Task<IActionResult> Patch([FromODataUri] Guid key, Delta<Customer> Customer)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existing = await _context.Customers.FindAsync(key);
            if (existing == null)
            {
                return NotFound();
            }

            Customer.Patch(existing);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CustomerExists(key))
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
            var existing = await _context.Customers.FindAsync(key);
            if (existing == null)
            {
                return NotFound();
            }

            _context.Customers.Remove(existing);
            await _context.SaveChangesAsync();
            return StatusCode(StatusCodes.Status204NoContent);
        }

        private bool CustomerExists(Guid id)
        {
            return _context.Customers.Any(e => e.Id == id);
        }
    }
}