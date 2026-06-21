using System;

namespace SGCamaraMunicipalGrupo27.Models
{
    public class Utilizador
    {
        public int IdUtilizador { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string NomeCompleto { get; set; }
        public string Role { get; set; }
        public DateTime DataCriacao { get; set; }
    }
}
