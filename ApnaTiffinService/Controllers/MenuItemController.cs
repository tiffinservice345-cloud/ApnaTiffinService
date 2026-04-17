using ApnaTiffinServices.Model;
using ApnaTiffinService.ApplicationContext;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApnaTiffinService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuItemController : ControllerBase
    {
        private readonly ApplicationDBContext _context;
        private readonly IWebHostEnvironment _environment;

        public MenuItemController(ApplicationDBContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // ================== CREATE ==================
        [HttpPost]
        public async Task<IActionResult> CreateMenuItem(MenuItem model)
        {
            try
            {
                if (model == null || string.IsNullOrWhiteSpace(model.Name))
                {
                    return BadRequest(new { Status = "Fail", Result = "Invalid Data" });
                }

                // 🔹 1. Process Image if base64Data is present
                if (!string.IsNullOrEmpty(model.base64Data))
                {
                    try
                    {
                        // Define path: wwwroot/Content/Food
                        string folderPath = Path.Combine(_environment.WebRootPath, "Content", "Food");

                        // Ensure directory exists
                        if (!Directory.Exists(folderPath))
                            Directory.CreateDirectory(folderPath);

                        // Generate unique filename using GUID
                        string fileName = Guid.NewGuid().ToString() + ".png";
                        string filePath = Path.Combine(folderPath, fileName);

                        // Clean the base64 string (remove data:image/png;base64, if present)
                        var base64String = model.base64Data.Contains(",")
                            ? model.base64Data.Split(',')[1]
                            : model.base64Data;

                        // Convert and Save
                        byte[] imageBytes = Convert.FromBase64String(base64String);
                        await System.IO.File.WriteAllBytesAsync(filePath, imageBytes);

                        // Store the relative URL in the database
                        model.imageURL = $"/Content/Food/{fileName}";
                    }
                    catch (Exception ex)
                    {
                        return BadRequest(new { Status = "Fail", Result = "Image upload failed: " + ex.Message });
                    }
                }

                // 🔹 2. Check Category exists
                var categoryExists = await _context.Category.AnyAsync(x => x.id == model.CategoryId);
                if (!categoryExists)
                {
                    return BadRequest(new { Status = "Fail", Result = "Invalid CategoryId" });
                }

                // 🔹 3. Duplicate Name Check
                var exists = await _context.MenuItem.AnyAsync(x => x.Name.ToLower() == model.Name.ToLower());
                if (exists)
                {
                    return Conflict(new { Status = "Fail", Result = "MenuItem already exists" });
                }

                model.CreatedAt = DateTime.Now;
                model.UpdatedAt = DateTime.Now;

                _context.MenuItem.Add(model);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Status = "OK",
                    Result = model
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Status = "Fail", Result = ex.Message });
            }
        }

        // ================== GET ALL ==================
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var data = await _context.MenuItem
                    .Include(x => x.Category)
                    .ToListAsync();

                return Ok(new
                {
                    Status = "OK",
                    Result = data
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Status = "Fail",
                    Result = ex.Message
                });
            }
        }

        // ================== GET BY ID ==================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var data = await _context.MenuItem
                    .Include(x => x.Category)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (data == null)
                {
                    return NotFound(new
                    {
                        Status = "Fail",
                        Result = "MenuItem not found"
                    });
                }

                return Ok(new
                {
                    Status = "OK",
                    Result = data
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Status = "Fail",
                    Result = ex.Message
                });
            }
        }

        // ================== UPDATE ==================
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMenuItem(int id, MenuItem model)
        {
            try
            {
                var existing = await _context.MenuItem.FindAsync(id);

                if (existing == null)
                {
                    return NotFound(new { Status = "Fail", Result = "MenuItem not found" });
                }

                // 🔹 1. Check for Duplicate Name
                var duplicate = await _context.MenuItem
                    .AnyAsync(x => x.Name.ToLower() == model.Name.ToLower() && x.Id != id);

                if (duplicate)
                {
                    return Conflict(new { Status = "Fail", Result = "MenuItem already exists" });
                }

                // 🔹 2. Handle Image Update
                if (!string.IsNullOrEmpty(model.base64Data))
                {
                    // Define paths
                    string folderPath = Path.Combine(_environment.WebRootPath, "Content", "Food");
                    if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                    // Delete old image if it exists
                    if (!string.IsNullOrEmpty(existing.imageURL))
                    {
                        string oldPath = Path.Combine(_environment.WebRootPath, existing.imageURL.TrimStart('/'));
                        if (System.IO.File.Exists(oldPath))
                        {
                            System.IO.File.Delete(oldPath);
                        }
                    }

                    // Save new image
                    string fileName = Guid.NewGuid().ToString() + ".png";
                    string filePath = Path.Combine(folderPath, fileName);

                    var base64String = model.base64Data.Contains(",")
                        ? model.base64Data.Split(',')[1]
                        : model.base64Data;

                    byte[] imageBytes = Convert.FromBase64String(base64String);
                    await System.IO.File.WriteAllBytesAsync(filePath, imageBytes);

                    // Update URL to new file
                    existing.imageURL = $"/Content/Food/{fileName}";
                }
                // If no new base64Data is provided, we just keep existing.imageURL as is.

                // 🔹 3. Update Other Fields
                existing.CategoryId = model.CategoryId;
                existing.Name = model.Name;
                existing.Description = model.Description;
                existing.Price = model.Price;
                existing.BaseMealPrice = model.BaseMealPrice;
                existing.isVeg = model.isVeg;
                existing.isAvailable = model.isAvailable;
                existing.UpdatedAt = DateTime.Now;

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Status = "OK",
                    Result = existing
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Status = "Fail", Result = ex.Message });
            }
        }

        // ================== DELETE ==================
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMenuItem(int id)
        {
            try
            {
                var existing = await _context.MenuItem.FindAsync(id);

                if (existing == null)
                {
                    return NotFound(new
                    {
                        Status = "Fail",
                        Result = "MenuItem not found"
                    });
                }

                _context.MenuItem.Remove(existing);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Status = "OK",
                    Result = "Deleted Successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Status = "Fail",
                    Result = ex.Message
                });
            }
        }
    }
}