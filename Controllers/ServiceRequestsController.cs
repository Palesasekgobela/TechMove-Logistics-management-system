using GLMS.Data;
using GLMS.Models;
using GLMS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GLMS.Controllers
{
    public class ServiceRequestsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly CurrencyService _currencyService;

        public ServiceRequestsController(
            ApplicationDbContext context,
            CurrencyService currencyService)
        {
            _context = context;
            _currencyService = currencyService;
        }

       
     
        private void LoadContractsDropDown(int? selectedId = null)
        {
            var contracts = _context.Contracts
                .Select(c => new
                {
                    c.Id,
                    c.Status,
                    ClientName = c.Client.Name
                })
                .ToList();

            ViewBag.ContractId = new SelectList(
                contracts.Select(c => new
                {
                    c.Id,
                    ContractLabel = "Contract " + c.Id + " - " + c.ClientName

                }),
                "Id",
                "ContractLabel",
                selectedId
            );

            
            ViewBag.ContractsData = contracts;
        }

        // GET: ServiceRequests
        public async Task<IActionResult> Index()
        {
            var requests = await _context.ServiceRequests
                .Include(s => s.Contract)
                .ThenInclude(c => c.Client)
                .ToListAsync();

            return View(requests);
        }

        // GET: ServiceRequests/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var serviceRequest = await _context.ServiceRequests
                .Include(s => s.Contract)
                .ThenInclude(c => c.Client)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (serviceRequest == null) return NotFound();

            return View(serviceRequest);
        }

        // GET: ServiceRequests/Create
        public IActionResult Create()
        {
            LoadContractsDropDown();
            return View();
        }

        // POST: ServiceRequests/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ServiceRequest serviceRequest)
        {
            var contract = await _context.Contracts
                .FirstOrDefaultAsync(c => c.Id == serviceRequest.ContractId);

            if (contract == null)
            {
                ModelState.AddModelError("", "Selected contract does not exist.");
            }
            else if (contract.Status == "Expired" || contract.Status == "On Hold")
            {
                ModelState.AddModelError("",
                    $"Cannot create service request. Contract is {contract.Status}.");
            }

            if (!ModelState.IsValid)
            {
                LoadContractsDropDown(serviceRequest.ContractId);
                return View(serviceRequest);
            }

            serviceRequest.Status = contract.Status;

            decimal rate = await _currencyService.GetExchangeRate();
            serviceRequest.Cost = serviceRequest.USDAmount * rate;

            _context.ServiceRequests.Add(serviceRequest);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: ServiceRequests/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var serviceRequest = await _context.ServiceRequests.FindAsync(id);

            if (serviceRequest == null) return NotFound();

            LoadContractsDropDown(serviceRequest.ContractId);

            return View(serviceRequest);
        }

        // POST: ServiceRequests/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ServiceRequest model)
        {
            if (id != model.Id) return NotFound();

            var contract = await _context.Contracts
                .FirstOrDefaultAsync(c => c.Id == model.ContractId);

            if (contract == null)
            {
                ModelState.AddModelError("", "Selected contract does not exist.");
            }
            else if (contract.Status == "Expired" || contract.Status == "On Hold")
            {
                ModelState.AddModelError("",
                    $"Cannot update service request. Contract is {contract.Status}.");
            }

            if (!ModelState.IsValid)
            {
                LoadContractsDropDown(model.ContractId);
                return View(model);
            }

            var existing = await _context.ServiceRequests.FindAsync(id);

            if (existing == null) return NotFound();

            existing.ContractId = model.ContractId;
            existing.Description = model.Description;
            existing.USDAmount = model.USDAmount;
            existing.Status = contract.Status;

            decimal rate = await _currencyService.GetExchangeRate();
            existing.Cost = model.USDAmount * rate;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: ServiceRequests/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var request = await _context.ServiceRequests
                .Include(s => s.Contract)
                .ThenInclude(c => c.Client)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (request == null) return NotFound();

            return View(request);
        }

        // POST: ServiceRequests/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var request = await _context.ServiceRequests.FindAsync(id);

            if (request != null)
            {
                _context.ServiceRequests.Remove(request);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}