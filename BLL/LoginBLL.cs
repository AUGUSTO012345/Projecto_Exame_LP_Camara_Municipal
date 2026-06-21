using System;
using SGCamaraMunicipalGrupo27.DAL;
using SGCamaraMunicipalGrupo27.Models;

namespace SGCamaraMunicipalGrupo27.BLL
{
    public class LoginBLL
    {
        private UtilizadorDAL utilizadorDAL = new UtilizadorDAL();

        public Utilizador Autenticar(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                throw new Exception("Preencha todos os campos.");
            }

            Utilizador user = utilizadorDAL.Autenticar(username, password);

            if (user == null)
            {
                throw new Exception("Credenciais inválidas.");
            }

            return user;
        }
    }
}
