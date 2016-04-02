using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Otlobli.Model
{
    public class Orders
    {
        public Orders()
        {
            Id = Guid.NewGuid();
        }

        [Key]
        public Guid Id { get; set; }

        public string ReferenceNumber { get; set; }

        public DateTime CreatedDateTime { get; set; }

        public DateTime CustomDeliveryDateTime { get; set; }

        public PaymentTypes PaymentType { get; set; }

        public string DeliveryAddress { get; set; }

        public string Notes { get; set; }

        public OrderStates State { get; set; }

        public double DeliveryFees { get; set; }

        public DateTime ConfirmDateTime { get; set; }

        public User User { get; set; }

        public Restaurants Restaurant { get; set; }

        public Coupons Coupon { get; set; }

        public virtual ICollection<OrderDetails> OrderDetails { get; set; }

    }
}
