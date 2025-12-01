using Omint.Lcp.Utils.Enums;

namespace Omint.Lcp.Services.Jwt
{
    /// <summary>
    /// Classe com os nomes das claims do JWT gerado internamente pela aplicação.
    /// </summary>
    public class ClaimsDoJwtInterno
    {
        /// <summary>
        /// Tipo de token gerado pela aplicação. <see cref="TiposJwtInternoEnum"/>
        /// </summary>
        public const string TIPO_TOKEN = "tipo_token";

        public const string ID_USUARIO = "id_usuario";

        public const string NOME_USUARIO = "nome_usuario";

        public const string EMAIL_USUARIO = "email_usuario";

        /// <summary>
        /// Login usado. Pode variar de acordo com o tipo de autenticação. <br/>
        /// Por exemplo, sendo token do AD, será o apelido do usuário no AdmUser (e-mail sem @omint.com.br). <br/>
        /// </summary>
        public const string LOGIN_USUARIO = "login_usuario";

        /// <summary>
        /// Nos casos onde o JWT é criado a partir de uma URL que serve para autenticação, essa URL é armazenada nessa claim. <br/>
        /// Por exemplo, Busster, links recebidos por e-mail, etc. <br/>
        /// </summary>
        public const string URL_USADA_PARA_LOGIN = "token_busster";
    }
}
