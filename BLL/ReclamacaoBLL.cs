using System;
using System.Data;
using SGCamaraMunicipalGrupo27.DAL;
using SGCamaraMunicipalGrupo27.Models;

namespace SGCamaraMunicipalGrupo27.BLL
{
    public class ReclamacaoBLL
    {
        private ReclamacaoDAL reclamacaoDAL = new ReclamacaoDAL();

        public void Registar(Reclamacao reclamacao)
        {
            Validar(reclamacao);
            reclamacao.Estado = "Aberta";
            reclamacaoDAL.Registar(reclamacao);
        }

        public void Actualizar(Reclamacao reclamacao)
        {
            Validar(reclamacao);
            reclamacaoDAL.Actualizar(reclamacao);
        }

        public void Eliminar(int idReclamacao)
        {
            reclamacaoDAL.Eliminar(idReclamacao);
        }

        public void AlterarEstado(int idReclamacao, string novoEstado, string responsavel = null)
        {
            reclamacaoDAL.ActualizarEstado(idReclamacao, novoEstado, responsavel);
        }

        public DataTable ListarTodas()
        {
            return reclamacaoDAL.ListarTodas();
        }

        private void Validar(Reclamacao reclamacao)
        {
            if (reclamacao.IdMunicipe <= 0)
                throw new Exception("Deve seleccionar um municípe válido.");

            if (string.IsNullOrWhiteSpace(reclamacao.Descricao))
                throw new Exception("A descrição da reclamação é obrigatória.");
        }
    }
}
