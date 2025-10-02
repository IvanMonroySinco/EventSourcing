using CuentasxPagar.Domain.CP;
using CuentasxPagar.Domain.CP.Commands;

namespace CuentasxPagar.Domain.CPBorrador.Commands;

public record CrearCPBorrador(
    Guid CPBorradorId,
    string Tercero,
    string Factura,
    DateTime Fecha,
    Origen Origen
);

public class CrearCPBorradorHandler(IEventStore eventStore) 
    : CommandHandler<CrearCPBorrador>(eventStore)
{
    public override void Handle(CrearCPBorrador command)
    {
        var CPStream = GetStream<CPBorrador>(command.CPBorradorId);
        CPStream.Append(new CPBorradorCreado(command.Tercero, command.Factura, command.Fecha, command.Origen));
    }
}