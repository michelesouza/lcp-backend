using Microsoft.AspNetCore.Cors;
using Omint.Lcp.Utils.Constantes;
using Omint.Lcp.Utils.Http.Interfaces;

namespace Omint.Lcp.Controllers.Base
{
    /// <summary>
    /// Controllers que herdam desta classe terão o CORS habilitado.
    /// </summary>
    [EnableCors(Cors_Constantes.NOME_CORS_POLICY)]
    public class BaseControllerComCors : BaseControllers
    {
        #region Constructor

        public BaseControllerComCors(IRequisicaoAtual requisicaoAtual) : base(requisicaoAtual)
        {
        }

        #endregion
    }
}
