using ApnaTiffinService.ApplicationContext;
using ApnaTiffinServices.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApnaTiffinServices.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssignPickUpPhotoController : ControllerBase
    {
        private readonly ApplicationDBContext _context;

        public AssignPickUpPhotoController(ApplicationDBContext context)
        {
            _context = context;
        }

        // ✅ GET ALL
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _context.AssignPickUpPhotos
                .Include(x => x.AssignPickUp)
                .ToListAsync();

            return Ok(data);
        }

        // ✅ GET BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _context.AssignPickUpPhotos
                .Include(x => x.AssignPickUp)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (data == null)
                return NotFound("Photo not found");

            return Ok(data);
        }

        // ✅ POST (Create Photo)
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AssignPickUpPhoto model)
        {
            // Check FK exists
            var assignPickUpExists = await _context.AssignPickUps
                .AnyAsync(x => x.Id == model.AssignPickUpId);

            if (!assignPickUpExists)
                return BadRequest("Invalid AssignPickUpId");

            model.UploadedAt = DateTime.Now;

            _context.AssignPickUpPhotos.Add(model);
            await _context.SaveChangesAsync();

            return Ok(model);
        }

        // ✅ PUT (Update Photo)
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] AssignPickUpPhoto model)
        {
            var existing = await _context.AssignPickUpPhotos.FindAsync(id);

            if (existing == null)
                return NotFound("Photo not found");

            existing.AssignPickUpId = model.AssignPickUpId;
            existing.ImageUrl = model.ImageUrl;

            await _context.SaveChangesAsync();

            return Ok(existing);
        }

        // ✅ DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _context.AssignPickUpPhotos.FindAsync(id);

            if (existing == null)
                return NotFound("Photo not found");

            _context.AssignPickUpPhotos.Remove(existing);
            await _context.SaveChangesAsync();

            return Ok("Deleted successfully");
        }
    }
}