using Newtonsoft.Json;
using Omint.Lcp.Dtos.O4d;
using Omint.Lcp.Services.O4d.Interfaces;
using System.Net.Http.Headers;
using System.Text;

namespace Omint.Lcp.Services.O4d
{
    public class GatewayO4D : IGatewayO4D
    {
        #region Propriedades

        private static readonly string APPLICATION_JSON = "application/json";

        private readonly GatewayO4DConfiguracao _configOptions;
        private readonly HttpClient _httpClient;

        public string CodigoServicoGerarToken => _configOptions.CodigoServicoGerarToken;
        public string CodigoServicoGerarSessao => _configOptions.CodigoServicoGerarSessao;

        #endregion

        #region Construtor

        public GatewayO4D(GatewayO4DConfiguracao configOptions)
        {
            _configOptions = configOptions ??
                throw new TypeInitializationException(GetType().Name, new Exception("É necessário informar as opções de configuração. Utilize a classe GatewaySasConfigOptions."));

            _configOptions.Validar();

            _httpClient = new HttpClient();
        }

        #endregion

        #region Métodos públicos

        public async Task<SessaoLoginDto?> GerarSessao(
            List<RequisicaoParametroDto>? additionalParameters = null,
            bool usarSomenteEssesParametros = false
        )
        {
            var parametros = new List<RequisicaoParametroDto>();

            if (!usarSomenteEssesParametros)
            {
                // login enviando headers
                _httpClient.DefaultRequestHeaders.Add("X-Login", _configOptions.Usuario);
                _httpClient.DefaultRequestHeaders.Add("X-Senha", _configOptions.Senha);
            }

            if (additionalParameters != null && additionalParameters.Any())
            {
                parametros.AddRange(additionalParameters);
            }

            var token = await GerarToken(parametros);
            if (token?.Token == null)
                return new SessaoLoginDto();

            var session = await GerarSessao(parametros, token.Token);

            return session;
        }

        public async Task<U?> ExecutarServico<U>(RequisicaoComServicoBaseDto requestDTO)
        {
            var content = GetStringContent(requestDTO);

            var result = await _httpClient.PostAsync(new Uri(_configOptions.UrlExecutarServico), content);

            var stringResult = await result.Content.ReadAsStringAsync();

            // se o serviço retornar erro, lança exceção
            if (!result.IsSuccessStatusCode)
                throw new HttpRequestException(
                    $"Erro ao executar serviço. \n Http Status: {result.StatusCode} \n resposta do serviço: \n [{stringResult}]");

            var deserialized = JsonConvert.DeserializeObject<RespostaPadraoDto<U>>(stringResult);

            if (deserialized == null)
                return default;

            return deserialized.Resultado;
        }

        #endregion


        #region Métodos privados

        private async Task<TokenLoginDto?> GerarToken(List<RequisicaoParametroDto> parameterList)
        {
            var dto = new RequisicaoComServicoBaseDto()
            {
                CodigoServico = CodigoServicoGerarToken,
                Parametros = parameterList
            };

            var result = await ExecutarServico<TokenLoginDto>(dto);

            return result;
        }

        private async Task<SessaoLoginDto?> GerarSessao(List<RequisicaoParametroDto> parameterList, string deserializedJsonToken)
        {
            var dto = new RequisicaoParaGerarSessaoDto()
            {
                CodigoServico = CodigoServicoGerarSessao,
                Token = deserializedJsonToken,
                Parametros = parameterList
            };

            var result = await ExecutarServico<SessaoLoginDto>(dto);

            return result;
        }

        private StringContent GetStringContent<T>(T envio)
        {
            // Add application/json header
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(APPLICATION_JSON));

            // Serialize content
            var content = new StringContent(JsonConvert.SerializeObject(envio), Encoding.UTF8, APPLICATION_JSON);
            return content;
        }

        #endregion
    }
}