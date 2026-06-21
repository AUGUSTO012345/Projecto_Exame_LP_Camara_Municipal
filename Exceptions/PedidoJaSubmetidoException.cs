using System;

namespace SGCamaraMunicipalGrupo27.Exceptions
{
    public class PedidoJaSubmetidoException : Exception
    {
        public PedidoJaSubmetidoException() : base("Este pedido já foi submetido anteriormente.") { }
        public PedidoJaSubmetidoException(string message) : base(message) { }
        public PedidoJaSubmetidoException(string message, Exception inner) : base(message, inner) { }
    }
}
