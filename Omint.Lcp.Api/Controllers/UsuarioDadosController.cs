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
    public class UsuarioDadosController : BaseControllerComCors
    {

        private readonly IDadosUsuarioRepo _dadosUsuarioRepo;

        #region Construtores

        public UsuarioDadosController(
            IDadosUsuarioRepo dadosUsuarioRepo,
            IRequisicaoAtual requisicaoAtual) : base(requisicaoAtual)
        {
            _dadosUsuarioRepo = dadosUsuarioRepo;
        }

        #endregion

        //#region Métodos públicos
        //[Route("ListarUsuarios")]
        //[AllowAnonymous]
        //[HttpGet]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<DadosUsuarioDto>), StatusCodes.Status200OK)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<DadosUsuarioDto>), StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<DadosUsuarioDto>), StatusCodes.Status401Unauthorized)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<DadosUsuarioDto>), StatusCodes.Status500InternalServerError)]
        //public IActionResult ListarPorFiltro([FromQuery] DadosUsuarioDto filter)
        //    => CriarResposta(_dadosUsuarioRepo.ListarPorFiltro(filter));

        //[Route("InserirUsuario")]
        //[AllowAnonymous]
        //[HttpPost]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<DadosUsuarioDto>), StatusCodes.Status200OK)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<DadosUsuarioDto>), StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<DadosUsuarioDto>), StatusCodes.Status401Unauthorized)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<DadosUsuarioDto>), StatusCodes.Status500InternalServerError)]
        //public IActionResult CriarProcedimento([FromBody] DadosUsuarioDto lote)
        //     => CriarResposta(_dadosUsuarioRepo.Criar(lote));


        //[Route("AtualizarUsuario")]
        //[AllowAnonymous]
        //[HttpPut]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<DadosUsuarioDto>), StatusCodes.Status200OK)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<DadosUsuarioDto>), StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<DadosUsuarioDto>), StatusCodes.Status401Unauthorized)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<DadosUsuarioDto>), StatusCodes.Status500InternalServerError)]
        //public IActionResult AtualizaProcedimento([FromBody] DadosUsuarioDto lote)
        //    => CriarResposta(_dadosUsuarioRepo.Atualizar(lote));

        //[Route("RemoverUsuario")]
        //[AllowAnonymous]
        //[HttpDelete]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<DadosUsuarioDto>), StatusCodes.Status200OK)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<DadosUsuarioDto>), StatusCodes.Status400BadRequest)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<DadosUsuarioDto>), StatusCodes.Status401Unauthorized)]
        //[ProducesResponseType(typeof(RespostaPadraoApiDto<DadosUsuarioDto>), StatusCodes.Status500InternalServerError)]
        //public IActionResult RemoverProcedimento([FromQuery] int id)
        //    => CriarResposta(_dadosUsuarioRepo.Remover(id));



        //#endregion
    }
}
