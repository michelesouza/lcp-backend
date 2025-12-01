using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Omint.Lcp.Controllers.Base;
using Omint.Lcp.Dtos.Requests;
using Omint.Lcp.Dtos.Responses;
using Omint.Lcp.Dtos.RespostaPadrao;
using Omint.Lcp.Services.Jwt.Interfaces;
using Omint.Lcp.Utils.Constantes;
using Omint.Lcp.Utils.Http.Interfaces;

namespace Omint.Lcp.Controllers
{
    [AllowAnonymous]
    [Route("api/[controller]")]
    [ApiController]
    public class AutenticacaoController : BaseControllerComCors
    {
        #region Propriedades

        private readonly IGeradorTokenJwtService _geradorJwtToken;

        #endregion


        #region Construtores

        public AutenticacaoController(
            IRequisicaoAtual requisicaoAtual,
            IGeradorTokenJwtService geradorJwtToken
            ) : base(requisicaoAtual)
        {

            _geradorJwtToken = geradorJwtToken;
        }

        #endregion


        #region Métodos públicos





        #endregion
    }
}
