namespace CuentasxPagar.Domain.CP;

public class CP : AggregateRoot
{
    public string Tercero { get; private set; }
    public string Factura { get; private set; }
    public DateTime Fecha { get; private set; }
    public Origen Origen { get; private set; }
    
    public List<CPDetalle>? Detalle { get; private set; }
    
}
