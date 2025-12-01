using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;

namespace Omint.Lcp.Dtos.O4d
{
    [JsonObject()]
    public class PrestadorParamDto : IEnumerable<PrestadorFilterDto>
    {
        public IList<PrestadorFilterDto> filters { get; set; }

        public PrestadorParamDto()
        {
            filters = new List<PrestadorFilterDto>();
        }

        public IEnumerator<PrestadorFilterDto> GetEnumerator()
        {
            return filters.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
