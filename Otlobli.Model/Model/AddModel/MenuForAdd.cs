using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Otlobli.Model
{
    public class MenuForAdd
    {
        public string NameArabic { get; set; }

        public string NameEnglish { get; set; }

        public Guid RestaurantId { get; set; }

        public Guid CategoryId { get; set; }

        public List<MealForAdd> Meals { get; set; }
    }
}