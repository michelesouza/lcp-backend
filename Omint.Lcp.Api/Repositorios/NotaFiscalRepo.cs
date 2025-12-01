using System;
using Newtonsoft.Json;
using Omint.Lcp.Api.Dtos;
using Omint.Lcp.Api.Repositorios.Interfaces;
using Omint.Lcp.Dtos.O4d;
using Omint.Lcp.Services.O4d.Interfaces;
using Omint.Lcp.Utils.Constantes;
using Omstring.Lcp.Api.Dtos;

namespace Omint.Lcp.Repositorios;

public class NotaFiscalRepo : INotaFiscalRepo
{
    #region Propriedades

    private readonly IO4dGatewayOptionsFactory _o4dGatewaytFactory;
    private readonly VariaveisAmbiente _variaveisAmbiente;

    #endregion


    #region Construtores

    public NotaFiscalRepo(
        IO4dGatewayOptionsFactory o4DGatewayOptionsFactory,
        VariaveisAmbiente variaveisAmbiente
    )
    {
        _o4dGatewaytFactory = o4DGatewayOptionsFactory;
        _variaveisAmbiente = variaveisAmbiente;
    }
    #endregion



    public async Task<NotafiscalDto> AssociarNotafiscal(NotafiscalDto notafiscal)
    {
        var _json = JsonConvert.SerializeObject(notafiscal);
        var retorno = await _o4dGatewaytFactory.Executar<NotafiscalDto>("SASSA000573", new Dictionary<string, object>() { { "pa_filter_json", notafiscal } });
        return retorno.FirstOrDefault();
    }
    public async Task<NotafiscalDto> AlterarNotafiscal(NotafiscalDto notafiscal)
    {
        var _json = JsonConvert.SerializeObject(notafiscal);
        var retorno = await _o4dGatewaytFactory.Executar<NotafiscalDto>("SASSA000573", new Dictionary<string, object>() { { "pa_filter_json", notafiscal } });
        return retorno.FirstOrDefault();
    }
    public async Task<IEnumerable<NotafiscalDto>> ListarPorFiltro(NotaFiscalFilterDto fitro)
    {
        return await _o4dGatewaytFactory.Executar<NotafiscalDto>(_variaveisAmbiente.ObterValorPelaKey("O4D_COD_SERVICO_GUIA_SELECT")!, new Dictionary<string, object>()
        {
            { "pa_filter_json", new NotaFiscalParamDto() { filters = new List<NotaFiscalFilterDto>() { fitro } }
        } });
    }

   public async Task<bool> Remover(long id)
    {
        var _json = JsonConvert.SerializeObject(id);
        var retorno = await _o4dGatewaytFactory.Executar<bool>("SASSA000574", new Dictionary<string, object>() { { "pa_filter_json", id } });
        return retorno.FirstOrDefault();
    }

    public Task<IEnumerable<NotafiscalDto>> ListarPorFiltro(NotafiscalDto fitro)
    {
        throw new NotImplementedException();
    }
}
