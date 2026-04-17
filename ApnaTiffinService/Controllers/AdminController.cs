using ApnaTiffinServices.Model;
using ApnaTiffinService.ApplicationContext;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApnaTiffinService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly ApplicationDBContext _context;

        public AdminController(ApplicationDBContext context)
        {
            _context = context;
        }

        // ================= CREATE =================
        [HttpPost]
        public async Task<IActionResult> Create(Admin model)
        {
            try
            {
                if (model == null ||
                    string.IsNullOrWhiteSpace(model.Name) ||
                    string.IsNullOrWhiteSpace(model.Email) ||
                    string.IsNullOrWhiteSpace(model.Password))
                {
                    return BadRequest(new
                    {
                        Status = "Fail",
                        Result = "Invalid Data"
                    });
                }

                var exists = await _context.Admins
                    .AnyAsync(x => x.Email.ToLower() == model.Email.ToLower());

                if (exists)
                {
                    return Conflict(new
                    {
                        Status = "Fail",
                        Result = "Email already exists"
                    });
                }

                model.CreatedAt = DateTime.Now;

                _context.Admins.Add(model);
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
                var data = await _context.Admins.ToListAsync();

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
                var data = await _context.Admins.FindAsync(id);

                if (data == null)
                {
                    return NotFound(new
                    {
                        Status = "Fail",
                        Result = "Admin not found"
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
        public async Task<IActionResult> Update(int id, Admin model)
        {
            try
            {
                var existing = await _context.Admins.FindAsync(id);

                if (existing == null)
                {
                    return NotFound(new
                    {
                        Status = "Fail",
                        Result = "Admin not found"
                    });
                }

                var duplicate = await _context.Admins
                    .AnyAsync(x => x.Email.ToLower() == model.Email.ToLower() && x.Id != id);

                if (duplicate)
                {
                    return Conflict(new
                    {
                        Status = "Fail",
                        Result = "Email already exists"
                    });
                }

                existing.Name = model.Name;
                existing.Email = model.Email;
                existing.ContactNo = model.ContactNo;
                existing.Password = model.Password;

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
                var existing = await _context.Admins.FindAsync(id);

                if (existing == null)
                {
                    return NotFound(new
                    {
                        Status = "Fail",
                        Result = "Admin not found"
                    });
                }

                _context.Admins.Remove(existing);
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
        public async Task<IActionResult> SignIn(AdminLoginDTO model)
        {
            try
            {
                var data = await _context.Admins.ToListAsync();
                var admin = await _context.Admins.FirstOrDefaultAsync(x => x.Email == model.Email && x.Password == model.Password);

                if (admin == null)
                {
                    return Unauthorized(new
                    {
                        Status = "Fail",
                        Result = "Invalid Email or Password"
                    });
                }

                return Ok(new
                {
                    Status = "OK",
                    Result = new
                    {
                        admin.Id,
                        admin.Name,
                        admin.Email,
                        admin.ContactNo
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
        // ================= CHANGE PASSWORD =================
        [HttpPost("changepassword")]
        public async Task<IActionResult> ChangePassword(ChangePasswordDTO model)
        {
            try
            {
                var admin = await _context.Admins.FindAsync(model.AdminId);

                if (admin == null)
                {
                    return NotFound(new
                    {
                        Status = "Fail",
                        Result = "Admin not found"
                    });
                }

                if (admin.Password != model.OldPassword)
                {
                    return BadRequest(new
                    {
                        Status = "Fail",
                        Result = "Old password is incorrect"
                    });
                }

                admin.Password = model.NewPassword;
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Status = "OK",
                    Result = "Password changed successfully"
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
        // ================= FORGOT PASSWORD =================
        [HttpPost("forgotpassword")]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDTO model)
        {
            try
            {
                var admin = await _context.Admins
                    .FirstOrDefaultAsync(x => x.Email.ToLower() == model.Email.ToLower());

                if (admin == null)
                {
                    return NotFound(new
                    {
                        Status = "Fail",
                        Result = "Email not found"
                    });
                }

                admin.Password = model.NewPassword;
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Status = "OK",
                    Result = "Password reset successfully"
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