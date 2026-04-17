using System;
using System.Collections.Generic;

namespace ApnaTiffinServices.Model
{
    public class AssignPickUp
    {
        public AssignPickUp()
        {
            AssignPickUpPhotos = new HashSet<AssignPickUpPhoto>();
        }

        public int Id { get; set; }

        // 🔹 FK → ManageTask
        public int ManageTaskId { get; set; }
        public virtual ManageTask? ManageTask { get; set; }

        // 🔹 FK → DeliveryBoy
        public int DeliveryBoyId { get; set; }
        public virtual DeliveryBoy? DeliveryBoy { get; set; }

        public string? Remark { get; set; }

        public DateTime? PickupDate { get; set; }

        public DateTime? DeliveryDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // 🔹 One AssignPickUp → Many Photos (future-ready)
        public ICollection<AssignPickUpPhoto> AssignPickUpPhotos { get; set; }
    }
}