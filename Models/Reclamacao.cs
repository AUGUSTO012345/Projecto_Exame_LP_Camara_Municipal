using System;

namespace SGCamaraMunicipalGrupo27.Models
{
    public class Reclamacao : ProcessoMunicipal
    {
        public int IdMunicipe { get; set; }
        public string Descricao { get; set; }
        public string Responsavel { get; set; }

        public override void Processar()
        {
            if (this.Estado == EstadoReclamacao.Aberta.ToString())
            {
                this.Estado = EstadoReclamacao.EmResolucao.ToString();
            }
            else if (this.Estado == EstadoReclamacao.EmResolucao.ToString())
            {
                this.Estado = EstadoReclamacao.Resolvida.ToString();
            }
        }
    }
}
