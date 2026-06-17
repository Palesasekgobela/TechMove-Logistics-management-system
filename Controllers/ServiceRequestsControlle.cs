using GLMS.API.Data;
using GLMS.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GLMS.API.Controllers
{
    [Route("api/servicerequests")]
    [ApiController]
    //[Authorize]
    public class ServiceRequestsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ServiceRequestsController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var requests =
                await _context.ServiceRequests
                .Include(s => s.Contract)
                .ToListAsync();

            return Ok(requests);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var request =
                await _context.ServiceRequests
                .Include(s => s.Contract)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (request == null)
                return NotFound();

            return Ok(request);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            ServiceRequest request)
        {
            var contract =
                await _context.Contracts.FindAsync(
                    request.ContractId);

            if (contract == null)
                return BadRequest("Invalid contract");

            if (contract.Status == "Expired" ||
                contract.Status == "On Hold")
            {
                return BadRequest(
                    "Contract not allowed");
            }

            request.Status = contract.Status;

            _context.ServiceRequests.Add(request);

            await _context.SaveChangesAsync();

            return Ok(request);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            ServiceRequest request)
        {
            if (id != request.Id)
                return BadRequest();

            _context.Entry(request).State =
                EntityState.Modified;

            await _context.SaveChangesAsync();

            return Ok(request);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(
            int id)
        {
            var request =
                await _context.ServiceRequests
                .FindAsync(id);

            if (request == null)
                return NotFound();

            _context.ServiceRequests.Remove(request);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}