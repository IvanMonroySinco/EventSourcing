namespace CuentasxPagar.Domain.CPBorrador.Commands;

public record AgregarCentroCostos(
    Guid CPBorradorId,
    Guid CPDetalleId,
    string CentroCosto
);

public class AgregarCentroCostosHadler(IEventStore eventStore)
    : CommandHandler<AgregarCentroCostos>(eventStore)
{
    public override void Handle(AgregarCentroCostos command)
    {
        var CPStream = GetStream<CPBorrador>(command.CPBorradorId);
        var CPBorrador = CPStream.GetEntity();
        
        CPStream.Append(new CentroCostosAgregado(command.CPDetalleId, command.CentroCosto));
    }
}