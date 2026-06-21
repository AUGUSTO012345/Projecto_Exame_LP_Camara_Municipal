using System;

namespace SGCamaraMunicipalGrupo27.Exceptions
{
    public class TaxaNaoPagaException : Exception
    {
        public TaxaNaoPagaException() : base("A taxa não foi paga. Operação não permitida.") { }
        public TaxaNaoPagaException(string message) : base(message) { }
        public TaxaNaoPagaException(string message, Exception inner) : base(message, inner) { }
    }
}
