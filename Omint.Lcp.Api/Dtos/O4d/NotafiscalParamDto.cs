using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;

namespace Omint.Lcp.Dtos.O4d
{
    [JsonObject()]
    public class NotaFiscalParamDto : IEnumerable<NotaFiscalFilterDto>
    {
        public IList<NotaFiscalFilterDto> filters { get; set; }

        public NotaFiscalParamDto()
        {
            filters = new List<NotaFiscalFilterDto>();
        }

        public IEnumerator<NotaFiscalFilterDto> GetEnumerator()
        {
            return filters.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
