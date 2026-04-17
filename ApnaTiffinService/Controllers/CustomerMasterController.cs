using ApnaTiffinServices.Model;
using ApnaTiffinService.ApplicationContext;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApnaTiffinService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerMasterController : ControllerBase
    {
        private readonly ApplicationDBContext _context;

        public CustomerMasterController(ApplicationDBContext context)
        {
            _context = context;
        }

        // ================= CREATE =================
        [HttpPost]
        public async Task<IActionResult> Create(CustomerMaster model)
        {
            try
            {
                if (model == null ||
                    string.IsNullOrWhiteSpace(model.FullName) ||
                    string.IsNullOrWhiteSpace(model.Password) ||
                    model.AreaMasterId <= 0)
                {
                    return BadRequest(new
                    {
                        Status = "Fail",
                        Result = "Invalid Data"
                    });
                }

                var areaExists = await _context.AreaMaster
                    .AnyAsync(x => x.id == model.AreaMasterId);

                if (!areaExists)
                {
                    return BadRequest(new
                    {
                        Status = "Fail",
                        Result = "Invalid AreaId"
                    });
                }

                var duplicate = await _context.CustomerMasters
                    .AnyAsync(x => x.ContactNo == model.ContactNo);

                if (duplicate)
                {
                    return Conflict(new
                    {
                        Status = "Fail",
                        Result = "Customer already exists with this ContactNo"
                    });
                }

                model.CreatedAt = DateTime.Now;

                _context.CustomerMasters.Add(model);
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
                var data = await _context.CustomerMasters
                    .Include(x => x.AreaMaster)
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

        // ================= GET BY ID =================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var data = await _context.CustomerMasters
                    .Include(x => x.AreaMaster)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (data == null)
                {
                    return NotFound(new
                    {
                        Status = "Fail",
                        Result = "Customer not found"
                    });
                }

                return Ok(new
                {
                    Status = "OK",
                    Result = data,
                    areas = _context.AreaMaster.ToList()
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
        public async Task<IActionResult> Update(int id, CustomerMaster model)
        {
            try
            {
                var existing = await _context.CustomerMasters.FindAsync(id);

                if (existing == null)
                {
                    return NotFound(new
                    {
                        Status = "Fail",
                        Result = "Customer not found"
                    });
                }

                var areaExists = await _context.AreaMaster
                    .AnyAsync(x => x.id == model.AreaMasterId);

                if (!areaExists)
                {
                    return BadRequest(new
                    {
                        Status = "Fail",
                        Result = "Invalid AreaId"
                    });
                }

                existing.FullName = model.FullName;
                existing.ContactNo = model.ContactNo;
                existing.Address = model.Address;
                existing.Email = model.Email;
                existing.Password = model.Password;
                existing.Alternate = model.Alternate;
                existing.Latitude = model.Latitude;
                existing.Longitude = model.Longitude;
                existing.Status = model.Status;
                existing.AreaMasterId = model.AreaMasterId;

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
                var existing = await _context.CustomerMasters.FindAsync(id);

                if (existing == null)
                {
                    return NotFound(new
                    {
                        Status = "Fail",
                        Result = "Customer not found"
                    });
                }

                _context.CustomerMasters.Remove(existing);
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

        // ================= SIGN IN =================
        [HttpPost("signin")]
        public async Task<IActionResult> SignIn([FromQuery] string username, [FromQuery] string passwd)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(username) ||
                    string.IsNullOrWhiteSpace(passwd))
                {
                    return BadRequest(new
                    {
                        Status = "Fail",
                        Result = "ContactNo and Password required"
                    });
                }

                var customer = await _context.CustomerMasters
                    .Include(x => x.AreaMaster)
                    .FirstOrDefaultAsync(x =>
                        x.Email == username &&
                        x.Password == passwd);

                if (customer == null)
                {
                    return Unauthorized(new
                    {
                        Status = "Fail",
                        Result = "Invalid ContactNo or Password"
                    });
                }

                return Ok(new
                {
                    Status = "OK",
                    Result = new
                    {
                        customer.Id,
                        customer.FullName,
                        customer.ContactNo,
                        customer.Email,
                        customer.Address,
                        customer.Status,
                        Area = customer.AreaMaster?.Name
                    }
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