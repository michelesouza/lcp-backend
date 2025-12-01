using Omint.Lcp.Api.Dtos;
using Omint.Lcp.Dtos.O4d;
using Omstring.Lcp.Api.Dtos;

namespace Omint.Lcp.Api.Repositorios.Interfaces
{
    public interface IGuiaRepo
    {
        Task<GuiaDto> Criar(GuiaDto lote);
        Task<IEnumerable<GuiaDto>> EditGuia(GuiaFilterDto fitro);

        Task<IEnumerable<GuiaDto>> ListarPorFiltro(GuiaFilterDto fitro);

        Task<GuiaConsultaDto> Atualizar(GuiaConsultaDto guia);

        Task<GuiaSpSadtDto> AtualizarGuiaSpSadt(GuiaSpSadtDto guia);
        
        Task<bool> Remover(long id);
    }
}
