using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;

namespace Omint.Lcp.Dtos.O4d
{
    [JsonObject()]
    public class LoteParamDto : IEnumerable<LoteFilterDto>
    {
        public IList<LoteFilterDto> filters { get; set; }

        public LoteParamDto()
        {
            filters = new List<LoteFilterDto>();
        }

        public IEnumerator<LoteFilterDto> GetEnumerator()
        {
            return filters.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
