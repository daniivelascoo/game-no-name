namespace LaUltimaLlama.Domain.Expeditions;

/// <summary>Derecho a empezar una expedición. Lo emite el servidor tras validar el pago y se consume al usarlo.</summary>
public sealed record ExpeditionTicket(string Id, string Signature, bool Consumed = false)
{
    public ExpeditionTicket Consume() => this with { Consumed = true };
}
