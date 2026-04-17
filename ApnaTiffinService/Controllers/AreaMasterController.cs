using ApnaTiffinServices.Model;
using ApnaTiffinService.ApplicationContext;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApnaTiffinService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AreaMasterController : ControllerBase
    {
        private readonly ApplicationDBContext _context;

        public AreaMasterController(ApplicationDBContext context)
        {
            _context = context;
        }

        // ================= CREATE =================
        [HttpPost]
        public async Task<IActionResult> Create(AreaMaster model)
        {
            try
            {
                if (model == null || string.IsNullOrWhiteSpace(model.Name))
                {
                    return BadRequest(new
                    {
                        Status = "Fail",
                        Result = "Invalid Data"
                    });
                }

                var exists = await _context.AreaMaster
                    .AnyAsync(x => x.Name.ToLower() == model.Name.ToLower());

                if (exists)
                {
                    return Conflict(new
                    {
                        Status = "Fail",
                        Result = "Area already exists"
                    });
                }

                _context.AreaMaster.Add(model);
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

        // ================= GET ALL =================
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var data = await _context.AreaMaster.ToListAsync();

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

        // ================= GET BY ID =================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var data = await _context.AreaMaster.FindAsync(id);

                if (data == null)
                {
                    return NotFound(new
                    {
                        Status = "Fail",
                        Result = "Area not found"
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

        // ================= UPDATE =================
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, AreaMaster model)
        {
            try
            {
                var existing = await _context.AreaMaster.FindAsync(id);

                if (existing == null)
                {
                    return NotFound(new
                    {
                        Status = "Fail",
                        Result = "Area not found"
                    });
                }

                var duplicate = await _context.AreaMaster
                    .AnyAsync(x => x.Name.ToLower() == model.Name.ToLower() && x.id != id);

                if (duplicate)
                {
                    return Conflict(new
                    {
                        Status = "Fail",
                        Result = "Area already exists"
                    });
                }

                existing.Name = model.Name;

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

        // ================= DELETE =================
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var existing = await _context.AreaMaster.FindAsync(id);

                if (existing == null)
                {
                    return NotFound(new
                    {
                        Status = "Fail",
                        Result = "Area not found"
                    });
                }

                _context.AreaMaster.Remove(existing);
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