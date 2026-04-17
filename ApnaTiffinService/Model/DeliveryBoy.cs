using System;
using System.Collections.Generic;

namespace ApnaTiffinServices.Model
{
    public class DeliveryBoy
    {
        public DeliveryBoy()
        {
            AssignOrders = new HashSet<AssignOrder>();
            AssignPickUps = new HashSet<AssignPickUp>(); // 🔥 added for pickup relation
        }

        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string? LicenseNo { get; set; }

        public string? LicenseCopy { get; set; }

        public string? Address { get; set; }

        public string? ContactNo { get; set; }

        public string? Email { get; set; }

        public string? Alternate { get; set; }

        public string Password { get; set; } = string.Empty;

        public bool Status { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // ✅ RELATION (One DeliveryBoy → Many AssignOrders)
        public virtual ICollection<AssignOrder> AssignOrders { get; set; }

        // ✅ RELATION (One DeliveryBoy → Many AssignPickUps) ⭐ IMPORTANT
        public virtual ICollection<AssignPickUp> AssignPickUps { get; set; }
    }
}