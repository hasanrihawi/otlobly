using System;
using System.ComponentModel.DataAnnotations;

namespace Otlobli.Model
{
    public class Devices
    {
        public Devices()
        {
            Id = Guid.NewGuid();
            CreateDateTime = DateTime.Now;
        }

        [Key]
        public Guid Id { get; set; }

        [Required]
        public DateTime CreateDateTime { get; set; }

        public string OsType { get; set; }

        [Required]
        public string Key { get; set; }

        [Required]
        public string DeviceName { get; set; }

        public virtual User User { get; set; }
    }
}
