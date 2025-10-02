namespace CuentasxPagar.Domain.CP.Commands;

public record GuardadoCPBorrador(
    Guid CPId,
    string Tercero,
    string Factura,
    DateTime Fecha,
    Origen Origen,
    List<CPDetalle> Detalles);

public class GuardadoCPBorradorHandler(IEventStore eventStore)
: CommandHandler<GuardadoCPBorrador>(eventStore) 
{
    public override void Handle(GuardadoCPBorrador command)
    {
        var CPStream = GetStream<CP>(command.CPId);
        CPStream.Append(new CPCreado(command.Tercero, command.Factura, command.Fecha, command.Origen, command.Detalles));
        
    }
}