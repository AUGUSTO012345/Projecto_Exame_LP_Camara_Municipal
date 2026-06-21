using System;

namespace SGCamaraMunicipalGrupo27.Models
{
    public class Servico
    {
        public int IdServico { get; set; }
        public int IdMunicipe { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public DateTime DataAgendamento { get; set; }
        public string Estado { get; set; }
    }
}
