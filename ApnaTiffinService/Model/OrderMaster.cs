using ApnaTiffinService.Model;
using System;
using System.Collections.Generic;

namespace ApnaTiffinServices.Model
{
    public class OrderMaster
    {
        public OrderMaster()
        {
            OrderSchedules = new HashSet<OrderSchedule>(); // ⭐ recommended
        }

        public int Id { get; set; }

        // 🔹 FK → CustomerMaster
        public int CustomerMasterId { get; set; }
        public virtual CustomerMaster? CustomerMaster { get; set; }

        public decimal AmountTotal { get; set; }

        public int NoOfSchedules { get; set; }

        public string? DeliveryAddress { get; set; }

        public string? ContactNo { get; set; }

        public string? ContactPerson { get; set; }

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }

        public string? PaymentType { get; set; }

        public string? References { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        // ⭐ VERY IMPORTANT for your tiffin flow
        public virtual ICollection<OrderSchedule> OrderSchedules { get; set; }
    }


    public class OrderSchedule
    {
        public OrderSchedule()
        {
            ManageTasks = new HashSet<ManageTask>();
            MealMaster = new HashSet<MealMaster>(); // if used
        }

        public int Id { get; set; }

        // 🔹 FK → OrderMaster
        public int OrderMasterId { get; set; }
        public virtual OrderMaster? OrderMaster { get; set; }

        // 🔹 FK → ScheduleMaster
        public int ScheduleMasterId { get; set; }
        public virtual ScheduleMaster? ScheduleMaster { get; set; }
        public decimal Amount { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        // One OrderSchedule → many ManageTasks
        public virtual ICollection<ManageTask> ManageTasks { get; set; }
        // Optional (if your project uses ScheduleItem table)
        public virtual ICollection<MealMaster> MealMaster { get; set; }
    }
}