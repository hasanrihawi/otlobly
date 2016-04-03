using System;
using System.ComponentModel.DataAnnotations;

namespace Otlobli.Model
{
    public class WebsiteInformations
    {
        public WebsiteInformations()
        {
            Id = Guid.NewGuid();
            CreatedDateTime = DateTime.Now;
        }

        [Key]
        public Guid Id { get; set; }

        [Required]
        public DateTime CreatedDateTime { get; set; }

        [Required]
        public string Key { get; set; }

        [Required]
        public string Value { get; set; }
    }
}
