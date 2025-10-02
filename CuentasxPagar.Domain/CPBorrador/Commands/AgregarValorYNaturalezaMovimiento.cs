namespace CuentasxPagar.Domain.CPBorrador.Commands;

public record AgregarValorYNaturalezaMovimiento(
    Guid CPBorradorId,
    Guid CPDetalleId,
    string NaturalezaMovimiento,
    decimal Valor
);

public class AgregarValorYNaturalezaMovimientoHandler(IEventStore eventStore)
: CommandHandler<AgregarValorYNaturalezaMovimiento>(eventStore)
{
    public override void Handle(AgregarValorYNaturalezaMovimiento command)
    {
        var CPStream = GetStream<CPBorrador>(command.CPBorradorId);
        var CPBorrador = CPStream.GetEntity();

        if (command.Valor <= 0)
        {
            CPStream.Append(new FalloAlAgregarValorYNaturalezaMovimiento(FalloAlAgregarValorYNaturalezaMovimiento.RazonesFallo.ValorNoValido));
        }
        else
        {
            CPStream.Append(new ValorYNaturalezaMovimientoAgregados(command.CPDetalleId, command.NaturalezaMovimiento, command.Valor));
        }
    }
}