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

        public DateTime CreatedDateTime { get; set; }

        public string Key { get; set; }

        public string Value { get; set; }
    }
}
