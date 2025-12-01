using Omint.Lcp.Api.Dtos;
using Omint.Lcp.Dtos.O4d;

namespace Omint.Lcp.Api.Repositorios.Interfaces;

public interface IPrestadorRepo
{
    Task<GuiaDto> Criar(PrestadorDto prestador);

    Task<IEnumerable<PrestadorDto>> ListarPorFiltro(PrestadorDto prestador);

    Task<PrestadorDto> Atualizar(PrestadorDto prestador);

    Task<bool> Remover(long id);
}
