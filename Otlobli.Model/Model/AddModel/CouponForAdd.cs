using System;
using System.ComponentModel.DataAnnotations;

namespace Otlobli.Model
{
    public class CouponForAdd
    {
        [Required]
        public string Code { get; set; }

        [Required]
        public DateTime ExpiryDateTime { get; set; }

        public int Limit { get; set; }

        public bool IsUsed { get; set; }

        [Required]
        public double DiscountValue { get; set; }

        public bool IsActive { get; set; }

        [Required]
        public Guid RestaurantId { get; set; }

        public Guid UserId { get; set; }
    }
}