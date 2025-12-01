using Omint.Lcp.Dtos.O4d;

namespace Omint.Lcp.Services.O4d.Interfaces
{
    public interface IGatewayO4D
    {
        Task<SessaoLoginDto?> GerarSessao(List<RequisicaoParametroDto>? parametrosAdicionais = null, bool usarSomenteEssesParametros = false);

        Task<U?> ExecutarServico<U>(RequisicaoComServicoBaseDto requestDTO);
    }
}
