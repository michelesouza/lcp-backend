namespace Omint.Lcp.Api.Dtos
{
    public class LoteDto
    {
        public string id_lote { get; set; }
        public long id_process { get; set; }
        public string lote_numero { get; set; }
        public string cd_prestador { get; set; }
        public string lote_protocolo { get; set; }

        public DateTime? lote_data { get; set; }

        public string guia_tipo { get; set; }
        public string lote_status { get; set; }
        public decimal?  lote_valor_apresentado { get; set; }
        public decimal?  lote_valor_pago { get; set; }
        public decimal?  lote_valor_glosado { get; set; }
        public decimal? lote_valor_calculado { get; set; }

        public DateTime? data_pagto { get; set; }
        public string lote_user_name { get; set; }
        public string lote_user_cnpjcpf { get; set; }
        public string lote_tipo_descricao { get; set; }
        public long? lote_tipo_codigo { get; set; }
        public long? id_chamado { get; set; }
        public long? id_atendimento { get; set; }
        public long? id_documento { get; set; }
        public long? nr_processo { get; set; }

        //public GuiaConsultaDto Guia { get; set; }
    }
}
