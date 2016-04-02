using System;
using System.ComponentModel.DataAnnotations;

namespace Otlobli.Model
{
    public class Coupons
    {
        public Coupons()
        {
            Id = Guid.NewGuid();
        }

        [Key]
        public Guid Id { get; set; }

        public string Key { get; set; }

        public bool IsTaken { get; set; }

        public double DiscountValue { get; set; }

    }
}