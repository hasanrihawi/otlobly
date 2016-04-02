using System;
using System.ComponentModel.DataAnnotations;

namespace Otlobli.Model
{
    public class Images
    {
        public Images()
        {
            Id = Guid.NewGuid();
        }

        [Key]
        public Guid Id { get; set; }

        public byte[] Data { get; set; }


    }
}