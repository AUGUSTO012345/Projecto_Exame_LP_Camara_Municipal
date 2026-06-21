using System;
using System.Data;
using SGCamaraMunicipalGrupo27.DAL;
using SGCamaraMunicipalGrupo27.Models;

namespace SGCamaraMunicipalGrupo27.BLL
{
    public class MunicipeBLL
    {
        private MunicipeDAL municipeDAL = new MunicipeDAL();

        public void Cadastrar(Municipe municipe)
        {
            ValidarMunicipe(municipe);
            municipeDAL.Cadastrar(municipe);
        }

        public void Actualizar(Municipe municipe)
        {
            ValidarMunicipe(municipe);
            municipeDAL.Actualizar(municipe);
        }

        public void Eliminar(int id)
        {
            municipeDAL.Eliminar(id);
        }

        public DataTable Pesquisar(string termo)
        {
            return municipeDAL.Pesquisar(termo);
        }

        public DataTable ListarTodos()
        {
            return municipeDAL.ListarTodos();
        }

        private void ValidarMunicipe(Municipe municipe)
        {
            if (string.IsNullOrWhiteSpace(municipe.Nome))
                throw new Exception("O nome do municípe é obrigatório.");

            if (string.IsNullOrWhiteSpace(municipe.NIF) || municipe.NIF.Length != 10)
                throw new Exception("O NIF deve conter 10 dígitos.");

            if (string.IsNullOrWhiteSpace(municipe.Telefone))
                throw new Exception("O telefone é obrigatório.");
        }
    }
}
