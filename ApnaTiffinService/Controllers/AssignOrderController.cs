using ApnaTiffinServices.Model;
using ApnaTiffinService.ApplicationContext;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApnaTiffinService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssignOrderController : ControllerBase
    {
        private readonly ApplicationDBContext _context;

        public AssignOrderController(ApplicationDBContext context)
        {
            _context = context;
        }


        public class AssignMultipleOrdersDto
        {
            public int BoyId { get; set; }
            public List<int>? OrderIds { get; set; }
            public string? Remark { get; set; }
        }

        [HttpPost("assign-delivery")] //Done
        public async Task<IActionResult> AssignDelivery(AssignMultipleOrdersDto model)
        {
            try
            {
                if (model == null || model.BoyId <= 0 || model.OrderIds == null || !model.OrderIds.Any())
                {
                    return BadRequest(new
                    {
                        Status = "Fail",
                        Result = "Invalid Data"
                    });
                }

                var deliveryBoyExists = await _context.DeliveryBoys
                    .AnyAsync(x => x.Id == model.BoyId);

                if (!deliveryBoyExists)
                {
                    return BadRequest(new
                    {
                        Status = "Fail",
                        Result = "Delivery Boy not found"
                    });
                }

                var newAssignments = new List<AssignOrder>();
                var updatedAssignments = new List<AssignOrder>();

                foreach (var orderId in model.OrderIds)
                {
                    var orderExists = await _context.OrderSchedules
                        .AnyAsync(x => x.Id == orderId);

                    if (!orderExists) continue;

                    // 🔍 Check existing assignment
                    var existing = await _context.AssignOrders
                        .FirstOrDefaultAsync(x => x.OrderScheduleId == orderId);

                    if (existing != null)
                    {
                        // ❌ SAME DELIVERY BOY → SKIP
                        if (existing.DeliveryBoyId == model.BoyId)
                        {
                            continue;
                        }

                        // 🔄 DIFFERENT DELIVERY BOY → UPDATE
                        existing.DeliveryBoyId = model.BoyId;
                        existing.AssignDate = DateTime.Now;
                        existing.Remark = model.Remark;
                        existing.Status = "Reassigned";

                        updatedAssignments.Add(existing);
                    }
                    else
                    {
                        // 🆕 NEW ASSIGNMENT
                        newAssignments.Add(new AssignOrder
                        {
                            OrderScheduleId = orderId,
                            DeliveryBoyId = model.BoyId,
                            AssignDate = DateTime.Now,
                            CreatedAt = DateTime.Now,
                            Remark = "",
                            Status = "Assign"
                        });
                    }
                }

                // ✅ SAVE NEW
                if (newAssignments.Any())
                    await _context.AssignOrders.AddRangeAsync(newAssignments);

                // ✅ SAVE UPDATE
                if (updatedAssignments.Any())
                    _context.AssignOrders.UpdateRange(updatedAssignments);

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Status = "OK",
                    Result = "Assign Successfully"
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


        // Define this class inside your Models folder or at the bottom of the controller file
        public class DeliveryUpdateDto
        {
            public int AssignOrderId { get; set; }
            public DateTime DeliveredDate { get; set; }
            public string? Remarks { get; set; }
            public string? Status { get; set; }
        }

        // Updated Controller Method
        [HttpPost("set-delivered")]
        public async Task<IActionResult> orderedDelivered([FromBody] DeliveryUpdateDto model)
        {
            try
            {
                // Find the record using the ID from the model
                var data = await _context.AssignOrders.FindAsync(model.AssignOrderId);

                if (data == null)
                {
                    return Ok(new { Result = "Not Found", Status = "Fail", Message = "Order not found." });
                }

                // Update fields
                data.DeliveredDate = model.DeliveredDate;
                data.Remark = model.Remarks;
                data.Status = model.Status; // This handles "Delivered" or "Not Delivered"

                _context.AssignOrders.Update(data);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Result = model.Status,
                    Status = "OK"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Result = ex.Message,
                    Status = "Fail"
                });
            }
        }


        // ================= GET ALL =================
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var data = await _context.AssignOrders
                .Select(o => new
                {
                    assignOrderId = o.Id,
                    deliveryBoy = new
                    {
                        id = o.DeliveryBoy!.Id,
                        fullname = o.DeliveryBoy!.FullName,
                        contactno = o.DeliveryBoy!.ContactNo,
                        alternatecontactno = o.DeliveryBoy!.Alternate
                    },
                    customer = new
                    {
                        o.OrderSchedule!.OrderMaster!.CustomerMaster!.Id,
                        o.OrderSchedule!.OrderMaster!.CustomerMaster!.FullName,
                        o.OrderSchedule!.OrderMaster!.CustomerMaster!.ContactNo,
                        o.OrderSchedule!.OrderMaster!.CustomerMaster!.Email
                    },
                    mealDetail = new
                    {
                        o.OrderSchedule!.ScheduleMaster!.MealMaster!.Price,
                        o.OrderSchedule!.ScheduleMaster!.MealMaster!.MealType
                    },
                    schedule = new
                    {
                        o.OrderSchedule!.ScheduleMaster!.ScheduleDate,
                        o.OrderSchedule!.ScheduleMaster!.Id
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

        [HttpGet("by-deliveryboy/{id}")]
        public async Task<IActionResult> GetAssignOrders(int id)
        {
            try
            {
                // 1. Check if Delivery Boy exists
                var boyExists = await _context.DeliveryBoys.AnyAsync(b => b.Id == id);
                if (!boyExists) return NotFound(new { Status = "Fail", Result = "Delivery Boy not found" });

                // 2. Use Date for comparison (EF Core friendly)
                var today = DateTime.Today;

                var data = await _context.AssignOrders
                    .Where(o => o.DeliveryBoyId == id &&
                                o.OrderSchedule!.ScheduleMaster!.ScheduleDate.Date == today)
                    .Select(o => new
                    {
                        // Unique Assignment ID (Useful for the delivery action)
                        assignmentId = o.Id,
                        orderScheduleId = o.OrderScheduleId,
                        customer = new
                        {
                            o.OrderSchedule!.OrderMaster!.CustomerMaster!.Id,
                            o.OrderSchedule!.OrderMaster!.CustomerMaster!.FullName,
                            o.OrderSchedule!.OrderMaster!.CustomerMaster!.ContactNo,
                            o.OrderSchedule!.OrderMaster!.CustomerMaster!.Email,
                            o.OrderSchedule!.OrderMaster!.CustomerMaster!.Address
                        },
                        mealDetail = new
                        {
                            o.OrderSchedule!.ScheduleMaster!.MealMaster!.Price,
                            o.OrderSchedule!.ScheduleMaster!.MealMaster!.MealType,
                            // Select list directly to avoid heavy nesting
                            mealItems = o.OrderSchedule!.ScheduleMaster!.MealMaster!.MealItems
                                .Select(mi => new
                                {
                                    mi.MenuItem!.Name,
                                    mi.MenuItem!.Description
                                }).ToList()
                        },
                        schedule = new
                        {
                            o.OrderSchedule!.ScheduleMaster!.ScheduleDate,
                            o.OrderSchedule!.ScheduleMaster!.Id
                        },
                        // Optimized delivery check
                        isDelivered =  _context.OrderDelivered.Where(W=> W.AssignOrderId == o.Id).Any(),
                        o.Status,
                        o.DeliveredDate,
                        o.Remark
                    }).Where(o=> o.DeliveredDate == null).ToListAsync();

                return Ok(new { Status = "OK", Result = data });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Status = "Fail", Result = ex.Message });
            }
        }

        [HttpGet("order-delivered/{id}")]
        public async Task<IActionResult> orderDelivered(int id)
        {
            try
            {
                // 1. Check if Delivery Boy exists
                var boyExists = await _context.DeliveryBoys.AnyAsync(b => b.Id == id);
                if (!boyExists) return NotFound(new { Status = "Fail", Result = "Delivery Boy not found" });

                // 2. Use Date for comparison (EF Core friendly)
                var today = DateTime.Today;

                var data = await _context.AssignOrders
                    .Where(o => o.DeliveryBoyId == id &&
                                o.OrderSchedule!.ScheduleMaster!.ScheduleDate.Date == today)
                    .Select(o => new
                    {
                        // Unique Assignment ID (Useful for the delivery action)
                        assignmentId = o.Id,
                        orderScheduleId = o.OrderScheduleId,
                        customer = new
                        {
                            o.OrderSchedule!.OrderMaster!.CustomerMaster!.Id,
                            o.OrderSchedule!.OrderMaster!.CustomerMaster!.FullName,
                            o.OrderSchedule!.OrderMaster!.CustomerMaster!.ContactNo,
                            o.OrderSchedule!.OrderMaster!.CustomerMaster!.Email,
                            o.OrderSchedule!.OrderMaster!.CustomerMaster!.Address
                        },
                        mealDetail = new
                        {
                            o.OrderSchedule!.ScheduleMaster!.MealMaster!.Price,
                            o.OrderSchedule!.ScheduleMaster!.MealMaster!.MealType,
                            // Select list directly to avoid heavy nesting
                            mealItems = o.OrderSchedule!.ScheduleMaster!.MealMaster!.MealItems
                                .Select(mi => new
                                {
                                    mi.MenuItem!.Name,
                                    mi.MenuItem!.Description
                                }).ToList()
                        },
                        schedule = new
                        {
                            o.OrderSchedule!.ScheduleMaster!.ScheduleDate,
                            o.OrderSchedule!.ScheduleMaster!.Id
                        },
                        isDelivered = _context.OrderDelivered.Where(W => W.AssignOrderId == o.Id).Any(),
                        o.Status,
                        o.DeliveredDate
                    }).Where(o => o.Status == "Delivered").ToListAsync();
                return Ok(new { Status = "OK", Result = data });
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
                var data = await _context.AssignOrders
                    .Include(x => x.OrderSchedule)
                    .Include(x => x.DeliveryBoy)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (data == null)
                {
                    return NotFound(new
                    {
                        Status = "Fail",
                        Result = "AssignOrder not found"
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
        public async Task<IActionResult> Update(int id, AssignOrder model)
        {
            try
            {
                var existing = await _context.AssignOrders.FindAsync(id);

                if (existing == null)
                {
                    return NotFound(new
                    {
                        Status = "Fail",
                        Result = "AssignOrder not found"
                    });
                }

                existing.OrderScheduleId = model.OrderScheduleId;
                existing.DeliveryBoyId = model.DeliveryBoyId;
                existing.AssignDate = model.AssignDate;
                existing.DeliveredDate = model.DeliveredDate;
                existing.Remark = model.Remark;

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
                var existing = await _context.AssignOrders.FindAsync(id);

                if (existing == null)
                {
                    return NotFound(new
                    {
                        Status = "Fail",
                        Result = "AssignOrder not found"
                    });
                }

                _context.AssignOrders.Remove(existing);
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