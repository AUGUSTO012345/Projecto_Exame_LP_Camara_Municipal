using System;
using System.Data;
using SGCamaraMunicipalGrupo27.DAL;
using SGCamaraMunicipalGrupo27.Models;

namespace SGCamaraMunicipalGrupo27.BLL
{
    public class ServicoBLL
    {
        private ServicoDAL servicoDAL = new ServicoDAL();

        public void Agendar(Servico servico)
        {
            Validar(servico);
            servico.Estado = "Agendado";
            servicoDAL.Agendar(servico);
        }

        public void Actualizar(Servico servico)
        {
            Validar(servico);
            servicoDAL.Actualizar(servico);
        }

        public void Eliminar(int idServico)
        {
            servicoDAL.Eliminar(idServico);
        }

        public void AlterarEstado(int idServico, string novoEstado)
        {
            servicoDAL.ActualizarEstado(idServico, novoEstado);
        }

        public DataTable Consultar()
        {
            return servicoDAL.Consultar();
        }

        private void Validar(Servico servico)
        {
            if (servico.IdMunicipe <= 0)
                throw new Exception("Deve seleccionar um municípe válido.");

            if (string.IsNullOrWhiteSpace(servico.Nome))
                throw new Exception("O nome do serviço é obrigatório.");

            if (servico.DataAgendamento < DateTime.Now.Date)
                throw new Exception("A data de agendamento não pode ser no passado.");
        }
    }
}
