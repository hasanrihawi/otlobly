using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Otlobli.Model
{
    public class RestaurantForAdd
    {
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
        public string Description { get; set; }

        [Required]
        public string FullAddress { get; set; }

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

        public string RestaurantType { get; set; }

        public string FoodType { get; set; }

        public string GpsLng { get; set; }

        public string GpsLat { get; set; }

        public bool IsAvailable { get; set; }

        public bool IsSuspended { get; set; }

        public bool IsAcceptingDelivery { get; set; }

        public string Currency { get; set; }

        public FeesPaymentTypes FeesPaymentType { get; set; }

        public double Fees { get; set; }

        public List<ImageForRestaurantForReturn> Images { get; set; }

        // for adding Managers, Coupons, Menus in separate call
    }
}