using System;
using System.Data;
using SGCamaraMunicipalGrupo27.DAL;
using SGCamaraMunicipalGrupo27.Models;

namespace SGCamaraMunicipalGrupo27.BLL
{
    public class PedidoBLL
    {
        private PedidoDAL pedidoDAL = new PedidoDAL();

        public void Submeter(Pedido pedido)
        {
            if (string.IsNullOrWhiteSpace(pedido.Descricao))
                throw new Exception("A descrição do pedido é obrigatória.");

            if (pedido.IdMunicipe <= 0)
                throw new Exception("Deve seleccionar um municípe.");

            pedido.Estado = EstadoPedido.Submetido.ToString();
            pedidoDAL.Submeter(pedido);
        }

        public void Aprovar(int idPedido)
        {
            pedidoDAL.ActualizarEstado(idPedido, EstadoPedido.Aprovado.ToString());
        }

        public void Rejeitar(int idPedido)
        {
            pedidoDAL.ActualizarEstado(idPedido, EstadoPedido.Indeferido.ToString());
        }

        public void AlterarEstado(int idPedido, string novoEstado)
        {
            pedidoDAL.ActualizarEstado(idPedido, novoEstado);
        }

        public DataTable ConsultarEstado()
        {
            return pedidoDAL.ListarTodos();
        }

        public void Actualizar(Pedido pedido)
        {
            if (string.IsNullOrWhiteSpace(pedido.Descricao))
                throw new Exception("A descrição do pedido é obrigatória.");

            if (pedido.IdMunicipe <= 0)
                throw new Exception("Deve seleccionar um municípe.");

            pedidoDAL.Actualizar(pedido);
        }

        public void Eliminar(int idPedido)
        {
            pedidoDAL.Eliminar(idPedido);
        }
    }
}
