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
    public class GuiaController : BaseControllerComCors
    {

        private readonly IGuiaRepo _guiaRepo;

        //#region Construtores

        public GuiaController(
            IGuiaRepo guiaRepo,
            IRequisicaoAtual requisicaoAtual) : base(requisicaoAtual)
        {
            _guiaRepo = guiaRepo;
        }


        [Route("Editar")]
        [AllowAnonymous]
        [HttpGet]
        [ProducesResponseType(typeof(RespostaPadraoApiDto<GuiaDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status500InternalServerError)]
        public IActionResult Edit([FromQuery] GuiaFilterDto filter)
             => CriarResposta(_guiaRepo.EditGuia(filter));

        //#endregion

        //#region Métodos públicos
        //[Route("CriarGuias")]
        //[AllowAnonymous]
        //[HttpPost]
        //public IActionResult CriarGuia([FromBody] GuiaDto lote)
        //     => CriarResposta(_guiaRepo.Criar(lote));

        //[Route("AtualizarGuia")]
        //[AllowAnonymous]
        //[HttpPut]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<GuiaDto>), StatusCodes.Status200OK)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status401Unauthorized)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status500InternalServerError)]
        //public IActionResult AtualizarGuia([FromBody] GuiaConsultaDto guia)
        //     => CriarResposta(_guiaRepo.Atualizar(guia));

        //[Route("RemoverGuia")]
        //[AllowAnonymous]
        //[HttpDelete]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<GuiaDto>), StatusCodes.Status200OK)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status401Unauthorized)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status500InternalServerError)]
        //public IActionResult RemoverGuia([FromQuery] long id)
        //    => CriarResposta(_guiaRepo.Remover(id));


        //#endregion
    }
}
