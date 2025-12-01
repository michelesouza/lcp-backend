using Omint.Lcp.Api.Dtos;
using Omint.Lcp.Dtos;
using Omint.Lcp.Dtos.O4d;

namespace Omint.Lcp.Api.Repositorios.Interfaces;

public interface IDadosUsuarioRepo
{
    Task<DadosUsuarioDto> Criar(DadosUsuarioDto dadosUsuario);

    Task<IEnumerable<DadosUsuarioDto>> ListarPorFiltro(DadosUsuarioDto dadosUsuario);

    Task<DadosUsuarioDto> Atualizar(DadosUsuarioDto dadosUsuario);

    Task<bool> Remover(long id);
}
