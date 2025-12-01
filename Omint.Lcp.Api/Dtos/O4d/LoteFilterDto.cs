using Newtonsoft.Json;

namespace Omint.Lcp.Dtos.O4d
{
    public class LoteFilterDto
    {

        [JsonProperty(Required = Required.AllowNull)]
        public string? id_process { get; set; }

        [JsonProperty(Required = Required.AllowNull)]
        public string? id_chamado { get; set; }

        [JsonProperty(Required = Required.AllowNull)]
        public string? id_atendimento { get; set; }

        [JsonProperty(Required = Required.AllowNull)]
        public string? id_documento { get; set; }

    }
}
