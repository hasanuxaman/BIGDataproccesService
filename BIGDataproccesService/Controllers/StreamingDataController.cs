using BIGDataproccesService.Models;
using Dapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace BIGDataproccesService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StreamingDataController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        public StreamingDataController(ApplicationDbContext context, IConfiguration configuration) 
        { 
            _context = context;
            _configuration = configuration;
        }
        [HttpGet("StreamData")]
        public async IAsyncEnumerable<Companies> GetStreamedData()
        {
            await foreach (var company in _context.Companies.AsNoTracking().AsAsyncEnumerable())
            {
                yield return company;
            }
        }
        //[HttpGet("GetAllCompanies")]
        //public async Task<IActionResult> GetAllCompanies()
        //{
        //    using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
        //    var data = await connection.QueryAsync<Company>("SELECT * FROM Companies WITH (NOLOCK)");
        //    return Ok(data);
        //}


        [HttpGet("GetAllCompaniesWithDapper")]
        public async Task<IActionResult> GetAllCompany()
        {
            using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
            using var command = connection.CreateCommand();
            var data = await connection.QueryAsync<Companies>("Select * from Companies with (NOLock)");
            return Ok(data);
        }
    }
}
