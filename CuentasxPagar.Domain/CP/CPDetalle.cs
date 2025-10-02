namespace CuentasxPagar.Domain.CP;

public record CPDetalle
(
    Guid CPDetalleId,
    string? CuentaContable,
    string? CentroCosto ,
    NaturalezaMovimiento? NaturalezaMovimiento,
    decimal? Valor,
    Tipo? Tipo
);