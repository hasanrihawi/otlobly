using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Otlobli.Model
{
    public class Meals
    {
        public Meals()
        {
            Id = Guid.NewGuid();
            CreatedDateTime = DateTime.Now;
        }

        [Key]
        public Guid Id { get; set; }

        public DateTime CreatedDateTime { get; set; }

        public string NameArabic { get; set; }

        public string NameEnglish { get; set; }

        public string Description { get; set; }

        public double Price { get; set; }

        public double DiscountPrice { get; set; }

        public DateTime DiscountStartDateTime { get; set; }

        public DateTime DiscountEndDateTime { get; set; }

        public virtual Menus Menu { get; set; }

        public virtual ICollection<Images> Images { get; set; }

    }
}