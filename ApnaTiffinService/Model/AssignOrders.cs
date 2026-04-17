using System;
using System.Collections.Generic;

namespace ApnaTiffinServices.Model
{
    public class AssignOrder
    {
        public AssignOrder()
        {
            AssignOrderPhotos = new HashSet<OrderDelivered>();
        }

        public int Id { get; set; }

        // 🔹 FK → OrderMaster
        public int OrderScheduleId { get; set; }
        public virtual OrderSchedule? OrderSchedule { get; set; }

        // 🔹 FK → DeliveryBoy
        public int DeliveryBoyId { get; set; }
        public virtual DeliveryBoy? DeliveryBoy { get; set; }

        public DateTime? AssignDate { get; set; }
        public DateTime? DeliveredDate { get; set; }

        public string? Remark { get; set; } = string.Empty;

        public string? Status { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // 🔹 One AssignOrder → Many Photos
        public ICollection<OrderDelivered> AssignOrderPhotos { get; set; }
    }
}