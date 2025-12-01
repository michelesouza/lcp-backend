using Newtonsoft.Json;

namespace Omint.Lcp.Dtos.O4d
{
    public class NotaFiscalFilterDto
    {

        [JsonProperty(Required = Required.AllowNull)]
        public string? nr_processo { get; set; }

        [JsonProperty(Required = Required.AllowNull)]
        public string? cd_prestador { get; set; }

        [JsonProperty(Required = Required.AllowNull)]
        public string? nr_notafiscal { get; set; }

        [JsonProperty(Required = Required.AllowNull)]
        public string? nr_omt_fatura { get; set; }
        [JsonProperty(Required = Required.AllowNull)]
        public string? id_chamado { get; set; }

    }
}
