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

        public DateTime CreateDateTime { get; set; }

        public string OsType { get; set; }

        public string Key { get; set; }

        public string DeviceName { get; set; }

        public virtual User User { get; set; }
    }
}
