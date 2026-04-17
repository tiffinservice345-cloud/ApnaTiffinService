using System;
using System.Collections.Generic;

namespace ApnaTiffinServices.Model
{
    public class ManageTask
    {
        public ManageTask()
        {
            AssignPickUps = new HashSet<AssignPickUp>();
        }

        public int Id { get; set; }

        // 🔹 FK → OrderSchedule
        public int OrderScheduleId { get; set; }
        public virtual OrderSchedule? OrderSchedule { get; set; }

        // 🔹 FK → CheffMaster
        public int CheffMasterId { get; set; }
        public virtual CheffMaster? CheffMaster { get; set; }

        public int Qty { get; set; }

        public decimal AmountPerItem { get; set; }

        public string? Remark { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // ✅ RELATION (One ManageTask → Many AssignPickUps)
        public virtual ICollection<AssignPickUp> AssignPickUps { get; set; }
    }
}