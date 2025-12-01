using Omint.Lcp.Api.Dtos;
using Omint.Lcp.Dtos.O4d;
using Omstring.Lcp.Api.Dtos;

namespace Omint.Lcp.Api.Repositorios.Interfaces
{
    public interface INotaFiscalRepo
    {
        Task<NotafiscalDto> AssociarNotafiscal(NotafiscalDto notafiscal);
        Task<NotafiscalDto> AlterarNotafiscal(NotafiscalDto notafiscal);
        Task<IEnumerable<NotafiscalDto>> ListarPorFiltro(NotaFiscalFilterDto fitro);
        Task<bool> Remover(long id);
    }
}
