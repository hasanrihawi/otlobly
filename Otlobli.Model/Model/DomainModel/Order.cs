using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Otlobli.Model
{
    public class Order
    {
        public Order()
        {
            Id = Guid.NewGuid();
            CreatedDateTime = DateTime.Now;
            OrderDetails = new List<OrderDetail>();
        }

        [Key]
        public Guid Id { get; set; }

        [Required]
        public DateTime CreatedDateTime { get; set; }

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
        public virtual User User { get; set; }

        [Required]
        public virtual Restaurant Restaurant { get; set; }

        public virtual Coupon Coupon { get; set; }

        public virtual ICollection<OrderDetail> OrderDetails { get; set; }

    }
}
