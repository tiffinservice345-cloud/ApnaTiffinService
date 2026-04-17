using ApnaTiffinServices.Model;
using ApnaTiffinService.ApplicationContext;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApnaTiffinService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DeliveryBoyController : ControllerBase
    {
        private readonly ApplicationDBContext _context;

        public DeliveryBoyController(ApplicationDBContext context)
        {
            _context = context;
        }

        // ================== CREATE ==================
        [HttpPost]
        public async Task<IActionResult> CreateDeliveryBoy(DeliveryBoy model)
        {
            try
            {
                if (model == null || string.IsNullOrWhiteSpace(model.FullName))
                {
                    return BadRequest(new
                    {
                        Status = "Fail",
                        Result = "Invalid Data"
                    });
                }

                var exists = await _context.DeliveryBoys
                    .AnyAsync(x => x.ContactNo == model.ContactNo);

                if (exists)
                {
                    return Conflict(new
                    {
                        Status = "Fail",
                        Result = "DeliveryBoy already exists"
                    });
                }

                model.CreatedAt = DateTime.Now;
                model.Status = true;

                _context.DeliveryBoys.Add(model);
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
                var data = await _context.DeliveryBoys
                    .Include(x => x.AssignOrders)
                    .Include(x => x.AssignPickUps)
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

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                // Remove .Include to prevent circular reference errors
                var data = await _context.DeliveryBoys
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (data == null)
                {
                    return NotFound(new { Status = "Fail", Result = "DeliveryBoy not found" });
                }

                return Ok(new { Status = "OK", Result = data });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Status = "Fail", Result = ex.Message });
            }
        }

        // ================== LOGIN ==================
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromQuery] string email, [FromQuery] string password)
        {
            var user = await _context.DeliveryBoys
                .FirstOrDefaultAsync(x => x.Email == email && x.Password == password);

            if (user == null)
            {
                return Unauthorized(new { Status = "Fail", Result = "Invalid Email or Password" });
            }

            if (!user.Status)
            {
                return BadRequest(new { Status = "Fail", Result = "Account is inactive. Contact Admin." });
            }

            return Ok(new { Status = "OK", Result = user });
        }

        // ================== UPDATE ==================
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDeliveryBoy(int id, DeliveryBoy model)
        {
            try
            {
                var existing = await _context.DeliveryBoys.FindAsync(id);

                if (existing == null)
                {
                    return NotFound(new
                    {
                        Status = "Fail",
                        Result = "DeliveryBoy not found"
                    });
                }

                existing.FullName = model.FullName;
                existing.LicenseNo = model.LicenseNo;
                existing.LicenseCopy = model.LicenseCopy;
                existing.Address = model.Address;
                existing.ContactNo = model.ContactNo;
                existing.Email = model.Email;
                existing.Alternate = model.Alternate;
                existing.Password = model.Password;
                existing.Status = model.Status;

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

        // ================== CHANGE PASSWORD ==================
        [HttpPost("changepassword")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordModel model)
        {
            try
            {
                var user = await _context.DeliveryBoys.FindAsync(model.Id);
                if (user == null)
                {
                    return NotFound(new { Status = "Fail", Result = "User not found" });
                }

                // Verify old password (Note: In production, use Hashing!)
                if (user.Password != model.OldPassword)
                {
                    return Ok(new { Status = "Fail", Result = "Current password is incorrect" });
                }

                // Update to new password
                user.Password = model.NewPassword;
                await _context.SaveChangesAsync();

                return Ok(new { Status = "OK", Result = "Password updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Status = "Fail", Result = ex.Message });
            }
        }

        // Simple DTO for the request body
        public class ChangePasswordModel
        {
            public int Id { get; set; }
            public string OldPassword { get; set; } = string.Empty;
            public string NewPassword { get; set; } = string.Empty;
        }

        // ================== DELETE ==================
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDeliveryBoy(int id)
        {
            try
            {
                var existing = await _context.DeliveryBoys.FindAsync(id);

                if (existing == null)
                {
                    return NotFound(new
                    {
                        Status = "Fail",
                        Result = "DeliveryBoy not found"
                    });
                }

                _context.DeliveryBoys.Remove(existing);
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



        public class DeliveryBoyDashboardDto
        {
            public int TotalTasks { get; set; }
            public int PendingTasks { get; set; }
            public int DeliveredTasks { get; set; }
            public List<object> RecentTasks { get; set; } // Simplified for example
        }

        [HttpGet("dashboard/{deliveryBoyId}")]
        public async Task<IActionResult> GetDashboardStats(int deliveryBoyId)
        {
            try
            {
                DateTime today = DateTime.Today;

                // 1. Fetch all assignments for this delivery boy for today
                var allTasks = await _context.AssignOrders
                .Include(x => x.OrderSchedule)
                .Include(x => x.OrderSchedule!.ScheduleMaster)
                .ThenInclude(x=> x!.MealMaster)
                .ThenInclude(x=> x!.MealItems)
                .ThenInclude(x => x.MenuItem)
                .Include(x => x.OrderSchedule!.OrderMaster!.CustomerMaster)
                .Where(x => x.DeliveryBoyId == deliveryBoyId && x.OrderSchedule!.ScheduleMaster!.ScheduleDate.Date == today)
                .ToListAsync();

                // 2. Calculate Stats
                var stats = new DeliveryBoyDashboardDto
                {
                    TotalTasks = allTasks.Count,
                    PendingTasks = allTasks.Count(x => x.Status != "Delivered"),
                    DeliveredTasks = allTasks.Count(x => x.Status == "Delivered"),

                    // 3. Get the 5 most recent tasks (Pending first, then by time)
                    RecentTasks = allTasks
                        .OrderBy(x => x.Status == "Delivered") // Pending tasks at top
                        .ThenBy(x => x.Id)
                        .Take(5)
                        .Select(x => new {
                            x.Id,
                            CustomerName = x.OrderSchedule!.OrderMaster!.CustomerMaster!.FullName,
                            x.Status,
                            MealType = x.OrderSchedule!.ScheduleMaster!.MealMaster!.MealType,
                            fooditems = x.OrderSchedule!.ScheduleMaster!.MealMaster!.MealItems!.Select(o=> new
                            {
                                o.MenuItem!.Name
                            }).ToList(),
                            Address = x.OrderSchedule!.OrderMaster!.CustomerMaster.Address
                        }).ToList<object>()
                };

                return Ok(new { Status = "OK", Result = stats });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Status = "Fail", Message = ex.Message });
            }
        }

    }
}