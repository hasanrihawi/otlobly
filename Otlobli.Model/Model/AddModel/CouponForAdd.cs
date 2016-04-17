using System;
using System.ComponentModel.DataAnnotations;

namespace Otlobli.Model
{
    public class CouponForAdd
    {
        public string Key { get; set; }

        public bool IsUsed { get; set; }

        public DateTime UsedDateTime { get; set; }
        
        public double DiscountValue { get; set; }

        public Guid RestaurantId { get; set; }

        public Guid UserId { get; set; }
    }
}