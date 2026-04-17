using ApnaTiffinService.Model;
using System;
using System.Collections.Generic;

namespace ApnaTiffinServices.Model
{
    public class ScheduleMaster
    {
        public int Id { get; set; }
        public DateTime ScheduleDate { get; set; }
        public decimal Price { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int MealMasterId { get; set; }
        public virtual MealMaster? MealMaster { get; set; }
        public ICollection<OrderSchedule> ordersSchedule { get; set; } = new HashSet<OrderSchedule>();
    }
}