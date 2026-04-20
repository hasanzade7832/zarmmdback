using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static Variables.Enums;

namespace BM
{
    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new();
        public required int TotalCount { get; set; }
        public required int Page { get; set; }
        public required int PageSize { get; set; }
    }

    public class PageRequest
    {
        public int Page { get; set; } = 1; 
        public int PageSize { get; set; } = 10; 
        public CancellationToken CancellationToken { get; set; } = default;
    }
}
