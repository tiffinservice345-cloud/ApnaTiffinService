using ApnaTiffinServices.Model;
using ApnaTiffinService.ApplicationContext;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace ApnaTiffinService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CheffMasterController : ControllerBase
    {
        private readonly ApplicationDBContext _context;

        public CheffMasterController(ApplicationDBContext context)
        {
            _context = context;
        }

        // ================= SIGN UP =================
        [HttpPost("SignUp")]
        public async Task<IActionResult> SignUp(CheffMaster model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.email))
                {
                    return BadRequest(new { Status = "Fail", Result = "Email is required" });
                }

                var exists = await _context.CheffMasters
                    .AnyAsync(x => x.email == model.email);

                if (exists)
                {
                    return Conflict(new { Status = "Fail", Result = "Email already registered" });
                }

                // Check Area Exists
                var areaExists = await _context.AreaMaster
                    .AnyAsync(x => x.id == model.AreaMasterId);

                if (!areaExists)
                {
                    return BadRequest(new { Status = "Fail", Result = "Invalid Area" });
                }

                // Auto Generate Password
                string autoPassword = GeneratePassword();
                model.password = autoPassword;

                model.created_at = DateTime.UtcNow;
                model.status = true;

                _context.CheffMasters.Add(model);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Status = "OK",
                    Result = new
                    {
                        model.Id,
                        model.email,
                        Password = autoPassword   // return generated password
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Status = "Fail", Result = ex.Message });
            }
        }

        // ================= SIGN IN =================
        [HttpPost("SignIn")]
        public async Task<IActionResult> SignIn(string email, string password)
        {
            try
            {
                var chef = await _context.CheffMasters
                    .FirstOrDefaultAsync(x => x.email == email && x.password == password);

                if (chef == null)
                {
                    return Unauthorized(new { Status = "Fail", Result = "Invalid credentials" });
                }

                return Ok(new
                {
                    Status = "OK",
                    Result = chef
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Status = "Fail", Result = ex.Message });
            }
        }

        // ================= CHANGE PASSWORD =================
        [HttpPost("ChangePassword")]
        public async Task<IActionResult> ChangePassword(int chefId, string oldPassword, string newPassword)
        {
            try
            {
                var chef = await _context.CheffMasters.FindAsync(chefId);

                if (chef == null)
                    return NotFound(new { Status = "Fail", Result = "Chef not found" });

                if (chef.password != oldPassword)
                    return BadRequest(new { Status = "Fail", Result = "Old password incorrect" });

                chef.password = newPassword;
                chef.updated_at = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return Ok(new { Status = "OK", Result = "Password changed successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Status = "Fail", Result = ex.Message });
            }
        }

        // ================= CHANGE PROFILE =================
        [HttpPut("ChangeProfile/{id}")]
        public async Task<IActionResult> ChangeProfile(int id, CheffMaster model)
        {
            try
            {
                var chef = await _context.CheffMasters.FindAsync(id);

                if (chef == null)
                    return NotFound(new { Status = "Fail", Result = "Chef not found" });

                chef.name = model.name;
                chef.gender = model.gender;
                chef.Dob = model.Dob;
                chef.contact_no = model.contact_no;
                chef.alternate = model.alternate;
                chef.address = model.address;
                chef.City = model.City;
                chef.pin_code = model.pin_code;
                chef.latitude = model.latitude;
                chef.longitude = model.longitude;
                chef.updated_at = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return Ok(new { Status = "OK", Result = chef });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Status = "Fail", Result = ex.Message });
            }
        }

        // ================= CHEF LIST =================
        [HttpGet("CheffList")]
        public async Task<IActionResult> CheffList()
        {
            try
            {
                var list = await _context.CheffMasters
                    .Include(x => x.AreaMaster)
                    .ToListAsync();

                return Ok(new
                {
                    Status = "OK",
                    Result = list
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Status = "Fail", Result = ex.Message });
            }
        }

        // ================= PASSWORD GENERATOR =================
        private string GeneratePassword()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            StringBuilder sb = new StringBuilder();
            Random rnd = new Random();

            for (int i = 0; i < 8; i++)
            {
                sb.Append(chars[rnd.Next(chars.Length)]);
            }

            return sb.ToString();
        }
        // ================= GET PROFILE BY ID =================
        [HttpGet("GetProfile/{id}")]
        public async Task<IActionResult> GetProfile(int id)
        {
            try
            {
                // Humein Area ki details bhi chahiye ho sakti hain profile page par
                var chef = await _context.CheffMasters
                    .Include(x => x.AreaMaster)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (chef == null)
                {
                    return NotFound(new { Status = "Fail", Result = "Chef profile not found" });
                }

                // Security reason se password ko response mein bhejna avoid kar sakte hain
                // chef.password = null; 

                return Ok(new
                {
                    Status = "OK",
                    Result = chef,
                    areas = _context.AreaMaster.ToList()
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Status = "Fail", Result = ex.Message });
            }
        }

        [HttpGet("dashboard-summary/{chefId}")]
        public async Task<IActionResult> GetDashboardSummary(int chefId)
        {
            var today = DateTime.Now.Date;

            // Get all tasks for this chef today
            var todaysTasks = await _context.CheffMenuSelection.Where(x => x.CheffMasterId == chefId && x.CreatedAt.Date == today).ToListAsync();

            // Aggregate data for the cards
            var summary = new
            {
                TotalTasks = todaysTasks.Count,
                PendingTasks = todaysTasks.Count(x => x.Status == false),
                CompletedTasks = todaysTasks.Count(x => x.Status == true),
                // Optional: Get the last 3 activities for a "Recent" mini-list
                RecentActivity = todaysTasks
                    .OrderByDescending(x => x.UpdatedAt ?? x.CreatedAt)
                    .Take(3)
                    .Select(x => new {
                        x.Id,
                        ItemName = _context.MenuItem.FirstOrDefault(m => m.Id == x.MenuItemId)?.Name,
                        x.Status,
                        Time = x.UpdatedAt ?? x.CreatedAt
                    })
            };

            return Ok(summary);
        }
    }
}