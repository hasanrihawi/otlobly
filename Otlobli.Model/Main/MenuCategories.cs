using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Otlobli.Model
{
    public class MenuCategories
    {
        public MenuCategories()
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

        public virtual ICollection<Menus> Menus { get; set; }

    }
}