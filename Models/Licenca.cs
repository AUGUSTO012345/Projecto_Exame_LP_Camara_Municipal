using System;

namespace SGCamaraMunicipalGrupo27.Models
{
    public class Licenca
    {
        public int IdLicenca { get; set; }
        public int IdPedido { get; set; }
        public string NumeroLicenca { get; set; }
        public string TipoLicenca { get; set; }
        public DateTime DataEmissao { get; set; }
        public DateTime DataValidade { get; set; }
        public string Estado { get; set; }
    }
}
