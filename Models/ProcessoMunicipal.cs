using System;
using SGCamaraMunicipalGrupo27.Interfaces;

namespace SGCamaraMunicipalGrupo27.Models
{
    public abstract class ProcessoMunicipal : IProcessavel
    {
        public int Id { get; set; }
        public DateTime DataCriacao { get; set; }
        public string Estado { get; set; }

        public virtual void Processar()
        {
        }
    }
}
