using System;
using System.ComponentModel.DataAnnotations;

namespace Otlobli.Model
{
    public class RatingForAdd
    {
        public int Rate { get; set; }

        public string Comment { get; set; }

        public Guid UserId { get; set; }
        
        public Guid OrderId { get; set; }
    }
}
