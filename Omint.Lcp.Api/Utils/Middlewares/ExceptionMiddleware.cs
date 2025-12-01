using Microsoft.Data.SqlClient;
using Omint.Lcp.Dtos.RespostaPadrao;
using Omint.Lcp.Utils.Constantes;
using Omint.Lcp.Utils.DefaultLogger.Interfaces;
using Omint.Lcp.Utils.Http.Interfaces;
using System.Net;

namespace Omint.Lcp.Utils.Middlewares
{
    public class ExceptionMiddleware
    {
        #region Propriedades

        private readonly RequestDelegate _next;
        private readonly IDefaultAppLogger _logger;
        private IRequisicaoAtual? RequisicaoAtual;

        #endregion


        #region Construtores



        #endregion


        #region Métodos públicos

        public ExceptionMiddleware(RequestDelegate next, IDefaultAppLogger appLog)
        {
            _next = next;
            _logger = appLog;
        }

        #endregion


        #region Métodos públicos

        public async Task Invoke(HttpContext context, IRequisicaoAtual requisicaoAtual)
        {
            RequisicaoAtual = requisicaoAtual;

            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }

        }

        #endregion


        #region Métodos privados

        private async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            try
            {
                var errorResult = new RespostaPadraoApiDto<object>(RequisicaoAtual!.GetErros());

                //errorResult.Erros.Add(CodigosErros.ERRO_INTERNO);
                  errorResult.Erros.Add(ex.Message);
                _logger.Error(ex, CodigosErros.ERRO_INTERNO);

                if (ex is SqlException)
                {
                    // se a procedure está usando throw error com mensagem específica, se quiser propagar o exato erro da procedure, pode usar BUSINESS-Erro e descomentar aqui
                    //if (ex.Message.Contains("BUSINESS-"))
                    //{
                    //    // erro de negócio
                    //    errorResult.Erros.Add(ex.Message.Replace("BUSINESS-", ""));
                    //    _logger.Warn("Erro de negócio");
                    //}
                }

                string? jsonResult;

                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                jsonResult = System.Text.Json.JsonSerializer.Serialize(errorResult, new System.Text.Json.JsonSerializerOptions()
                {
                    PropertyNameCaseInsensitive = true
                });

                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync(jsonResult);

            }
            catch (Exception)
            {

                throw ex;
            }
        }

        #endregion
    }
}
