using System;
using System.Data;
using SGCamaraMunicipalGrupo27.DAL;
using SGCamaraMunicipalGrupo27.Models;
using SGCamaraMunicipalGrupo27.Exceptions;

namespace SGCamaraMunicipalGrupo27.BLL
{
    public class TaxaBLL
    {
        private TaxaDAL taxaDAL = new TaxaDAL();

        public void GerarGuia(Taxa taxa)
        {
            if (taxa.Valor <= 0)
            {
                throw new Exception("O valor da taxa deve ser superior a zero.");
            }

            taxa.EstadoPagamento = EstadoPagamento.Pendente.ToString();
            taxaDAL.GerarGuia(taxa);
        }

        public void RegistarPagamento(int idTaxa)
        {
            taxaDAL.RegistarPagamento(idTaxa, DateTime.Now);
        }

        public void ValidarPagamento(string estadoPagamento)
        {
            if (estadoPagamento != EstadoPagamento.Pago.ToString())
            {
                throw new TaxaNaoPagaException();
            }
        }

        public DataTable ConsultarDivida()
        {
            return taxaDAL.ConsultarDivida();
        }

        public DataTable ListarTodas()
        {
            return taxaDAL.ListarTodas();
        }

        public void Actualizar(Taxa taxa)
        {
            if (taxa.Valor <= 0)
            {
                throw new Exception("O valor da taxa deve ser superior a zero.");
            }
            taxaDAL.Actualizar(taxa);
        }

        public void Eliminar(int idTaxa)
        {
            taxaDAL.Eliminar(idTaxa);
        }
    }
}
