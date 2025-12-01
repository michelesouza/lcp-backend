using Omint.Lcp.Api.Dtos;
using Omint.Lcp.Dtos.O4d;

namespace Omint.Lcp.Api.Repositorios.Interfaces;

public interface IProcedimentoRepo
{
    Task<ProcedimentoDto> Criar(ProcedimentoDto procedimento);
    Task<IEnumerable<ProcedimentoDto>> ListarPorFiltro(LoteFilterDto fitro );
    Task<ProcedimentoDto> BuscarUnicoProcedimentoPorParametro(LoteFilterDto fitro);
    Task<ProcedimentoDto> Atualizar(ProcedimentoDto procedimento);
    Task<bool> Remover(long id);
}
