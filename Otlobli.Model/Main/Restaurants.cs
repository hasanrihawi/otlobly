using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Otlobli.Model
{
    public class Restaurants
    {
        public Restaurants()
        {
            Id = Guid.NewGuid();
            CreatedDateTime = DateTime.Now;
        }
        [Key]
        public Guid Id { get; set; }

        [Required]
        public DateTime CreatedDateTime { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string FullAddress { get; set; }

        public byte[] Logo { get; set; }

        public DateTime StartWorkTime { get; set; }

        public DateTime EndWorkTime { get; set; }

        public int MinAmountForFreeDelivery { get; set; }

        public int DeliveryFees { get; set; }

        public string RestaurantType { get; set; }

        public string FoodType { get; set; }

        public string GpsLng { get; set; }

        public string GpsLat { get; set; }

        public bool IsAvailable { get; set; }

        public bool IsSuspended { get; set; }

        public string Currency { get; set; }

        public virtual ICollection<User> Managers { get; set; }

        public virtual ICollection<Images> Images { get; set; }

        public virtual ICollection<Coupons> Coupons { get; set; }

        public virtual ICollection<Menus> Menus { get; set; }


    }
}
