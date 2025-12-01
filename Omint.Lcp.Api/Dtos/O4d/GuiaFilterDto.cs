using Newtonsoft.Json;

namespace Omint.Lcp.Dtos.O4d
{
    public class GuiaFilterDto
    {
        [JsonProperty(Required = Required.AllowNull)]
        public string? id_guia { get; set; }

        [JsonProperty(Required = Required.AllowNull)]
        public string? id_process { get; set; }

        [JsonProperty(Required = Required.AllowNull)]
        public string? nr_processo { get; set; }

    }
}
