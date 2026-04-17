using ApnaTiffinService.ApplicationContext;
using ApnaTiffinServices.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApnaTiffinService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ScheduleController : ControllerBase
    {
        private readonly ApplicationDBContext _context;

        public ScheduleController(ApplicationDBContext context)
        {
            _context = context;
        }

        // ================= CREATE =================
        [HttpPost]
        public async Task<IActionResult> Create(List<ScheduleMaster> model)
        {
            try
            {
                await _context.ScheduleMasters.AddRangeAsync(model);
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

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var data = await _context.ScheduleMasters
                    .Select(s => new
                    {
                        s.Id,
                        s.ScheduleDate,
                        s.Price,
                        s.CreatedAt,

                        Meal = new
                        {
                            s.MealMaster!.Id,
                            s.MealMaster.MealType,
                            s.MealMaster.Price,

                            MealItems = s.MealMaster.MealItems.Select(mi => new
                            {
                                mi.Id,
                                mi.MenuItemId,
                                Name = mi.MenuItem!.Name,
                                Description = mi.MenuItem.Description
                            })
                        }
                    })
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

        [HttpGet("ShowMealSchedule")]
        public async Task<IActionResult> userMealSchedule()
        {
            try
            {
                var data = await _context.ScheduleMasters.Where(o=> o.ScheduleDate.Date > DateTime.Today.Date)
                    .Select(s => new
                    {
                        s.Id,
                        s.ScheduleDate,
                        s.Price,
                        s.CreatedAt,

                        Meal = new
                        {
                            s.MealMaster!.Id,
                            s.MealMaster.MealType,
                            s.MealMaster.Price,

                            MealItems = s.MealMaster.MealItems.Select(mi => new
                            {
                                mi.Id,
                                mi.MenuItemId,
                                Name = mi.MenuItem!.Name,
                                Description = mi.MenuItem.Description
                            })
                        }
                    }).ToListAsync();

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
                var data = await _context.ScheduleMasters
                    .Include(x => x.MealMaster)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (data == null)
                {
                    return NotFound(new
                    {
                        Status = "Fail",
                        Result = "Schedule not found"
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
        public async Task<IActionResult> Update(int id, ScheduleMaster model)
        {
            try
            {
                var existing = await _context.ScheduleMasters.FindAsync(id);

                if (existing == null)
                {
                    return NotFound(new
                    {
                        Status = "Fail",
                        Result = "Schedule not found"
                    });
                }

                existing.ScheduleDate = model.ScheduleDate;
                existing.Price = model.Price;
                existing.MealMasterId = model.MealMasterId;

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
                var existing = await _context.ScheduleMasters.FindAsync(id);

                if (existing == null)
                {
                    return NotFound(new
                    {
                        Status = "Fail",
                        Result = "Schedule not found"
                    });
                }

                _context.ScheduleMasters.Remove(existing);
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