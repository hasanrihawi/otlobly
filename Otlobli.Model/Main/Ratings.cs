using System;
using System.ComponentModel.DataAnnotations;

namespace Otlobli.Model
{
    public class Ratings
    {
        public Ratings()
        {
            Id = Guid.NewGuid();
            CreatedDateTime = DateTime.Now;
        }
        [Key]
        public Guid Id { get; set; }

        [Required]
        public DateTime CreatedDateTime { get; set; }

        [Required]
        public int Rate { get; set; }

        public string Comment { get; set; }

        [Required]
        public virtual User User { get; set; }

        [Required]
        public virtual Orders Order { get; set; }
    }
}
