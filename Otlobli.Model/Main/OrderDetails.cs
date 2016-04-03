using System;
using System.ComponentModel.DataAnnotations;

namespace Otlobli.Model
{
    public class OrderDetails
    {
        public OrderDetails()
        {
            Id = Guid.NewGuid();
            CreatedDateTime = DateTime.Now;
        }

        [Key]
        public Guid Id { get; set; }

        public DateTime CreatedDateTime { get; set; }

        public double Price { get; set; }

        public int Count { get; set; }

        public virtual Orders Order { get; set; }

        public virtual Meals Meal { get; set; }
    }
}