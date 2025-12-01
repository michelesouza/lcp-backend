using Omint.Lcp.Dtos.O4d;
using Omint.Lcp.Services.O4d.Interfaces;
using Omint.Lcp.Utils.Constantes;
using Omint.Lcp.Utils.DefaultLogger.Interfaces;
using Omint.Lcp.Utils.Http.Interfaces;

namespace Omint.Lcp.Services.O4d
{
    public class O4dGatewayOptionsFactory : IO4dGatewayOptionsFactory
    {
        #region Propriedades

        private readonly IDefaultAppLogger _logger;
        private readonly IRequisicaoAtual _requisicaoAtual;
        private readonly VariaveisAmbiente _variaveisAmbiente;

        #endregion


        #region Construtor

        public O4dGatewayOptionsFactory(
            IDefaultAppLogger logger,
            IRequisicaoAtual requisicaoAtual,
            VariaveisAmbiente variaveisAmbiente
        )
        {
            _logger = logger;
            _requisicaoAtual = requisicaoAtual;
            _variaveisAmbiente = variaveisAmbiente;
        }

        #endregion


        #region Métodos públicos

        public GatewayO4D CriarConfig()
        {
            _logger.Info("Criando configuração do Gateway O4D");

            var gateway = new GatewayO4D(new GatewayO4DConfiguracao()
            {
                Senha = _variaveisAmbiente.O4D_SENHA,
                Usuario = _variaveisAmbiente.O4D_USUARIO,
                UrlExecutarServico = _variaveisAmbiente.O4D_URL,
                CodigoServicoGerarToken = _variaveisAmbiente.O4D_COD_SERVICO_GERA_TOKEN,
                CodigoServicoGerarSessao = _variaveisAmbiente.O4D_COD_SERVICO_GERA_SESSAO
            });

            _logger.Info("Configuração do Gateway O4D criada com sucesso");
            return gateway;
        }

        public async Task<IEnumerable<T>?> Executar<T>(string codigoServico, Dictionary<string, object?> parametros)
        {
            _logger.Info($"Executando serviço do Gateway O4D: {codigoServico}");

            try
            {
                var gateway = CriarConfig();
                var sessaoGerada = await gateway.GerarSessao();
                if (sessaoGerada?.SessaoId == null)
                {
                    _requisicaoAtual.SetErro("Erro ao gerar sessão no Gateway O4D");
                    return default;
                }

                var respostaExecServico = await gateway.ExecutarServico<IEnumerable<T>>(new RequisicaoComServicoBaseDto()
                {
                    CodigoServico = codigoServico,
                    SessaoId = sessaoGerada.SessaoId,
                    Parametros = parametros.Select(x => new RequisicaoParametroDto()
                    {
                        Nome = x.Key,
                        Valor = x.Value
                    }).ToList()
                });

                return respostaExecServico;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, $"Erro ao executar serviço do Gateway O4D {codigoServico}");
                throw;
            }
        }

        #endregion
    }
}
