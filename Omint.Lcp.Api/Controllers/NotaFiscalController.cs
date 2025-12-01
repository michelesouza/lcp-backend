//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Omint.Lcp.Api.Dtos;
//using Omint.Lcp.Api.Repositorios.Interfaces;
//using Omint.Lcp.Controllers.Base;
//using Omint.Lcp.Dtos;
//using Omint.Lcp.Dtos.O4d;
//using Omint.Lcp.Dtos.RespostaPadrao;
//using Omint.Lcp.Repositorios;
//using Omint.Lcp.Utils.Constantes;
//using Omint.Lcp.Utils.Http.Interfaces;
//using Omstring.Lcp.Api.Dtos;

//namespace Omint.Lcp.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class NotaFiscalController : BaseControllerComCors
//    {

//        private readonly INotaFiscalRepo _notaFiscalRepo;

//        #region Construtores

//        public NotaFiscalController(
//            INotaFiscalRepo notaFicalRepo,
//            IRequisicaoAtual requisicaoAtual) : base(requisicaoAtual)
//        {
//            _notaFiscalRepo = notaFicalRepo;
//        }

//        #endregion

//        #region Métodos públicos


//        [Route("AssociarNotafiscalGuia")]
//        [AllowAnonymous]
//        [HttpPost]
//        [ProducesResponseType(typeof(RespostaPadraoApiDto<GuiaDto>), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status400BadRequest)]
//        [ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status401Unauthorized)]
//        [ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status500InternalServerError)]
//        public IActionResult AssociarNotafiscal([FromQuery] NotafiscalDto notafiscal)
//            => CriarResposta(_notaFiscalRepo.AssociarNotafiscal(notafiscal));


//        [Route("AlterarNotafiscal")]
//        [AllowAnonymous]
//        [HttpPut]
//        [ProducesResponseType(typeof(RespostaPadraoApiDto<GuiaDto>), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status400BadRequest)]
//        [ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status401Unauthorized)]
//        [ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status500InternalServerError)]
//        public IActionResult AlterarNotafiscal([FromBody] NotafiscalDto notafiscal)
//           => CriarResposta(_notaFiscalRepo.AlterarNotafiscal(notafiscal));
        
//        [Route("RemoverNotafiscal")]
//        [AllowAnonymous]
//        [HttpDelete]
//        [ProducesResponseType(typeof(RespostaPadraoApiDto<GuiaDto>), StatusCodes.Status200OK)]
//        [ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status400BadRequest)]
//        [ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status401Unauthorized)]
//        [ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status500InternalServerError)]
//        public IActionResult Remover([FromQuery] int id)
//           => CriarResposta(_notaFiscalRepo.Remover(id));

//        #endregion
//    }
//}
