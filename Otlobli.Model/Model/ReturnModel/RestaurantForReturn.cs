using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Otlobli.Model
{
    public class RestaurantForReturn
    {
        public Guid Id { get; set; }

        public string ReferenceCode { get; set; }

        public DateTime CreatedDateTime { get; set; }

        public string CreatedByUser { get; set; }

        public string NameArabic { get; set; }

        public string NameEnglish { get; set; }

        public string Country { get; set; }

        [Required]
        public string DescriptionArabic { get; set; }

        [Required]
        public string DescriptionEnglish { get; set; }

        [Required]
        public string FullAddressArabic { get; set; }

        [Required]
        public string FullAddressEnglish { get; set; }

        public string PhoneNumber1 { get; set; }

        public string PhoneNumber2 { get; set; }

        public string Website { get; set; }

        public string Email { get; set; }

        public byte[] Logo { get; set; }

        public DateTime StartWorkTime { get; set; }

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

        public List<UserForReturn> Managers { get; set; }

        public List<ImageForRestaurantForReturn> Images { get; set; }

        public List<CouponForReturn> Coupons { get; set; }

        public List<MenuForReturn> Menus { get; set; }

    }
}