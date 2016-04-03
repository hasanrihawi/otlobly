using System;
using System.ComponentModel.DataAnnotations;

namespace Otlobli.Model
{
    public class Images
    {
        public Images()
        {
            Id = Guid.NewGuid();
            CreatedDateTime = DateTime.Now;
        }

        [Key]
        public Guid Id { get; set; }

        [Required]
        public DateTime CreatedDateTime { get; set; }

        public int Order { get; set; }

        [Required]
        public byte[] Data { get; set; }

        public virtual Restaurants Restaurant { get; set; }

        public virtual Meals Meal { get; set; }
    }
}