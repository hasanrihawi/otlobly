using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Otlobli.Model
{
    public class SearchCriteria
    {
        public int? DisplayLength { get; set; }
        public int? DisplayStart { get; set; }
        public string SortFieldName { get; set; }
        public string SortType { get; set; }
    }
}
