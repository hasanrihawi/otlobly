using System;
using System.ComponentModel.DataAnnotations;

namespace Otlobli.Model
{
    public class Coupons
    {
        public Coupons()
        {
            Id = Guid.NewGuid();
            CreateDateTime = DateTime.Now;
        }

        [Key]
        public Guid Id { get; set; }

        [Required]
        public DateTime CreateDateTime { get; set; }

        [Required]
        public string Key { get; set; }

        public bool IsUsed { get; set; }

        [Required]
        public DateTime UsedDateTime { get; set; }
        
        [Required]
        public double DiscountValue { get; set; }

        [Required]
        public virtual Restaurants Restaurant { get; set; }

        //public Guid? UserId { get; set; }
        public virtual User User { get; set; }
    }
}