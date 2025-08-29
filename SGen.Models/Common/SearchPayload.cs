using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGen.Models.Common
{
    public class SearchPayload
    {
        public List<FilterCondition> Filter { get; set; } = new();
        public SortOption Sort { get; set; }
        public int Page { get; set; } = 1;
        public int Size { get; set; } = 10;
    }
}
