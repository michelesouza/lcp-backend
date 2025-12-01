using Omint.Lcp.Dtos;
using Omint.Lcp.Utils.Http.Interfaces;

namespace Omint.Lcp.Utils.Http
{
    public class RequisicaoAtual : IRequisicaoAtual
    {
        #region Propriedades

        readonly List<string> _erros = new();
        private DadosUsuarioDto? _usuarioLogado;
        readonly Guid Id = Guid.NewGuid();

        #endregion


        #region Construtores

        public RequisicaoAtual()
        {
        }

        #endregion


        #region Métodos públicos

        public List<string> GetErros()
        {
            return _erros;
        }

        public void SetErro(string mensagemErro)
        {
            _erros.Add(mensagemErro);
        }

        public void SetUsuarioLogado(DadosUsuarioDto usuario)
        {
            _usuarioLogado = usuario;
        }

        public DadosUsuarioDto? GetUsuarioLogado()
        {
            return _usuarioLogado;
        }

        public bool TemErros()
        {
            return _erros.Any();
        }

        public void LimparErros()
        {
            _erros.Clear();
        }

        #endregion
    }
}
