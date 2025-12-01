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
    public class PrestadorController : BaseControllerComCors
    {

        private readonly IPrestadorRepo _prestadorRepo;

        #region Construtores

        public PrestadorController(
            IPrestadorRepo prestadorRepo,
            IRequisicaoAtual requisicaoAtual) : base(requisicaoAtual)
        {
            _prestadorRepo = prestadorRepo;
        }

        #endregion

        //#region Métodos públicos
        //[Route("ListarProcedimentoPorFiltroPrestador")]
        //[AllowAnonymous]
        //[HttpGet]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<LoteDto>), StatusCodes.Status200OK)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status401Unauthorized)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status500InternalServerError)]
        //public IActionResult ListarPorFiltro([FromQuery] PrestadorDto filter)
        //    => CriarResposta(_prestadorRepo.ListarPorFiltro(filter));

        //[Route("InserirPrestador")]
        //[AllowAnonymous]
        //[HttpPost]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<LoteDto>), StatusCodes.Status200OK)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status401Unauthorized)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status500InternalServerError)]
        //public IActionResult CriarLote([FromBody] PrestadorDto lote)
        //     => CriarResposta(_prestadorRepo.Criar(lote));


        //[Route("AtualizarPrestador")]
        //[AllowAnonymous]
        //[HttpPut]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<LoteDto>), StatusCodes.Status200OK)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status401Unauthorized)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status500InternalServerError)]
        //public IActionResult AtualizaPrestador([FromBody] PrestadorDto lote)
        //    => CriarResposta(_prestadorRepo.Atualizar(lote));

        //[Route("RemoverPrestador")]
        //[AllowAnonymous]
        //[HttpDelete]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<LoteDto>), StatusCodes.Status200OK)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status401Unauthorized)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status500InternalServerError)]
        //public IActionResult RemoverPrestador([FromQuery] int id)
        //    => CriarResposta(_prestadorRepo.Remover(id));



        //#endregion
    }
}
