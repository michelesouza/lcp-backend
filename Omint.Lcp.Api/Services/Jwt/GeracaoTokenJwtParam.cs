using Omint.Lcp.Utils.Enums;

namespace Omint.Lcp.Services.Jwt
{
    public record GeracaoTokenJwtParam(
        string NomeCompletoDoUsuario,
        string LoginUsuario,
        string Email,
        string IdUsuario,
        TiposJwtInternoEnum TipoToken,
        string? QuerystringUsadaNaGeracaoDoToken = null
    );
}
