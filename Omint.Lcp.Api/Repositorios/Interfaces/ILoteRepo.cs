using Omint.Lcp.Api.Dtos;
using Omint.Lcp.Dtos.O4d;
using Omstring.Lcp.Api.Dtos;

namespace Omint.Lcp.Api.Repositorios.Interfaces
{
    public interface ILoteRepo
    {
        Task<LoteDto> Criar(LoteDto lote);
        Task<LoteDto> Atualizar(LoteDto lote);       
        Task<IEnumerable<LoteDto>> ListarPorFiltro(LoteFilterDto fitro);
        Task<IEnumerable<ProcedimentoDto>> ListarProcedimentoLotePorFiltro(ProcedimentoFilterDto fitro);
        Task<IEnumerable<NotafiscalDto>> ListarNotaFicalPorFiltro(NotaFiscalFilterDto fitro);
        Task<IEnumerable<LoteDto>> BuscarUnicoLotePorParametro(LoteFilterDto fitro);
        Task<IEnumerable<PrestadorDto>> Prestador(PrestadorFilterDto fitro);
        Task<LoteDto> ObterPorFiltro(LoteFilterDto fitro);
        Task<bool> Remover(long id);
    }
}
