 using System;
using System.ComponentModel.DataAnnotations;

namespace Otlobli.Model
{
    public class CouponForReturn
    {
        public Guid Id { get; set; }

        public DateTime CreateDateTime { get; set; }

        public string Code { get; set; }

        public DateTime ExpiryDateTime { get; set; }

        public int HitsCount { get; set; }

        public int Limit { get; set; }

        public DateTime LastHitDateTime { get; set; }

        public double DiscountValue { get; set; }

        public bool IsActive { get; set; }

        public Guid RestaurantId { get; set; }

        public Guid UserId { get; set; }
    }
}