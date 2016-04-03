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

        [Required]
        public DateTime CreatedDateTime { get; set; }

        [Required]
        public string NameArabic { get; set; }

        [Required]
        public string NameEnglish { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public double Price { get; set; }

        public double DiscountPrice { get; set; }

        public DateTime DiscountStartDateTime { get; set; }

        public DateTime DiscountEndDateTime { get; set; }

        [Required]
        public virtual Menus Menu { get; set; }

        [Required]
        public virtual ICollection<Images> Images { get; set; }

    }
}