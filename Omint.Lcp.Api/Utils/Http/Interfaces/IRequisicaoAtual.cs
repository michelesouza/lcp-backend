using Omint.Lcp.Dtos;

namespace Omint.Lcp.Utils.Http.Interfaces
{
    /// <summary>
    /// Scoped, uma instância por requisição. Usamos para armazenar mensagens de erro geradas durante a requisição para gerar retorno de erro ou sucesso. <br/>
    /// Ou compartilhar dados do usuário logado durante a requisição.
    /// Para usarmos códigos de erro sempre que enviarmos respostas e evitarmos throw de exceptions.
    /// </summary>
    public interface IRequisicaoAtual
    {
        void SetErro(string mensagemErro);

        List<string> GetErros();

        bool TemErros();

        void SetUsuarioLogado(DadosUsuarioDto usuario);

        DadosUsuarioDto? GetUsuarioLogado();

        void LimparErros();
    }
}
