using System;
using System.ComponentModel.DataAnnotations;

namespace Otlobli.Model
{
    public class Meals
    {
        public Meals()
        {
            Id = Guid.NewGuid();
        }

        [Key]
        public Guid Id { get; set; }

    }
}