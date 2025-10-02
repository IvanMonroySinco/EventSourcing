namespace CuentasxPagar.Domain.CP.Commands;

public record EditarCP(
    Guid CPId,
    string Tercero,
    string Factura,
    DateTime Fecha,
    Origen Origen,
    List<CPDetalle> Detalles
);

public class EditarCPHandler(IEventStore eventStore)
    : CommandHandler<EditarCP>(eventStore)
{
    public override void Handle(EditarCP command)
    {
        var CPStream = GetStream<CP>(command.CPId);
        CPStream.Append(new CPEditada(command.Tercero, command.Factura, command.Fecha, command.Origen, command.Detalles));
    }
    
}