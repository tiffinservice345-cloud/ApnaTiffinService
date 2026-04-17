using ApnaTiffinService.Model;
using ApnaTiffinServices.Model;
using Microsoft.EntityFrameworkCore;

namespace ApnaTiffinService.ApplicationContext
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options)
        {
            
        }

        public DbSet<Admin> Admins { get; set; }
        public DbSet<Category> Category { get; set; }
        public DbSet<MenuItem> MenuItem { get; set; }
        public DbSet<AreaMaster> AreaMaster { get; set; }
        public DbSet<CheffMaster> CheffMasters { get; set; }
        public DbSet<CheffMenuSelection> CheffMenuSelection { get; set; }
        public DbSet<ScheduleMaster> ScheduleMasters { get; set; }
        public DbSet<MealMaster> MealMasters { get; set; }
        public DbSet<MealItems> MealItems { get; set; }
        public DbSet<CustomerMaster> CustomerMasters { get; set; }
        public DbSet<OrderMaster> OrderMasters { get; set; }
        public DbSet<OrderSchedule> OrderSchedules { get; set; }
        public DbSet<PaymentMaster> PaymentMasters { get; set; }
        public DbSet<ManageTask> ManageTasks { get; set; }
        public DbSet<DeliveryBoy> DeliveryBoys { get; set; }
        public DbSet<AssignPickUp> AssignPickUps { get; set; }
        public DbSet<AssignPickUpPhoto> AssignPickUpPhotos { get; set; }
        public DbSet<AssignOrder> AssignOrders { get; set; }
        public DbSet<OrderDelivered> OrderDelivered { get; set; }
        public DbSet<ScheduleMaster> scheduleMasters { get; set; }
    }
}
