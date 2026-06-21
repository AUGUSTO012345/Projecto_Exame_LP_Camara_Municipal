using System;
using System.Data;
using SGCamaraMunicipalGrupo27.DAL;
using SGCamaraMunicipalGrupo27.Models;
using SGCamaraMunicipalGrupo27.Exceptions;

namespace SGCamaraMunicipalGrupo27.BLL
{
    public class LicencaBLL
    {
        private LicencaDAL licencaDAL = new LicencaDAL();

        public void Emitir(Licenca licenca)
        {
            if (licenca.DataValidade <= licenca.DataEmissao)
            {
                throw new Exception("A data de validade deve ser posterior à data de emissão.");
            }

            licenca.Estado = EstadoLicenca.Emitida.ToString();
            licencaDAL.Emitir(licenca);
        }

        public void Validar(int idLicenca, DateTime dataValidade)
        {
            if (dataValidade < DateTime.Now)
            {
                licencaDAL.ActualizarEstado(idLicenca, EstadoLicenca.Caducada.ToString());
                throw new LicencaCaducadaException();
            }
            else
            {
                licencaDAL.ActualizarEstado(idLicenca, EstadoLicenca.Validada.ToString());
            }
        }

        public void Cancelar(int idLicenca)
        {
            licencaDAL.ActualizarEstado(idLicenca, EstadoLicenca.Cancelada.ToString());
        }

        public DataTable ConsultarTodas()
        {
            return licencaDAL.ListarTodas();
        }

        public void Actualizar(Licenca licenca)
        {
            if (licenca.DataValidade <= licenca.DataEmissao)
            {
                throw new Exception("A data de validade deve ser posterior à data de emissão.");
            }
            licencaDAL.Actualizar(licenca);
        }

        public void Eliminar(int idLicenca)
        {
            licencaDAL.Eliminar(idLicenca);
        }
    }
}
