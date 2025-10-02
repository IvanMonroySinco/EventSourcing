using CuentasxPagar.Domain.CP;

namespace CuentasxPagar.Domain.CPBorrador;

public class CPBorrador: AggregateRoot
{
    public string Tercero { get; private set; }
    public string Factura { get; private set; }
    public DateTime Fecha { get; private set; }
    public Origen Origen { get; private set; }
    
    public string? CuentaContable {get; private set;}
    public string? CentroCosto {get; private set;}
    public NaturalezaMovimiento? NaturalezaMovimiento { get; private set; }
    public decimal? Valor {get; private set;}
    public Tipo? Tipo {get; private set;}
}
