using ApnaTiffinService.ApplicationContext;
using ApnaTiffinService.Model;
using ApnaTiffinServices.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class MealMasterController : ControllerBase
{
    private readonly ApplicationDBContext _context;

    public MealMasterController(ApplicationDBContext context)
    {
        _context = context;
    }

    // ==============================
    // ✅ GET ALL
    // ==============================
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _context.MealMasters
            .Include(x => x.MealItems)
            .ThenInclude(mi => mi.MenuItem)
            .Select(x => new
            {
                x.Id,
                x.MealType,
                x.Price,
                x.CostPrice,
                x.CreatedAt,

                Items = x.MealItems.Select(i => new
                {
                    i.Id,
                    i.MenuItemId,
                    MenuName = i.MenuItem!.Name
                })
            })
            .ToListAsync();

        return Ok(data);
    }

    // ==============================
    // ✅ GET BY ID
    // ==============================
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var data = await _context.MealMasters
            .Where(x => x.Id == id)
            .Include(x => x.MealItems)
                .ThenInclude(mi => mi.MenuItem)
            .Select(x => new
            {
                x.Id,
                x.MealType,
                x.Price,
                x.CostPrice,
                x.CreatedAt,

                Items = x.MealItems.Select(i => new
                {
                    i.Id,
                    i.MenuItemId,
                    MenuName = i.MenuItem!.Name
                })
            })
            .FirstOrDefaultAsync();

        if (data == null)
            return NotFound("Meal not found");

        return Ok(data);
    }

    // ==============================
    // ✅ CREATE (Multiple Menu Items)
    // ==============================
    [HttpPost]
    public async Task<IActionResult> Create(MealMaster model)
    {
        model.CreatedAt = DateTime.Now;

        await _context.MealMasters.AddAsync(model);
        await _context.SaveChangesAsync();

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Meal created successfully",
            mealId = model.Id
        });
    }

    // ==============================
    // ✅ UPDATE
    // ==============================
    [HttpPut("{id}")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] MealMaster model)
    {
        // 1. Existing record fetch karein (Dishes/Items ke saath)
        // ID base search ho raha hai, toh ID change hone ka sawal hi nahi uthta
        var existingMeal = await _context.MealMasters
            .Include(x => x.MealItems)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (existingMeal == null)
            return NotFound("Meal record not found");

        // 2. Sirf Content Fields Update karein (ID ko touch nahi karna)
        existingMeal.MealType = model.MealType;
        existingMeal.Price = model.Price;
        existingMeal.CostPrice = model.CostPrice;
        // CreatedAt ko update na karein agar aapko original date save rakhni hai

        // 3. Purane linked Items (Dishes) ko delete karein
        if (existingMeal.MealItems != null && existingMeal.MealItems.Any())
        {
            _context.MealItems.RemoveRange(existingMeal.MealItems);
        }

        // 4. Naye Items add karein jo frontend se checkboxes ke through aaye hain
        if (model.MealItems != null)
        {
            foreach (var item in model.MealItems)
            {
                existingMeal.MealItems.Add(new MealItems
                {
                    // Yahan hum existingMeal.Id use karenge jo database se aayi hai
                    MealMasterId = existingMeal.Id,
                    MenuItemId = item.MenuItemId
                });
            }
        }

        try
        {
            // 5. Save changes - EF Core sirf unhi columns ko update karega jo badle hain
            await _context.SaveChangesAsync();
            return Ok(new { message = "Meal updated successfully", id = existingMeal.Id });
        }
        catch (Exception ex)
        {
            return BadRequest("Update failed: " + ex.InnerException?.Message ?? ex.Message);
        }
    }

    // ==============================
    // ✅ DELETE
    // ==============================
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var meal = await _context.MealMasters
            .Include(x => x.MealItems)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (meal == null)
            return NotFound("Meal not found");

        _context.MealItems.RemoveRange(meal.MealItems);
        _context.MealMasters.Remove(meal);

        await _context.SaveChangesAsync();

        return Ok("Meal deleted successfully");
    }
}