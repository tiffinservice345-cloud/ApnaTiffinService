using ApnaTiffinService.ApplicationContext;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApnaTiffinService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportController : ControllerBase
    {
        private readonly ApplicationDBContext _context;

        public ReportController(ApplicationDBContext context)
        {
            _context = context;
        }

        [HttpGet("orders")]
        public async Task<IActionResult> GetOrderReport([FromQuery] DateTime dateFrom, DateTime dateTo)
        {
            try
            {
                var data = await _context.OrderMasters.Where(o=> o.CreatedAt.Date >= dateFrom.Date && o.CreatedAt.Date <= dateTo)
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

        [HttpGet("assign-orders")]
        public async Task<IActionResult> GetAssignOrders([FromQuery] DateTime dateFrom, DateTime dateTo)
        {
            try
            {
                var data = await _context.AssignOrders
                .Where(o=> o.AssignDate!.Value.Date >= dateFrom && o.AssignDate!.Value.Date <= dateTo)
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

        [HttpGet("assign-task")]
        public async Task<IActionResult> GetAssignTask([FromQuery] DateTime dateFrom, DateTime dateTo)
        {
            var data = await _context.CheffMenuSelection.Where(o=> o.CreatedAt.Date >= dateFrom.Date && o.CreatedAt.Date <= dateTo)
                .Include(x => x.CheffMaster)
                .Include(x => x.MenuItem)
                .Select(x => new
                {
                    x.Id,
                    ChefName = x.CheffMaster!.name,
                    ChefEmail = x.CheffMaster!.email,
                    MenuItemName = x.MenuItem!.Name,
                    x.Quantity,
                    x.PreparationNote,
                    x.Status,
                    x.CreatedAt.Date
                })
                .ToListAsync();

            return Ok(data);
        }

        [HttpGet("delivered-order")]
        public async Task<IActionResult> GetDeliveredOrderd([FromQuery] DateTime dateFrom, DateTime dateTo)
        {

            var listData = await (from B in _context.AssignOrders 
                            join C in _context.OrderSchedules on B.OrderScheduleId equals C.Id
                            join D in _context.scheduleMasters on C.ScheduleMasterId equals D.Id
                            select new
                            {
                                B.DeliveredDate,
                                customer = new 
                                {
                                    C.OrderMaster!.CustomerMaster!.FullName,
                                    C.OrderMaster!.CustomerMaster!.ContactNo,
                                    C.OrderMaster!.CustomerMaster!.Address,
                                    C.OrderMaster!.CustomerMaster!.AreaMaster!.Name
                                },
                                deliveryboy = new
                                {
                                    B.DeliveryBoy!.FullName,
                                    B.DeliveryBoy!.ContactNo
                                },
                                meals = D.MealMaster!.MealItems!.Select(o=> new
                                {
                                    o.MenuItem!.Name,
                                    o.MenuItem!.isVeg
                                }).ToList(),
                                mealPrice = D.MealMaster!.Price
                            }).Where(o => o.DeliveredDate!.Value.Date >= dateFrom.Date && o.DeliveredDate!.Value.Date <= dateTo).ToListAsync();

            

            return Ok(new { Status = "OK", Result = listData });
        }

        //Pie Chart
        [HttpGet("max-task")]
        public async Task<IActionResult> GetAll()
        {

            var listData = await _context.CheffMasters.Select(o => new
            {
                Qty = o.CheffMenuSelections.Sum(S=> S.Quantity),
                o.name,
                o.contact_no,
                o.address,
                //rest of all you need to show put it here
            }).ToListAsync();

            return Ok(new { Status = "OK", Result = listData });
        }

        //Pie Chart
        [HttpGet("heigest-menu-ordered")]
        public async Task<IActionResult> menuOrdered()
        {
            var listData = await _context.MenuItem.Select(o => new
            {
                sum = o.CheffMenuSelections.Sum(o=> o.Quantity),
                o.Name,
                o.isAvailable,
                o.isVeg,
                o.imageURL
            }).ToListAsync();

            return Ok(new { Status = "OK", Result = listData });
        }

        //Bar Chart
        [HttpGet("monthly-sales")]
        public async Task<IActionResult> GetMonthlySales(string dateFrom)
        {
            try
            {
                // 1. Extract the year from the dateFrom string (e.g., "2026-03-01")
                // If dateFrom is null or invalid, it defaults to the current year
                int year;
                if (DateTime.TryParse(dateFrom, out DateTime parsedDate))
                {
                    year = parsedDate.Year;
                }
                else
                {
                    year = DateTime.Now.Year;
                }

                // Safety Check: Ensure year is not 0 (which causes the DateTime crash)
                if (year < 1) year = DateTime.Now.Year;

                var data = await _context.OrderMasters
                    .Where(o => o.CreatedAt.Year == year)
                    .GroupBy(o => o.CreatedAt.Month)
                    .Select(g => new
                    {
                        MonthNumber = g.Key,
                        TotalSales = g.Sum(x => x.AmountTotal)
                    })
                    .ToListAsync();

                // 2. Map 1-12 to Month Names
                var result = Enumerable.Range(1, 12).Select(month => new
                {
                    // Now 'year' is guaranteed to be a valid number (e.g., 2026)
                    Month = new DateTime(year, month, 1).ToString("MMM"),
                    TotalSales = data.FirstOrDefault(x => x.MonthNumber == month)?.TotalSales ?? 0
                });

                return Ok(new
                {
                    Status = "OK",
                    Result = result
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

        [HttpGet("delivery-boy-summary")]
        public async Task<IActionResult> DeliveryBoySummary()
        {
            try
            {
                var data = await _context.AssignOrders
                    .Where(a => a.DeliveredDate != null) // ✅ Only delivered
                    .GroupBy(a => new
                    {
                        a.DeliveryBoyId,
                        a.DeliveryBoy!.FullName
                    })
                    .Select(g => new
                    {
                        DeliveryBoyId = g.Key.DeliveryBoyId,
                        DeliveryBoyName = g.Key.FullName,
                        DeliveredOrders = g.Count()
                    })
                    .OrderByDescending(x => x.DeliveredOrders)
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






    }
}
