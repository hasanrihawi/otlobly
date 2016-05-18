using System;
using System.ComponentModel.DataAnnotations;

namespace Otlobli.Model
{
    public class OrderDetailForReturn
    {
        public Guid Id { get; set; }

        public DateTime CreatedDateTime { get; set; }

        public double Price { get; set; }

        public int Count { get; set; }

        public Guid OrderId { get; set; }

        public Guid MealId { get; set; }

        public string UserNotes { get; set; }

    }
}