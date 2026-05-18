using GLMS.Data;
using GLMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GLMS.Controllers
{
    public class ContractsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ContractsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =========================
        // INDEX + SEARCH/FILTER
        // =========================
        public async Task<IActionResult> Index(
            string searchStatus,
            DateTime? startDate,
            DateTime? endDate)
        {
            var contracts = _context.Contracts
                .Include(c => c.Client)
                .AsQueryable();

            // Filter by Status
            if (!string.IsNullOrEmpty(searchStatus))
            {
                contracts = contracts.Where(c =>
                    c.Status == searchStatus);
            }

            // Filter by Start Date
            if (startDate.HasValue)
            {
                contracts = contracts.Where(c =>
                    c.StartDate >= startDate.Value);
            }

            // Filter by End Date
            if (endDate.HasValue)
            {
                contracts = contracts.Where(c =>
                    c.EndDate <= endDate.Value);
            }

            return View(await contracts.ToListAsync());
        }

        // =========================
        // DETAILS
        // =========================
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contract = await _context.Contracts
                .Include(c => c.Client)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (contract == null)
            {
                return NotFound();
            }

            return View(contract);
        }

        // =========================
        // CREATE GET
        // =========================
        public IActionResult Create()
        {
            ViewData["ClientId"] =
                new SelectList(_context.Clients,
                               "Id",
                               "Name");

            return View();
        }

        // =========================
        // CREATE POST
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Contract contract)
        {
            if (!ModelState.IsValid)
            {
                ViewData["ClientId"] =
                    new SelectList(_context.Clients,
                                   "Id",
                                   "Name",
                                   contract.ClientId);

                return View(contract);
            }

            // FILE VALIDATION
            if (contract.AgreementFile != null)
            {
                var extension =
                    Path.GetExtension(contract.AgreementFile.FileName)
                    .ToLower();

                if (extension != ".pdf")
                {
                    ModelState.AddModelError("",
                        "Only PDF files are allowed.");

                    ViewData["ClientId"] =
                        new SelectList(_context.Clients,
                                       "Id",
                                       "Name",
                                       contract.ClientId);

                    return View(contract);
                }

                // CREATE FOLDER
                string uploadFolder =
                    Path.Combine(Directory.GetCurrentDirectory(),
                                 "wwwroot/uploads");

                if (!Directory.Exists(uploadFolder))
                {
                    Directory.CreateDirectory(uploadFolder);
                }

                // UNIQUE FILE NAME
                string fileName =
                    Guid.NewGuid().ToString() +
                    Path.GetExtension(contract.AgreementFile.FileName);

                string filePath =
                    Path.Combine(uploadFolder, fileName);

                // SAVE FILE
                using (var stream =
                    new FileStream(filePath, FileMode.Create))
                {
                    await contract.AgreementFile.CopyToAsync(stream);
                }

                contract.AgreementFilePath =
                    "/uploads/" + fileName;
            }

            _context.Contracts.Add(contract);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // =========================
        // EDIT GET
        // =========================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contract =
                await _context.Contracts.FindAsync(id);

            if (contract == null)
            {
                return NotFound();
            }

            ViewData["ClientId"] =
                new SelectList(_context.Clients,
                               "Id",
                               "Name",
                               contract.ClientId);

            return View(contract);
        }

        // =========================
        // EDIT POST
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            Contract contract)
        {
            if (id != contract.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                ViewData["ClientId"] =
                    new SelectList(_context.Clients,
                                   "Id",
                                   "Name",
                                   contract.ClientId);

                return View(contract);
            }

            try
            {
                // GET EXISTING CONTRACT
                var existingContract =
                    await _context.Contracts
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (existingContract == null)
                {
                    return NotFound();
                }

                // KEEP OLD FILE
                contract.AgreementFilePath =
                    existingContract.AgreementFilePath;

                // HANDLE NEW FILE
                if (contract.AgreementFile != null)
                {
                    var extension =
                        Path.GetExtension(contract.AgreementFile.FileName)
                        .ToLower();

                    if (extension != ".pdf")
                    {
                        ModelState.AddModelError("",
                            "Only PDF files are allowed.");

                        return View(contract);
                    }

                    string uploadFolder =
                        Path.Combine(Directory.GetCurrentDirectory(),
                                     "wwwroot/uploads");

                    if (!Directory.Exists(uploadFolder))
                    {
                        Directory.CreateDirectory(uploadFolder);
                    }

                    string fileName =
                        Guid.NewGuid().ToString() +
                        Path.GetExtension(contract.AgreementFile.FileName);

                    string filePath =
                        Path.Combine(uploadFolder, fileName);

                    using (var stream =
                        new FileStream(filePath, FileMode.Create))
                    {
                        await contract.AgreementFile.CopyToAsync(stream);
                    }

                    contract.AgreementFilePath =
                        "/uploads/" + fileName;
                }

                _context.Update(contract);

                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ContractExists(contract.Id))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // =========================
        // DELETE GET
        // =========================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contract = await _context.Contracts
                .Include(c => c.Client)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (contract == null)
            {
                return NotFound();
            }

            return View(contract);
        }

        // =========================
        // DELETE POST
        // =========================
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var contract =
                await _context.Contracts.FindAsync(id);

            if (contract != null)
            {
                _context.Contracts.Remove(contract);
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // =========================
        // EXISTS
        // =========================
        private bool ContractExists(int id)
        {
            return _context.Contracts.Any(e => e.Id == id);
        }
    }
}