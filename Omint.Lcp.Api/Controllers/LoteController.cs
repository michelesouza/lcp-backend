using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Omint.Lcp.Api.Dtos;
using Omint.Lcp.Api.Repositorios.Interfaces;
using Omint.Lcp.Controllers.Base;
using Omint.Lcp.Dtos;
using Omint.Lcp.Dtos.O4d;
using Omint.Lcp.Dtos.RespostaPadrao;
using Omint.Lcp.Repositorios;
using Omint.Lcp.Utils.Constantes;
using Omint.Lcp.Utils.Http.Interfaces;


namespace Omint.Lcp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoteController : BaseControllerComCors
    {

        private readonly ILoteRepo _loteRepo;

        #region Construtores

        public LoteController(
            ILoteRepo loteRepo,
            IRequisicaoAtual requisicaoAtual) : base(requisicaoAtual)
        {
            _loteRepo = loteRepo;
        }

        #endregion

        #region Métodos públicos
        [Route("ListarPorFiltroLote")]
        [AllowAnonymous]
        [HttpGet]
        [ProducesResponseType(typeof(RespostaPadraoApiDto<LoteDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status500InternalServerError)]
        public IActionResult ListarPorFiltro([FromQuery] LoteFilterDto filter)
            => CriarResposta(_loteRepo.ListarPorFiltro(filter));

        [Route("ListarProcedimentoLotePorFiltro")]
        [AllowAnonymous]
        [HttpGet]
        [ProducesResponseType(typeof(RespostaPadraoApiDto<ProcedimentoDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status500InternalServerError)]
        public IActionResult ListarProcedimentoLotePorFiltro([FromQuery] ProcedimentoFilterDto filter)
           => CriarResposta(_loteRepo.ListarProcedimentoLotePorFiltro(filter));

        [Route("ListarNotaFiscalLote")]
        [AllowAnonymous]
        [HttpGet]
        [ProducesResponseType(typeof(RespostaPadraoApiDto<GuiaDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status500InternalServerError)]
        public IActionResult ListarNotaFicalPorFiltro([FromQuery] NotaFiscalFilterDto filter)
          => CriarResposta(_loteRepo.ListarNotaFicalPorFiltro(filter));


        [Route("Prestador")]
        [AllowAnonymous]
        [HttpGet]
        [ProducesResponseType(typeof(RespostaPadraoApiDto<PrestadorDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status500InternalServerError)]
        public IActionResult Prestador([FromQuery] PrestadorFilterDto filter)
          => CriarResposta(_loteRepo.Prestador(filter));

        //[Route("CriarLotes")]
        //[AllowAnonymous]
        //[HttpPost]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<LoteDto>), StatusCodes.Status200OK)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status401Unauthorized)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status500InternalServerError)]
        //public IActionResult CriarLote([FromBody] LoteDto lote)
        //     => CriarResposta(_loteRepo.Criar(lote));


        //[Route("AtualizaLote")]
        //[AllowAnonymous]
        //[HttpPut]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<LoteDto>), StatusCodes.Status200OK)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status401Unauthorized)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status500InternalServerError)]
        //public IActionResult AtualizaLote([FromBody] LoteDto lote)
        //    => CriarResposta(_loteRepo.Atualizar(lote));



        //[Route("RemoverLote")]
        //[AllowAnonymous]
        //[HttpDelete]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<LoteDto>), StatusCodes.Status200OK)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status401Unauthorized)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status500InternalServerError)]
        //public IActionResult RemoverLote([FromQuery] long id)
        //    => CriarResposta(_loteRepo.Remover(id));

        //[Route("ListaPrestador")]
        //[AllowAnonymous]
        //[HttpGet]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<LoteDto>), StatusCodes.Status200OK)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status401Unauthorized)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status500InternalServerError)]
        //public IActionResult ListaPrestador([FromQuery] LoteFilterDto filter)
        //    => CriarResposta(_loteRepo.ListarPorFiltro(filter));


        #endregion
    }
}
