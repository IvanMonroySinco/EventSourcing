namespace CuentasxPagar.Domain.CPBorrador.Commands;

public record AgregarCuantaContable(
    Guid CPBorradorId,
    Guid CPDetalleId,
    string CuentaContable
);

public class AgregarCuentaContableHandler(IEventStore eventStore)
    : CommandHandler<AgregarCuantaContable>(eventStore)
{
    public override void Handle(AgregarCuantaContable command)
    {
        var CPStream = GetStream<CPBorrador>(command.CPBorradorId);
        var CPBorrador = CPStream.GetEntity();

        CPStream.Append(new CuentaContableAgregada(command.CPDetalleId, CPBorrador.CuentaContable));
    }
}