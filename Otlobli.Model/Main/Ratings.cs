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

        public DateTime CreatedDateTime { get; set; }

        public int Rate { get; set; }

        public string Comment { get; set; }

        public virtual User User { get; set; }

        public virtual Orders Order { get; set; }
    }
}
