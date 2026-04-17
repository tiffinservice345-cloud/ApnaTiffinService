using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApnaTiffinServices.Model
{
    public class OrderDelivered
    {
        public int Id { get; set; }
        public int AssignOrderId { get; set; }
        public virtual AssignOrder? AssignOrder { get; set; }
        public DateTime deliveredDate { get; set; } = DateTime.Now;
    }
}