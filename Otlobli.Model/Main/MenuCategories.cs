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

        public DateTime CreatedDateTime { get; set; }

        public string NameArabic { get; set; }

        public string NameEnglish { get; set; }

        public virtual ICollection<Menus> Menus { get; set; }

    }
}