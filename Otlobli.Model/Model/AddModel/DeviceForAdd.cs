using System;
using System.ComponentModel.DataAnnotations;

namespace Otlobli.Model
{
    public class DeviceForAdd
    {
        public string OsType { get; set; }

        public string Key { get; set; }

        public string DeviceName { get; set; }

        public Guid UserId { get; set; }
    }
}
