using System;
using System.ComponentModel.DataAnnotations;

namespace Otlobli.Model
{
    public class OrderDetails
    {
        public OrderDetails()
        {
            Id = Guid.NewGuid();
        }

        [Key]
        public Guid Id { get; set; }

        public double Price { get; set; }

        public int Count { get; set; }

        public Orders Order { get; set; }

        public Meals Meal { get; set; }
    }
}