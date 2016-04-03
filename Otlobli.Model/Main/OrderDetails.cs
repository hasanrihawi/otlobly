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

        [Required]
        public DateTime CreatedDateTime { get; set; }

        [Required]
        public double Price { get; set; }

        [Required]
        public int Count { get; set; }

        [Required]
        public virtual Orders Order { get; set; }

        public virtual Meals Meal { get; set; }
    }
}