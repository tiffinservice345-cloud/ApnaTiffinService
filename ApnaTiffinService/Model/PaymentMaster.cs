using System;

namespace ApnaTiffinServices.Model
{
    public class PaymentMaster
    {
        public int Id { get; set; }

        public string? TransectionId { get; set; }

        // 🔹 FK → OrderMaster
        public int OrderMasterId { get; set; }
        public virtual OrderMaster? OrderMaster { get; set; }

        public decimal Amount { get; set; }

        public string? PaymentType { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}