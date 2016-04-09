using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Otlobli.Model
{
    public class Menus
    {
        public Menus()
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
        public virtual Restaurants Restaurant { get; set; }

        [Required]
        public virtual MenuCategory Category { get; set; }

        public virtual ICollection<Meal> Meals { get; set; }

    }
}