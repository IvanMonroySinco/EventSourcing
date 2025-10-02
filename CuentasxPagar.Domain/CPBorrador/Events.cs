using CuentasxPagar.Domain.CP;

namespace CuentasxPagar.Domain.CPBorrador;


public record CPBorradorCreado( string Tercero, string Factura, DateTime Fecha, Origen Origen );

public record CuentaContableAgregada(Guid CPDetalleId, string CuentaContable);
public record FalloAgregarCuantaContable(FalloAgregarCuantaContable.RazonesFallo Razon)
{
    public enum RazonesFallo
    {
        NoEsCuentaAuxiliar,
        CuentaInactiva
    }
}

public record CentroCostosAgregado(Guid CPDetalleId, string CentroCosto);

public record FalloAlAgregarCentroCostos(FalloAlAgregarCentroCostos.RazonesFallo Razon)
{
    public enum RazonesFallo
    {
        CentroCostoInexistente,
        CentroCostoInactivo
    }
}

public record ValorYNaturalezaMovimientoAgregados(Guid CPDetalleId, string NaturalezaMovimiento,decimal Valor);


public record FalloAlAgregarValorYNaturalezaMovimiento(FalloAlAgregarValorYNaturalezaMovimiento.RazonesFallo Razon)
{
    public enum RazonesFallo
    {
        ValorNoValido
    }
}
