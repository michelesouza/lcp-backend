using System;
using Newtonsoft.Json;
using Omint.Lcp.Api.Dtos;
using Omint.Lcp.Api.Repositorios.Interfaces;
using Omint.Lcp.Dtos.O4d;
using Omint.Lcp.Services.O4d.Interfaces;
using Omint.Lcp.Utils.Constantes;

namespace Omint.Lcp.Repositorios;

public class GuiaRepo : IGuiaRepo
{
    #region Propriedades

    private readonly IO4dGatewayOptionsFactory _o4dGatewaytFactory;
    private readonly VariaveisAmbiente _variaveisAmbiente;

    #endregion


    #region Construtores

    public GuiaRepo(
        IO4dGatewayOptionsFactory o4DGatewayOptionsFactory,
        VariaveisAmbiente variaveisAmbiente
    )
    {
        _o4dGatewaytFactory = o4DGatewayOptionsFactory;
        _variaveisAmbiente = variaveisAmbiente;
    }
    #endregion



    public async Task<GuiaDto> Criar(GuiaDto lote)
    {
        var _json = JsonConvert.SerializeObject(lote);
        var retorno = await _o4dGatewaytFactory.Executar<GuiaDto>("SASSA000573", new Dictionary<string, object>() { { "pa_filter_json", lote } });
        return retorno.FirstOrDefault();
    }
    public async Task<IEnumerable<GuiaDto>> ListarPorFiltro(GuiaFilterDto fitro)
    {
        return await _o4dGatewaytFactory.Executar<GuiaDto>(_variaveisAmbiente.ObterValorPelaKey("O4D_COD_SERVICO_GUIA_SELECT")!, new Dictionary<string, object>()
        {
            { "pa_filter_json", new GuiaParamDto() { filters = new List<GuiaFilterDto>() { fitro } }
        } });
    }


    public async Task<IEnumerable<GuiaDto>> EditGuia(GuiaFilterDto fitro)
    {
        try
        {
            var _model = new GuiaParamDto() { filters = new List<GuiaFilterDto>() { fitro } };
            var _json = JsonConvert.SerializeObject(_model);
            var retorno = await _o4dGatewaytFactory.Executar<GuiaDto>("SASSA000575", new Dictionary<string, object>() { { "pa_filter_json", _json } });
            return retorno;
        }
        catch (Exception ex)
        {

            throw ex;
        }
    }


    public async Task<GuiaConsultaDto> Atualizar(GuiaConsultaDto guia)
    {
        var _json = JsonConvert.SerializeObject(guia);
        var retorno = await _o4dGatewaytFactory.Executar<GuiaConsultaDto>("SASSA000574", new Dictionary<string, object>() { { "pa_filter_json", guia } });
        return retorno?.FirstOrDefault();
    }

    public async Task<GuiaSpSadtDto> AtualizarGuiaSpSadt(GuiaSpSadtDto guia)
    {
        var _json = JsonConvert.SerializeObject(guia);
        var retorno = await _o4dGatewaytFactory.Executar<GuiaSpSadtDto>("SASSA000574", new Dictionary<string, object>() { { "pa_filter_json", guia } });
        return retorno?.FirstOrDefault();
    }


    public async Task<bool> Remover(long id)
    {
        var _json = JsonConvert.SerializeObject(id);
        var retorno = await _o4dGatewaytFactory.Executar<bool>("SASSA000574", new Dictionary<string, object>() { { "pa_filter_json", id } });
        return retorno.FirstOrDefault();
    }
}
