using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Otlobli.Model
{
    public class Restaurant
    {
        public Restaurant()
        {
            Id = Guid.NewGuid();
            CreatedDateTime = DateTime.Now;
            Images = new List<ImageForRestaurant>();
            Managers = new List<User>();
            Coupons = new List<Coupon>();
            Menus = new List<Menu>();
        }

        [Key]
        public Guid Id { get; set; }

        [Required]
        public DateTime CreatedDateTime { get; set; }

        [Required]
        public string ReferenceCode { get; set; }

        [Required]
        public string CreatedByUser { get; set; }

        [Required]
        public string NameArabic { get; set; }

        [Required]
        public string NameEnglish { get; set; }

        [Required]
        public string Country { get; set; }

        [Required]
        public string DescriptionArabic { get; set; }

        [Required]
        public string DescriptionEnglish { get; set; }

        [Required]
        public string FullAddressArabic { get; set; }

        [Required]
        public string FullAddressEnglish { get; set; }

        [Required]
        public string PhoneNumber1 { get; set; }

        [Required]
        public string PhoneNumber2 { get; set; }

        [Required]
        public string Website { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public byte[] Logo { get; set; }

        [DataType(DataType.Time)]
        public DateTime StartWorkTime { get; set; }

        [DataType(DataType.Time)]
        public DateTime EndWorkTime { get; set; }

        public double MinAmountForFreeDelivery { get; set; }

        public double DeliveryFees { get; set; }

        public string RestaurantTypeArabic { get; set; }

        public string RestaurantTypeEnglish { get; set; }

        public string FoodTypeArabic { get; set; }

        public string FoodTypeEnglish { get; set; }
        
        public string GpsLng { get; set; }

        public string GpsLat { get; set; }

        public bool IsAvailable { get; set; }

        public bool IsActive { get; set; }

        public bool IsAcceptingDelivery { get; set; }

        public string Currency { get; set; }

        public FeesPaymentTypes FeesPaymentType { get; set; }

        public double Fees { get; set; }

        public virtual ICollection<User> Managers { get; set; }

        public virtual ICollection<ImageForRestaurant> Images { get; set; }

        public virtual ICollection<Coupon> Coupons { get; set; }

        public virtual ICollection<Menu> Menus { get; set; }

    }
}