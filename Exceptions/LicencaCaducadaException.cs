using System;

namespace SGCamaraMunicipalGrupo27.Exceptions
{
    public class LicencaCaducadaException : Exception
    {
        public LicencaCaducadaException() : base("A licença encontra-se caducada.") { }
        public LicencaCaducadaException(string message) : base(message) { }
        public LicencaCaducadaException(string message, Exception inner) : base(message, inner) { }
    }
}
