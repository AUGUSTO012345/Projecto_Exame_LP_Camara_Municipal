using System;

namespace SGCamaraMunicipalGrupo27.Exceptions
{
    public class PrazoLegalExcedidoException : Exception
    {
        public PrazoLegalExcedidoException() : base("O prazo legal para esta operação foi excedido.") { }
        public PrazoLegalExcedidoException(string message) : base(message) { }
        public PrazoLegalExcedidoException(string message, Exception inner) : base(message, inner) { }
    }
}
