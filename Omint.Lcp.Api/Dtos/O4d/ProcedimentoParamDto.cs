using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;

namespace Omint.Lcp.Dtos.O4d
{
    [JsonObject()]
    public class ProcedimentoParamDto : IEnumerable<ProcedimentoFilterDto>
    {
        public IList<ProcedimentoFilterDto> filters { get; set; }

        public ProcedimentoParamDto()
        {
            filters = new List<ProcedimentoFilterDto>();
        }

        public IEnumerator<ProcedimentoFilterDto> GetEnumerator()
        {
            return filters.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
