namespace Omstring.Lcp.Api.Dtos;

public class NotafiscalDto
{
    public string nr_processo { get; set; }
    public string cd_prestador { get; set; }
    public string cpf_cnpj_prestador { get; set; }
    public string nm_prestador { get; set; }
    public string nf_numero { get; set; }
    public string nf_serie { get; set; }
    public string nf_data_pagto { get; set; }
    public string nf_data_emissao { get; set; }
    public decimal?  nf_valor { get; set; }
    public decimal?  nf_valor_pagamento { get; set; }
    public decimal?  nf_valor_glosado { get; set; }
    public string nr_fatura { get; set; }
    public string st_codigo { get; set; }
    public string st_descricao { get; set; }
    public string cd_tipo_operacao { get; set; }
    public string ds_tipo_operacao { get; set; }
    public string process_id { get; set; }
    public decimal?  lote_valor_apresentado { get; set; }
    public decimal?  lote_valor_pago { get; set; }
    public decimal?  lote_valor_glosado { get; set; }
    public decimal?  lote_valor_calculado { get; set; }

}
