using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;

namespace Omint.Lcp.Dtos.O4d
{
    [JsonObject()]
    public class GuiaParamDto : IEnumerable<GuiaFilterDto>
    {
        public IList<GuiaFilterDto> filters { get; set; }

        public GuiaParamDto()
        {
            filters = new List<GuiaFilterDto>();
        }

        public IEnumerator<GuiaFilterDto> GetEnumerator()
        {
            return filters.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
