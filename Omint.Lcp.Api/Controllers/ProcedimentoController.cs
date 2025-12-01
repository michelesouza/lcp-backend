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
    public class ProcedimentoController : BaseControllerComCors
    {

        private readonly IProcedimentoRepo _procedimentoRepo;

        #region Construtores

        public ProcedimentoController(
            IProcedimentoRepo procedimentoRepo,
            IRequisicaoAtual requisicaoAtual) : base(requisicaoAtual)
        {
            _procedimentoRepo = procedimentoRepo;
        }

        #endregion

        //#region Métodos públicos
        //[Route("ListarProcedimentosDeLotes")]
        //[AllowAnonymous]
        //[HttpGet]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<LoteDto>), StatusCodes.Status200OK)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status401Unauthorized)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status500InternalServerError)]
        //public IActionResult ListarPorFiltro([FromQuery] LoteFilterDto filter)
        //    => CriarResposta(_procedimentoRepo.ListarPorFiltro(filter));


        //[Route("BuscarUnicoLotePorParametro")]
        //[AllowAnonymous]
        //[HttpGet]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<LoteDto>), StatusCodes.Status200OK)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status401Unauthorized)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status500InternalServerError)]
        //public IActionResult BuscarUnicoLotePorParametro([FromQuery] LoteFilterDto filter)
        //    => CriarResposta(_procedimentoRepo.ListarPorFiltro(filter));


        //[Route("InserirProcedimento")]
        //[AllowAnonymous]
        //[HttpPost]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<LoteDto>), StatusCodes.Status200OK)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status401Unauthorized)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status500InternalServerError)]
        //public IActionResult CriarProcedimento([FromBody] ProcedimentoDto lote)
        //     => CriarResposta(_procedimentoRepo.Criar(lote));


        //[Route("AtualizarProcedimento")]
        //[AllowAnonymous]
        //[HttpPut]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<LoteDto>), StatusCodes.Status200OK)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status401Unauthorized)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status500InternalServerError)]
        //public IActionResult AtualizaProcedimento([FromBody] ProcedimentoDto lote)
        //    => CriarResposta(_procedimentoRepo.Atualizar(lote));

        //[Route("RemoverProcedimento")]
        //[AllowAnonymous]
        //[HttpDelete]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<LoteDto>), StatusCodes.Status200OK)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status401Unauthorized)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status500InternalServerError)]
        //public IActionResult RemoverProcedimento([FromQuery] int id)
        //    => CriarResposta(_procedimentoRepo.Remover(id));     

        //#endregion
    }
}
