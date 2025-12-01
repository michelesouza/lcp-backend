namespace Omint.Lcp.Utils.Constantes
{
    /// <summary>
    /// Todas variáveis de ambiente compartilhadas em services podem ser declaradas aqui. <br/>
    /// Elas podem ser recuperadas de várias fontes ou até mesmo desserializadas usando options pattern. <br/>
    /// </summary>
    public class VariaveisAmbiente
    {
        #region Propriedades

        private readonly IConfiguration _configuration;

        #endregion


        #region Construtor

        public VariaveisAmbiente(
            IConfiguration configuration
        )
        {
            _configuration = configuration;
        }

        #endregion


        #region O4D 

        public string O4D_SENHA => ObterValorPelaKey("O4D_SENHA");
        public string O4D_USUARIO => ObterValorPelaKey("O4D_USUARIO");
        public string O4D_URL => ObterValorPelaKey("O4D_URL");
        public string O4D_COD_SERVICO_GERA_TOKEN => ObterValorPelaKey("O4D_COD_SERVICO_GERA_TOKEN");
        public string O4D_COD_SERVICO_GERA_SESSAO => ObterValorPelaKey("O4D_COD_SERVICO_GERA_SESSAO");

        #endregion


        #region JWT

        public string JWT_EXPIRACAO_HORAS => ObterValorPelaKey("JWT_EXPIRACAO_HORAS");
        public string JWT_CHAVE => ObterValorPelaKey("JWT_CHAVE");
        public string JWT_EXPIRACAO_REFRESH_TOKEN_HORAS => ObterValorPelaKey("JWT_EXPIRACAO_REFRESH_TOKEN_HORAS") ?? "24";

        #endregion


        #region Métodos públicos

        /// <summary>
        /// Dependendo do tipo de deployment ou ambiente, a variável pode estar na configuration (key Vault ou app settings) ou no ambiente
        /// </summary>
        /// <param name="nomeVariavel"></param>
        /// <returns></returns>
        public string ObterValorPelaKey(string nomeVariavel)
        {
            var valorVariavelAmbiente = Environment.GetEnvironmentVariable(nomeVariavel);

            if (string.IsNullOrEmpty(valorVariavelAmbiente))
            {
                valorVariavelAmbiente = _configuration[nomeVariavel];
            }

            return valorVariavelAmbiente ?? "";
        }

        /// <summary>
        /// Usar options pattern para deserializar o valor da variável
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="nomeVariavel"></param>
        /// <returns></returns>
        public T? ObterValorPelaKeyOption<T>(string nomeVariavel)
        {
            var valorEmConfiguracao = _configuration[nomeVariavel];
            if (!string.IsNullOrEmpty(valorEmConfiguracao))
            {
                return _configuration.GetValue<T>(nomeVariavel);
            }
            return default;
        }

        #endregion
    }
}
