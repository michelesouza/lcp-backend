using Newtonsoft.Json;
using Omint.Lcp.Api.Dtos;
using Omint.Lcp.Api.Repositorios.Interfaces;
using Omint.Lcp.Dtos.O4d;
using Omint.Lcp.Services.O4d.Interfaces;
using Omint.Lcp.Utils.Constantes;
using Omstring.Lcp.Api.Dtos;

namespace Omint.Lcp.Repositorios
{
    public class LoteRepo : ILoteRepo
    {
        #region Propriedades

        private readonly IO4dGatewayOptionsFactory _o4dGatewaytFactory;
        private readonly VariaveisAmbiente _variaveisAmbiente;

        #endregion


        #region Construtores

        public LoteRepo(
            IO4dGatewayOptionsFactory o4DGatewayOptionsFactory,
            VariaveisAmbiente variaveisAmbiente
        )
        {
            _o4dGatewaytFactory = o4DGatewayOptionsFactory;
            _variaveisAmbiente = variaveisAmbiente;
        }

        #endregion


        #region Métodos públicos

        public async Task<LoteDto> Criar(LoteDto lote)
        {
            var _json = JsonConvert.SerializeObject(lote);
            var retorno = await _o4dGatewaytFactory.Executar<LoteDto>("SASSA000573", new Dictionary<string, object>() { { "pa_filter_json", lote } });
            return retorno?.FirstOrDefault();
        }

        public async Task<LoteDto> Atualizar(LoteDto lote)
        {
            var _json = JsonConvert.SerializeObject(lote);
            var retorno = await _o4dGatewaytFactory.Executar<LoteDto>("SASSA000574", new Dictionary<string, object>() { { "pa_filter_json", lote } });
            return retorno?.FirstOrDefault();
        }

        public async Task<IEnumerable<LoteDto>> ListarPorFiltro(LoteFilterDto fitro)
        {
            try
            {
                // var _o4dCodServico = _variaveisAmbiente.ObterValorPelaKey("O4D_COD_SERVICO_LOTE_SELECT")!;

                var _model = new LoteParamDto() { filters = new List<LoteFilterDto>() { fitro } };

                var _json = JsonConvert.SerializeObject(_model);


                var retorno = await _o4dGatewaytFactory.Executar<LoteDto>("SASSA000568", new Dictionary<string, object>() { { "pa_filter_json", _json } });
                return retorno;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }



        public async Task<IEnumerable<ProcedimentoDto>> ListarProcedimentoLotePorFiltro(ProcedimentoFilterDto fitro)
        {
            try
            {
                var _model = new ProcedimentoParamDto() { filters = new List<ProcedimentoFilterDto>() { fitro } };

                var _json = JsonConvert.SerializeObject(_model);

                var retorno = await _o4dGatewaytFactory.Executar<ProcedimentoDto>("SASSA000579", new Dictionary<string, object>() { { "pa_filter_json", _json } });
                return retorno;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public async Task<IEnumerable<NotafiscalDto>> ListarNotaFicalPorFiltro(NotaFiscalFilterDto fitro)
        {
            try
            {
                // var _o4dCodServico = _variaveisAmbiente.ObterValorPelaKey("O4D_COD_SERVICO_LOTE_SELECT")!;

                var _model = new NotaFiscalParamDto() { filters = new List<NotaFiscalFilterDto>() { fitro } };

                var _json = JsonConvert.SerializeObject(_model);


                var retorno = await _o4dGatewaytFactory.Executar<NotafiscalDto>("SASSA000569", new Dictionary<string, object>() { { "pa_filter_json", _json } });
                return retorno;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


        public async Task<IEnumerable<LoteDto>> BuscarUnicoLotePorParametro(LoteFilterDto fitro)
        {
            // var _o4dCodServico = _variaveisAmbiente.ObterValorPelaKey("O4D_COD_SERVICO_LOTE_SELECT")!;

            var _model = new LoteParamDto() { filters = new List<LoteFilterDto>() { fitro } };

            var _json = JsonConvert.SerializeObject(_model);

            var retorno = await _o4dGatewaytFactory.Executar<LoteDto>("SASSA000568", new Dictionary<string, object>() { { "pa_filter_json", _json } });
           

            return retorno.ToList();

        }


       public async Task<IEnumerable<PrestadorDto>> Prestador(PrestadorFilterDto fitro)
        {

            var _model = new PrestadorParamDto() { filters = new List<PrestadorFilterDto>() { fitro } };
            var _json = JsonConvert.SerializeObject(_model);
            var retorno = await _o4dGatewaytFactory.Executar<PrestadorDto>("SASSA000570", new Dictionary<string, object>() { { "pa_filter_json", _json } });


            return retorno.ToList();

        }


        public async Task<LoteDto> ObterPorFiltro(LoteFilterDto fitro)
        {

            throw new NotImplementedException();
        }



        public async Task<bool> Remover(long id)
        {
            var _json = JsonConvert.SerializeObject(id);
            var retorno = await _o4dGatewaytFactory.Executar<bool>("SASSA000574", new Dictionary<string, object>() { { "pa_filter_json", id } });
            return retorno.FirstOrDefault();
        }
                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                     
        #endregion
    }
}
