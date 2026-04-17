using ApnaTiffinService.ApplicationContext;
using ApnaTiffinServices.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApnaTiffinServices.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CheffMenuSelectionController : ControllerBase
    {
        private readonly ApplicationDBContext _context;

        public CheffMenuSelectionController(ApplicationDBContext context)
        {
            _context = context;
        }

        
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CheffMenuSelection model)
        {
            // Check CheffMaster exists
            var cheffExists = await _context.CheffMasters
                .AnyAsync(x => x.Id == model.CheffMasterId);

            if (!cheffExists)
                return BadRequest("Invalid CheffMasterId");

            // Check MenuItem exists
            var menuItemExists = await _context.MenuItem
                .AnyAsync(x => x.Id == model.MenuItemId);

            if (!menuItemExists)
                return BadRequest("Invalid MenuItemId");

            model.CreatedAt = DateTime.Now;

            _context.CheffMenuSelection.Add(model);
            await _context.SaveChangesAsync();

            return Ok(model);
        }

        // ✅ GET ALL
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _context.CheffMenuSelection
                .Include(x => x.CheffMaster)
                .Include(x => x.MenuItem)
                .Select(x => new
                {
                    x.Id,
                    ChefName = x.CheffMaster!.name,
                    ChefEmail = x.CheffMaster!.email,
                    MenuItemName = x.MenuItem!.Name,
                    x.Quantity,
                    x.PreparationNote,
                    x.Status
                })
                .ToListAsync();

            return Ok(data);
        }

        [HttpGet("todays-task")]
        public async Task<IActionResult> GetTodaysTask()
        {
            var data = await _context.CheffMenuSelection.Where(o=> o.CreatedAt.Date == DateTime.Now.Date)
                .Include(x => x.CheffMaster)
                .Include(x => x.MenuItem)
                .Select(x => new
                {
                    x.Id,
                    ChefName = x.CheffMaster!.name,
                    ChefEmail = x.CheffMaster!.email,
                    MenuItemName = x.MenuItem!.Name,
                    x.Quantity,
                    x.PreparationNote,
                    x.Status
                })
                .ToListAsync();

            return Ok(data);
        }

        [HttpGet("cheff-task/{Id}")]
        public async Task<IActionResult> showTask(int Id)
        {
            var data = await _context.CheffMenuSelection
                .Where(o=> o.CheffMasterId == Id)
                .Include(x => x.CheffMaster)
                .Include(x => x.MenuItem)
                .Select(x => new
                {
                    x.Id,
                    MenuItemName = x.MenuItem!.Name,
                    x.Quantity,
                    x.PreparationNote,
                    x.Status
                }).ToListAsync();

            return Ok(data);
        }

        [HttpGet("cheff-history/{Id}")]
        public async Task<IActionResult> showHistory(int Id)
        {
            var data = await _context.CheffMenuSelection
                .Where(o => o.CheffMasterId == Id)
                .Include(x => x.MenuItem)
                .Select(x => new
                {
                    x.Id,
                    MenuItemName = x.MenuItem!.Name,
                    x.Quantity,
                    x.PreparationNote,
                    x.Status,
                    x.CreatedAt,
                    x.UpdatedAt
                }).ToListAsync();

            return Ok(data);
        }

        [HttpGet("cheff-task/todays/{Id}")]
        public async Task<IActionResult> showTodaysTask(int Id)
        {
            var data = await _context.CheffMenuSelection
                .Where(o => o.CheffMasterId == Id && o.CreatedAt.Date == DateTime.Now.Date)
                .Include(x => x.CheffMaster)
                .Include(x => x.MenuItem)
                .Select(x => new
                {
                    x.Id,
                    MenuItemName = x.MenuItem!.Name,
                    x.Quantity,
                    x.PreparationNote,
                    x.Status
                }).ToListAsync();

            return Ok(data);
        }

        // ✅ GET BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _context.CheffMenuSelection
                .Include(x => x.CheffMaster)
                .Include(x => x.MenuItem)
                .Where(x => x.Id == id)
                .Select(x => new
                {
                    x.Id,
                    ChefId = x.CheffMasterId,
                    ChefName = x.CheffMaster!.name,
                    ChefEmail = x.CheffMaster.email,
                    MenuItemId = x.MenuItemId,
                    MenuItemName = x.MenuItem!.Name,
                    x.Quantity,
                    x.PreparationNote,
                    x.Status,
                    x.CreatedAt,
                    x.UpdatedAt
                })
                .FirstOrDefaultAsync();

            if (data == null)
                return NotFound("Cheff Menu Selection not found");

            return Ok(data);
        }

        // ✅ UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CheffMenuSelection model)
        {
            var existing = await _context.CheffMenuSelection.FindAsync(id);

            if (existing == null)
                return NotFound("Cheff Menu Selection not found");

            existing.CheffMasterId = model.CheffMasterId;
            existing.MenuItemId = model.MenuItemId;
            existing.Quantity = model.Quantity;
            existing.PreparationNote = model.PreparationNote;
            existing.Status = model.Status;
            existing.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(existing);
        }


        [HttpPut("change-status/{id}/{status}")]
        public async Task<IActionResult> Update(int id, Boolean status)
        {
            var existing = await _context.CheffMenuSelection.FindAsync(id);

            if (existing == null)
                return NotFound("Cheff Menu Selection not found");

            existing.Status = status;
            existing.UpdatedAt = DateTime.Now;

            _context.CheffMenuSelection.Update(existing);
            await _context.SaveChangesAsync();
            return Ok(new
            {
                Status = "OK",
                Result = "Save Successfully"
            });
        }

        // ✅ DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _context.CheffMenuSelection.FindAsync(id);

            if (existing == null)
                return NotFound("Cheff Menu Selection not found");

            _context.CheffMenuSelection.Remove(existing);
            await _context.SaveChangesAsync();

            return Ok("Deleted successfully");
        }

        // ✅ GET DASHBOARD SUMMARY DATA
        
    }
}