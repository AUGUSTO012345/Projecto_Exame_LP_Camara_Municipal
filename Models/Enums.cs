namespace SGCamaraMunicipalGrupo27.Models
{
    public enum EstadoPedido
    {
        Submetido,
        EmAnalise,
        Aprovado,
        Indeferido
    }

    public enum TipoLicenca
    {
        Habitacao,
        Comercial,
        Industrial
    }

    public enum EstadoLicenca
    {
        Emitida,
        Validada,
        Cancelada,
        Caducada
    }

    public enum EstadoPagamento
    {
        Pendente,
        Pago
    }

    public enum EstadoReclamacao
    {
        Aberta,
        EmResolucao,
        Resolvida
    }

    public enum EstadoServico
    {
        Agendado,
        EmExecucao,
        Realizado,
        Cancelado
    }
}
