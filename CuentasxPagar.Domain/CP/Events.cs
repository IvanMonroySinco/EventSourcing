namespace CuentasxPagar.Domain.CP;

public record CPCreado(
    string Tercero,
    string Factura,
    DateTime Fecha,
    Origen Origen,
    List<CPDetalle> Detalles);

public record CPEditada(
    string Tercero,
    string Factura,
    DateTime Fecha,
    Origen Origen,
    List<CPDetalle> Detalles);

public record FalloAlEditarCP(FalloAlEditarCP.RazonesFallo Razon)
{
    public enum RazonesFallo
    {
        NoEsCuentaAuxiliar,
        CuentaInactiva,
        CentroCostoInexistente,
        CentroCostoInactivo,
        ValorNoValido
    }
}