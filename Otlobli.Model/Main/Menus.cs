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

        public DateTime CreatedDateTime { get; set; }

        public string NameArabic { get; set; }

        public string NameEnglish { get; set; }

        public virtual Restaurants Restaurant { get; set; }

        public virtual MenuCategories Category { get; set; }

        public virtual ICollection<Meals> Meals { get; set; }

    }
}