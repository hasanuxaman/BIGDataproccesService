using BIGDataproccesService.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BIGDataproccesService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaginationController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public PaginationController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpGet("GetPagedData")]
        public async Task<IActionResult> GetPagedData(int page = 1, int pageSize=100)
        {

            var skip = (page - 1) * pageSize;
            var data= await _context.Companies.OrderBy(c => c.Id)
                .Skip(skip)
                .Take(pageSize)
                .AsNoTracking()
                .ToListAsync();
            return Ok(data);

        }

    }
}
