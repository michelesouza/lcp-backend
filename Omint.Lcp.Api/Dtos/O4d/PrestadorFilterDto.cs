using Newtonsoft.Json;

namespace Omint.Lcp.Dtos.O4d
{
    public class PrestadorFilterDto
    {
        [JsonProperty(Required = Required.AllowNull)]
        public string cd_prestador { get; set; }

    }
}
