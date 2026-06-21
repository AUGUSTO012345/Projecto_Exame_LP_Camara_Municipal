using System;

namespace SGCamaraMunicipalGrupo27.Models
{
    public class Pedido : ProcessoMunicipal
    {
        public int IdMunicipe { get; set; }
        public string Descricao { get; set; }

        public override void Processar()
        {
            if (this.Estado == EstadoPedido.Submetido.ToString())
            {
                this.Estado = EstadoPedido.EmAnalise.ToString();
            }
            else if (this.Estado == EstadoPedido.EmAnalise.ToString())
            {
                this.Estado = EstadoPedido.Aprovado.ToString();
            }
        }
    }
}
