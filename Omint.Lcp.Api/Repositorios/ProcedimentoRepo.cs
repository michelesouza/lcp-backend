using Newtonsoft.Json;
using Omint.Lcp.Api.Dtos;
using Omint.Lcp.Api.Repositorios.Interfaces;
using Omint.Lcp.Dtos.O4d;
using Omint.Lcp.Services.O4d.Interfaces;
using Omint.Lcp.Utils.Constantes;

namespace Omint.Lcp.Repositorios;

public class ProcedimentoRepo : IProcedimentoRepo
{
    #region Propriedades

    private readonly IO4dGatewayOptionsFactory _o4dGatewaytFactory;
    private readonly VariaveisAmbiente _variaveisAmbiente;

    #endregion


    #region Construtores

    public ProcedimentoRepo(
        IO4dGatewayOptionsFactory o4DGatewayOptionsFactory,
        VariaveisAmbiente variaveisAmbiente
    )
    {
        _o4dGatewaytFactory = o4DGatewayOptionsFactory;
        _variaveisAmbiente = variaveisAmbiente;
    }

    #endregion


    #region Métodos públicos

    public async Task<ProcedimentoDto> Criar(ProcedimentoDto Procedimento)
    {
        var _json = JsonConvert.SerializeObject(Procedimento);
        var retorno = await _o4dGatewaytFactory.Executar<ProcedimentoDto>("SASSA000573", new Dictionary<string, object>() { { "pa_filter_json", Procedimento } });
        return retorno?.FirstOrDefault();
    }

    public async Task<ProcedimentoDto> Atualizar(ProcedimentoDto Procedimento)
    {
        var _json = JsonConvert.SerializeObject(Procedimento);
        var retorno = await _o4dGatewaytFactory.Executar<ProcedimentoDto>("SASSA000574", new Dictionary<string, object>() { { "pa_filter_json", Procedimento } });
        return retorno?.FirstOrDefault();
    }

    public async Task<IEnumerable<ProcedimentoDto>> ListarPorFiltro(LoteFilterDto fitro)
    {
        try
        {
          
            var _model = new LoteParamDto() { filters = new List<LoteFilterDto>() { fitro } };

            var _json = JsonConvert.SerializeObject(_model);


            var retorno = await _o4dGatewaytFactory.Executar<ProcedimentoDto>("SASSA000568", new Dictionary<string, object>() { { "pa_filter_json", _json } });
            return retorno;
        }
        catch (Exception ex)
        {

            throw ex;
        }
    }


    public async Task<ProcedimentoDto> BuscarUnicoProcedimentoPorParametro(LoteFilterDto fitro)
    {

        var _model = new LoteParamDto() { filters = new List<LoteFilterDto>() { fitro } };

        var _json = JsonConvert.SerializeObject(_model);


        var retorno = await _o4dGatewaytFactory.Executar<ProcedimentoDto>("SASSA000579", new Dictionary<string, object>() { { "pa_filter_json", _json } });
        return retorno?.FirstOrDefault();

    } 


    public async Task<bool> Remover(long id)
    {
        var _json = JsonConvert.SerializeObject(id);
        var retorno = await _o4dGatewaytFactory.Executar<bool>("SASSA000574", new Dictionary<string, object>() { { "pa_filter_json", id } });
        return retorno.FirstOrDefault();
    }

    #endregion
}
