namespace Omint.Lcp.Api.Dtos
{
    public class GuiaDto
    {
        public string id { get; set; }
        public string cd_mindware { get; set; }
        public string nr_guia_tiss { get; set; }
        public string dt_uso { get; set; }
        public string tp_atendimento { get; set; }
        public string cd_servico { get; set; }
        public string via_codigo { get; set; }
        public string cd_procedimento { get; set; }

        public string cd_procedimento_informado { get; set; }

        public string cd_patologia { get; set; }

        public string id_autorizacao { get; set; }

        public string sq_autorizacao { get; set; }

        public string tp_stringernacao { get; set; }
        public string vl_apresentado { get; set; }
        public string qt_uso { get; set; }
        public string vl_calculado { get; set; }

        public string vl_glosado { get; set; }

        public string vl_pago { get; set; }

        public string cd_crm_medico { get; set; }

        public string dc_crm_medico { get; set; }

        public string uf_crm_medico { get; set; }

        public string cd_especialidade { get; set; }

        public string cd_autorizado_pago { get; set; }

        public string nm_autorizado_pago { get; set; }
        public string profissional_nome { get; set; }
        public string profissional_sigla { get; set; }
        public string profissional_numero { get; set; }
        public string profissional_uf { get; set; }
    }
}
