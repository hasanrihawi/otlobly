using System;
using System.ComponentModel.DataAnnotations;

namespace Otlobli.Model
{
    public class OrderDetailForAdd
    {
        public double Price { get; set; }

        public int Count { get; set; }

        public Guid OrderId { get; set; }

        public Guid MealId { get; set; }
    }
}