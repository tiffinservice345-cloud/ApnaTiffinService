using System;
using System.Collections.Generic;

namespace ApnaTiffinServices.Model
{
    public class CheffMaster
    {
        public CheffMaster()
        {
            CheffMenuSelections = new HashSet<CheffMenuSelection>();
        }

        public int Id { get; set; }

        public string name { get; set; } = string.Empty;

        public string? gender { get; set; }

        public DateTime? Dob { get; set; }

        public string? contact_no { get; set; }

        public string? email { get; set; }

        public string? alternate { get; set; }

        public string? address { get; set; }

        public string? City { get; set; }

        public string? pin_code { get; set; }

        public decimal? latitude { get; set; }

        public decimal? longitude { get; set; }

        public bool status { get; set; } = true;

        public string password { get; set; } = string.Empty;

        public DateTime created_at { get; set; } = DateTime.UtcNow;

        public DateTime? updated_at { get; set; }

        // 🔹 FK → AreaMaster
        public int AreaMasterId { get; set; }
        public virtual AreaMaster? AreaMaster { get; set; }

        // 🔹 One Chef → Many Menu Selections
        public ICollection<CheffMenuSelection> CheffMenuSelections { get; set; }
    }
}