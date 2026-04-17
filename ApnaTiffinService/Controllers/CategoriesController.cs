using ApnaTiffinServices.Model;
using ApnaTiffinService.ApplicationContext;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApnaTiffinService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ApplicationDBContext _context;
        private readonly IWebHostEnvironment _environment;

        public CategoryController(ApplicationDBContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // ================== CREATE ==================
        [HttpPost]
        public async Task<IActionResult> CreateCategory(Category model)
        {
            try
            {
                if (model == null || string.IsNullOrWhiteSpace(model.Categoryname))
                {
                    return BadRequest(new
                    {
                        Status = "Fail",
                        Result = "Invalid Data"
                    });
                }

                var exists = await _context.Category
                    .AnyAsync(x => x.Categoryname.ToLower() == model.Categoryname.ToLower());

                if (exists)
                {
                    return Conflict(new
                    {
                        Status = "Fail",
                        Result = "Category already exists"
                    });
                }

                if (!string.IsNullOrEmpty(model.base64Data))
                {
                    string imagePath = SaveImage(model.base64Data);
                    model.imageURL = imagePath;
                }

                model.createdAt = DateTime.Now;
                model.updatedAt = DateTime.Now;

                _context.Category.Add(model);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Status = "OK",
                    Result = model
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

        // ================== GET ALL ==================
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var data = await _context.Category.ToListAsync();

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
                var data = await _context.Category.FindAsync(id);

                if (data == null)
                {
                    return NotFound(new
                    {
                        Status = "Fail",
                        Result = "Category not found"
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
        public async Task<IActionResult> UpdateCategory(int id, Category model)
        {
            try
            {
                var existing = await _context.Category.FindAsync(id);

                if (existing == null)
                {
                    return NotFound(new
                    {
                        Status = "Fail",
                        Result = "Category not found"
                    });
                }

                var duplicate = await _context.Category
                    .AnyAsync(x => x.Categoryname.ToLower() == model.Categoryname.ToLower() && x.id != id);

                if (duplicate)
                {
                    return Conflict(new
                    {
                        Status = "Fail",
                        Result = "Category already exists"
                    });
                }

                existing.Categoryname = model.Categoryname;
                existing.updatedAt = DateTime.Now;

                if (!string.IsNullOrEmpty(model.base64Data))
                {
                    string imagePath = SaveImage(model.base64Data);
                    existing.imageURL = imagePath;
                }

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Status = "OK",
                    Result = existing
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

        // ================== DELETE ==================
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            try
            {
                var existing = await _context.Category.FindAsync(id);

                if (existing == null)
                {
                    return NotFound(new
                    {
                        Status = "Fail",
                        Result = "Category not found"
                    });
                }

                _context.Category.Remove(existing);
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

        // ================== IMAGE SAVE METHOD ==================
        private string SaveImage(string base64String)
        {
            string webRootPath = _environment.WebRootPath;

            if (string.IsNullOrEmpty(webRootPath))
            {
                webRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            }

            string folderPath = Path.Combine(webRootPath, "Content", "Images");

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            if (base64String.Contains(","))
            {
                base64String = base64String.Substring(base64String.IndexOf(',') + 1);
            }

            byte[] imageBytes = Convert.FromBase64String(base64String);

            string fileName = Guid.NewGuid().ToString() + ".png";
            string filePath = Path.Combine(folderPath, fileName);

            System.IO.File.WriteAllBytes(filePath, imageBytes);

            return "/Content/Images/" + fileName;
        }
    }
}