using System;
using System.ComponentModel.DataAnnotations;

namespace Otlobli.Model
{
    public class CouponForAdd
    {
        [Required]
        public string Key { get; set; }

        public bool IsUsed { get; set; }

        [Required]
        public DateTime UsedDateTime { get; set; }

        [Required]
        public double DiscountValue { get; set; }

        [Required]
        public Guid RestaurantId { get; set; }

        public Guid UserId { get; set; }
    }
}