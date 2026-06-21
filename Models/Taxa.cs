using System;

namespace SGCamaraMunicipalGrupo27.Models
{
    public class Taxa
    {
        public int IdTaxa { get; set; }
        public int IdPedido { get; set; }
        public decimal Valor { get; set; }
        public DateTime? DataPagamento { get; set; }
        public string EstadoPagamento { get; set; }
    }
}
