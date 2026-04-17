using ApnaTiffinServices.Model;
using ApnaTiffinService.ApplicationContext;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Formatters;

namespace ApnaTiffinService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderMasterController : ControllerBase
    {
        private readonly ApplicationDBContext _context;

        public OrderMasterController(ApplicationDBContext context)
        {
            _context = context;
        }


        [HttpGet("customer-orders/{Id}")]
        public async Task<IActionResult> getOrders(int Id) {
            try
            {
                var data = await _context.OrderSchedules.Select(o => new
                {
                    o.Id,
                    o.OrderMaster!.CustomerMasterId,
                    o.ScheduleMaster,
                    mealItems = o.ScheduleMaster!.MealMaster!.MealItems!.Select(S=> new
                    {
                        S.MenuItem!.Name
                    }),
                    orderAssign = _context.AssignOrders!.Where(S=> S.OrderScheduleId == o.Id)
                    .Select(S=> new
                    {
                        S.Status,
                        S.DeliveredDate
                    }).ToList()
                }).Where(o=> o.CustomerMasterId == Id).ToListAsync();

                return Ok(new
                {
                    Status = "OK",
                    Result = data

                });
            }
            catch (Exception ex) {
                return BadRequest(new
                {
                    Status = "Fail",
                    Result = ex.Message

                });
            }
        }




        // ================= CREATE =================
        [HttpPost]
        public async Task<IActionResult> Create(OrderMaster model)
        {
            try
            {
                if (model == null ||
                    model.CustomerMasterId <= 0 ||
                    model.AmountTotal <= 0)
                {
                    return BadRequest(new
                    {
                        Status = "Fail",
                        Result = "Invalid Data"
                    });
                }

                var customerExists = await _context.CustomerMasters
                    .AnyAsync(x => x.Id == model.CustomerMasterId);

                if (!customerExists)
                {
                    return BadRequest(new
                    {
                        Status = "Fail",
                        Result = "Invalid CustomerMasterId"
                    });
                }

                model.CreatedAt = DateTime.Now;

                _context.OrderMasters.Add(model);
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
        [HttpGet("upcomming-orders")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var data = await _context.OrderMasters
                    .Select(o => new
                    {
                        o.Id,
                        o.AmountTotal,
                        o.NoOfSchedules,
                        o.DeliveryAddress,
                        o.ContactNo,
                        o.ContactPerson,
                        o.Latitude,
                        o.Longitude,
                        o.PaymentType,
                        o.References,
                        o.CreatedAt,
                        Customer = new
                        {
                            o.CustomerMaster!.Id,
                            o.CustomerMaster!.FullName,
                            o.CustomerMaster!.Email,
                            o.CustomerMaster!.ContactNo,
                            o.CustomerMaster!.Address
                        },
                        OrderSchedules = o.OrderSchedules.Select(s => new
                        {
                            s.Id,
                            s.ScheduleMasterId,
                            s.Amount,

                            Schedule = new
                            {
                                s.ScheduleMaster!.Id,
                                s.ScheduleMaster!.ScheduleDate.Date,

                                Meal = new
                                {
                                    s.ScheduleMaster!.MealMaster!.Id,
                                    s.ScheduleMaster!.MealMaster!.MealType,

                                    MealItems = s.ScheduleMaster!.MealMaster!.MealItems
                                        .Select(mi => new
                                        {
                                            mi.Id,
                                            mi.MenuItem!.Name,
                                            mi.MenuItem!.Description
                                        })
                                }
                            }
                        })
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

        [HttpGet("schedule-wise")]
        public async Task<IActionResult> schedulewise()
        {
            try
            {
                var data = await _context.scheduleMasters
                .Select(o => new
                {
                    ScheduleId = o.Id,
                    o.MealMaster,
                    o.ScheduleDate,
                    o.Price,
                    orders = o.ordersSchedule.Count(),

                    MealItems = o.MealMaster!.MealItems.Select(M => new
                    {
                        M.MenuItem
                    })
                })
                .Where(o => o.ScheduleDate.Date > DateTime.Now.Date)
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

        [HttpGet("todays-schedule")]
        public async Task<IActionResult> todaysschedule()
        {
            try
            {
                var data = await _context.scheduleMasters
                .Select(o => new
                {
                    ScheduleId = o.Id,
                    o.MealMaster,
                    o.ScheduleDate,
                    o.Price,
                    orders = o.ordersSchedule.Count(),

                    MealItems = o.MealMaster!.MealItems.Select(M => new
                    {
                        M.MenuItem
                    })
                }).Where(o => o.ScheduleDate.Date == DateTime.Now.Date).ToListAsync();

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

        [HttpGet("orders/schedule/{id}")]
        public async Task<IActionResult> getById(int id) // Ensure parameter name matches route {id}
        {
            try
            {
                var scheduleData = await _context.scheduleMasters
                    .Where(o => o.Id == id) // Filter first for performance
                    .Select(o => new
                    {
                        o.Id,
                        o.ScheduleDate,
                        o.Price,
                        // Projecting MealMaster properties directly
                        MealMaster = new
                        {
                            o.MealMaster!.Id,
                            o.MealMaster.MealType,
                            o.MealMaster.Price
                        },
                        mealItems = o.MealMaster!.MealItems!.Select(S => new
                        {
                            S.MenuItem!.Name,
                            S.MenuItem!.Id
                        }).ToList(),
                        orders = o.ordersSchedule.Select(S => new
                        {
                            OrderScheduleId = S.Id, // Fixed typo: OrderShcheduleId -> OrderScheduleId
                            S.OrderMaster!.CustomerMaster,
                            S.Amount,
                            // FIX: Use FirstOrDefault() if one boy per order, or ToList() for multiple
                            assignedTo = _context.AssignOrders
                                .Where(A => A.OrderScheduleId == S.Id)
                                .Select(D => new
                                {
                                    D.DeliveryBoy!.Id,
                                    D.DeliveryBoy.FullName,
                                    D.DeliveryBoy.ContactNo
                                }).FirstOrDefault() // This resolves the IQueryable vs List conflict
                        }).ToList()
                    }).FirstOrDefaultAsync();

                if (scheduleData == null) return NotFound(new { Status = "Fail", Result = "Schedule not found" });

                return Ok(new
                {
                    Status = "OK",
                    Result = scheduleData
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Status = "Fail", Result = ex.Message });
            }
        }

        // ================= GET BY ID =================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var data = await _context.OrderMasters
                    .Include(o => o.OrderSchedules)
                    .Include(o => o.CustomerMaster)
                    .Where(o => o.Id == id)
                    .Select(o => new
                    {
                        o.Id,
                        o.AmountTotal,
                        o.NoOfSchedules,
                        o.DeliveryAddress,
                        o.ContactNo,
                        o.ContactPerson,
                        o.Latitude,
                        o.Longitude,
                        o.PaymentType,
                        o.References,
                        o.CreatedAt,
                        Customer = new
                        {
                            o.CustomerMaster!.Id,
                            o.CustomerMaster!.FullName,
                            o.CustomerMaster.Email,
                            o.CustomerMaster!.ContactNo,
                            o.CustomerMaster!.Address
                        },
                        OrderSchedules = o.OrderSchedules.Select(s => new
                        {
                            s.Id,
                            s.Amount,
                            s.ScheduleMaster,
                            s.MealMaster
                        })
                    })
                    .FirstOrDefaultAsync();

                if (data == null)
                {
                    return NotFound(new
                    {
                        Status = "Fail",
                        Result = "Order not found"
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
        public async Task<IActionResult> Update(int id, OrderMaster model)
        {
            try
            {
                var existing = await _context.OrderMasters.FindAsync(id);

                if (existing == null)
                {
                    return NotFound(new
                    {
                        Status = "Fail",
                        Result = "Order not found"
                    });
                }

                var customerExists = await _context.CustomerMasters
                    .AnyAsync(x => x.Id == model.CustomerMasterId);

                if (!customerExists)
                {
                    return BadRequest(new
                    {
                        Status = "Fail",
                        Result = "Invalid CustomerMasterId"
                    });
                }

                existing.CustomerMasterId = model.CustomerMasterId;
                existing.AmountTotal = model.AmountTotal;
                existing.NoOfSchedules = model.NoOfSchedules;
                existing.DeliveryAddress = model.DeliveryAddress;
                existing.ContactNo = model.ContactNo;
                existing.ContactPerson = model.ContactPerson;
                existing.Latitude = model.Latitude;
                existing.Longitude = model.Longitude;
                existing.PaymentType = model.PaymentType;
                existing.References = model.References;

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
                var existing = await _context.OrderMasters.FindAsync(id);

                if (existing == null)
                {
                    return NotFound(new
                    {
                        Status = "Fail",
                        Result = "Order not found"
                    });
                }

                _context.OrderMasters.Remove(existing);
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