using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Otlobli.Model
{
    public class OrderForAdd
    {
        [Required]
        public string ReferenceNumber { get; set; }

        public DateTime CustomDeliveryDateTime { get; set; }

        [Required]
        public PaymentTypes PaymentType { get; set; }

        [Required]
        public string DeliveryAddress { get; set; }

        public string UserNotes { get; set; }

        public string RestaurantNotes { get; set; }

        public OrderStates State { get; set; }

        public double DeliveryFees { get; set; }

        public DateTime ConfirmDateTime { get; set; }

        [Required]
        public Guid UserId { get; set; }

        [Required]
        public Guid RestaurantId { get; set; }

        public Guid CouponId { get; set; }

        public List<OrderDetailForAdd> OrderDetails { get; set; }

    }
}
