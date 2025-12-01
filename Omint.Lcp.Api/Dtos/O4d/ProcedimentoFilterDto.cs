using Newtonsoft.Json;

namespace Omint.Lcp.Dtos.O4d
{
    public class ProcedimentoFilterDto
    {
        //[JsonProperty(Required = Required.AllowNull)]
        //public string id_lote { get; set; }

        [JsonProperty(Required = Required.AllowNull)]
        public string? id_chamado { get; set; }

    }
}
