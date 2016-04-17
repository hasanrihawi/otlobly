using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Otlobli.Model
{
    public class MealForAdd
    {
        public string NameArabic { get; set; }

        public string NameEnglish { get; set; }

        public string Description { get; set; }

        public double Price { get; set; }

        public double DiscountPrice { get; set; }

        public DateTime DiscountStartDateTime { get; set; }

        public DateTime DiscountEndDateTime { get; set; }

        public Guid MenuId { get; set; }

        public List<ImageForMealForAdd> Images { get; set; }
    }
}