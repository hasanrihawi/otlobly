using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Otlobli.Model
{
    public class RestaurantForAdd
    {
        public string ReferenceCode { get; set; }

        public string CreatedByUser { get; set; }

        public string NameArabic { get; set; }

        public string NameEnglish { get; set; }

        public string Country { get; set; }

        public string Description { get; set; }

        public string FullAddress { get; set; }

        public string PhoneNumber1 { get; set; }

        public string PhoneNumber2 { get; set; }

        public string Website { get; set; }

        public string Email { get; set; }

        public byte[] Logo { get; set; }

        public DateTime StartWorkTime { get; set; }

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