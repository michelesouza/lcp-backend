using Omint.Lcp.Api.Dtos;
using Omint.Lcp.Api.Enums;

namespace Omint.Lcp.Api.Repositorios.Interfaces
{
    public interface IGuiaItemRepo
    {
        Task<ProcedimentoDto> Criar(GuiaDto guia, ProcedimentoDto procedimento);

        Task<ProcedimentoDto> Atualizar(ProcedimentoDto procedimento);

        Task<IEnumerable<GuiaDto>> ListarPorFiltro(GuiaItemFilterDto fitro);

        Task<IEnumerable<GuiaItemDto>> AtualizarItens(EntidadeEnum entidade, GuiaItemDto[] itens);
    }
}
