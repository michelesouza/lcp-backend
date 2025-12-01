using Omint.Lcp.Dtos;
using Omint.Lcp.Dtos.Responses;
using Omint.Lcp.Utils.Enums;
using System.Security.Claims;

namespace Omint.Lcp.Services.Jwt.Interfaces
{
    public interface IGeradorTokenJwtService
    {
        string GerarToken(GeracaoTokenJwtParam geracaoToken);
        bool ValidarToken(string token);
        IEnumerable<Claim> ObterClaimsDoToken(string token);
        string ObterClaimDoToken(string token, string tipoClaim);
        TiposJwtInternoEnum ObterTipoToken(string token);
        DateTime GerarDataExpiracaoRefreshToken(string jwtTokenGerado);
        DateTime ObterDataExpiracaoJwt(string jwtTokenGerado);
        string? ObterLoginPeloJwt(string token);

        Task<GeracaoTokenJwtInternoDto?> GerarRespostaAutenticacao(DadosUsuarioDto dadosUsuarioJaResolvidos, TiposJwtInternoEnum tipoToken);


    }
}
