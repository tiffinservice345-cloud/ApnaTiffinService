using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApnaTiffinServices.Model
{
    public class CustomerMaster
    {
        public CustomerMaster()
        {
            OrderMaster = new HashSet<OrderMaster>();
        }

        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string? ContactNo { get; set; }

        public string? Address { get; set; }

        public string? Email { get; set; }

        public string Password { get; set; } = string.Empty;

        public string? Alternate { get; set; }

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }

        public bool Status { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // ✅ FK (must match AreaMaster.Id type)
        public int AreaMasterId { get; set; }

        // ✅ Navigation (EF will auto-map)
        public virtual AreaMaster? AreaMaster { get; set; }

        // ✅ One-to-many
        public virtual ICollection<OrderMaster> OrderMaster { get; set; }
    }
}