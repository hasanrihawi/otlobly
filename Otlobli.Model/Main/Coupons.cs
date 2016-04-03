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

        public string Key { get; set; }

        public DateTime CreateDateTime { get; set; }

        public bool IsUsed { get; set; }

        public DateTime UsedDateTime { get; set; }
        
        public double DiscountValue { get; set; }

        public virtual Restaurants Restaurant { get; set; }

        public Guid? UserId { get; set; }
        public virtual User User { get; set; }

        public Guid? OrderId { get; set; }
        public virtual Orders Order { get; set; }

    }
}