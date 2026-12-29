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
    public class CategoriesController : ODataController
    {
        private readonly ApplicationDbContext _context;

        public CategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [EnableQuery(PageSize = 15, MaxExpansionDepth = 10)]
        public IQueryable<Category> Get()
        {
            return _context.Categories;
        }

        [EnableQuery]
        public SingleResult<Category> Get([FromODataUri] Guid key)
        {
            var result = _context.Categories.Where(c => c.Id == key);
            return SingleResult.Create(result);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Category Category)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _context.Categories.Add(Category);
            await _context.SaveChangesAsync();

            return Created(Category);
        }

        [EnableQuery]
        public async Task<IActionResult> Patch([FromODataUri] Guid key, Delta<Category> Categorie)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existing = await _context.Categories.FindAsync(key);
            if (existing == null)
            {
                return NotFound();
            }

            Categorie.Patch(existing);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CategorieExists(key))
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
            var existing = await _context.Categories.FindAsync(key);
            if (existing == null)
            {
                return NotFound();
            }

            _context.Categories.Remove(existing);
            await _context.SaveChangesAsync();
            return StatusCode(StatusCodes.Status204NoContent);
        }

        private bool CategorieExists(Guid id)
        {
            return _context.Categories.Any(e => e.Id == id);
        }
    }
}