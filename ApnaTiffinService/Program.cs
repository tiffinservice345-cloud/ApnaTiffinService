using ApnaTiffinService.ApplicationContext;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// ================= ADD SERVICES =================

builder.Services.AddControllers();

// 🔥 ADD SWAGGER
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // This prevents the infinite loop by ignoring the circular reference
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;

        // Optional: Keep names as they are in C# (PascalCase) or use camelCase (default)
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
    });

// ================= CORS CONFIG =================

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

// ================= DB CONTEXT =================

builder.Services.AddDbContext<ApplicationDBContext>(options =>
    options.UseSqlServer(
        "Data Source=apnatiffin.cn62q6e8yukm.ap-south-1.rds.amazonaws.com;Initial Catalog=DabhoiwadTiffinServiceDB;Persist Security Info=True;User ID=admin;Password=chand_2026;Trust Server Certificate=True"
    ));

var app = builder.Build();


// ================= HTTP PIPELINE =================

if (app.Environment.IsDevelopment())
{
    // 🔥 ENABLE SWAGGER
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();