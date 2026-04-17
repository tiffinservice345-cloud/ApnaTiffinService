using System;

namespace ApnaTiffinServices.Model
{
    public class AssignPickUpPhoto
    {
        public int Id { get; set; }

        // 🔹 FK → AssignPickUp
        public int AssignPickUpId { get; set; }

        // 🔹 Navigation
        public virtual AssignPickUp? AssignPickUp { get; set; }

        public string? ImageUrl { get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.Now;
    }
}