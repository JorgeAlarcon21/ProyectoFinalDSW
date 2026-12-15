
using AgroStock.Data;
using AgroStock.Models;
using Microsoft.EntityFrameworkCore;

namespace AgroStock.Services
{
    // Datos de cada lote seleccionado en el carrito
    public record ItemSalida(
        int IdLote,
        decimal Cantidad
    );

    public class SalidaService
    {
        private readonly ApplicationDbContext _context;

        public SalidaService(ApplicationDbContext context)
        {
            _context = context;
        }

        // REGISTRAR SALIDA DE INVENTARIO
        public async Task<int> RegistrarSalidaAsync(
            string idUsuario,
            string? observaciones,
            List<ItemSalida> items)
        {
            // ==========================================
            // 1. VALIDACIONES INICIALES
            // ==========================================

            if (string.IsNullOrWhiteSpace(idUsuario))
            {
                throw new InvalidOperationException(
                    "No se identificó al usuario.");
            }

            if (items == null || items.Count == 0)
            {
                throw new InvalidOperationException(
                    "Debe agregar al menos un lote.");
            }

            if (observaciones != null &&
                observaciones.Length > 250)
            {
                throw new InvalidOperationException(
                    "Las observaciones no pueden superar 250 caracteres.");
            }

            if (items.Any(i => i.IdLote <= 0))
            {
                throw new InvalidOperationException(
                    "Existe un lote inválido.");
            }

            if (items.Any(i =>
                i.Cantidad <= 0 ||
                i.Cantidad > 9999999999.99m ||
                decimal.Round(i.Cantidad, 2) != i.Cantidad))
            {
                throw new InvalidOperationException(
                    "Las cantidades deben ser positivas y tener máximo dos decimales.");
            }

            if (items.GroupBy(i => i.IdLote)
                .Any(g => g.Count() > 1))
            {
                throw new InvalidOperationException(
                    "No puede repetir un lote en la misma salida.");
            }

            decimal totalCantidad =
                items.Sum(i => i.Cantidad);

            // ==========================================
            // 2. INICIAR TRANSACCION
            // ==========================================

            await using var transaccion =
                await _context.Database.BeginTransactionAsync();

            try
            {
                // ======================================
                // 3. REGISTRAR CABECERA
                // ======================================

                var salida = new Salida
                {
                    FechaSalida = DateTime.Now,
                    IdUsuario = idUsuario,
                    Observaciones = observaciones?.Trim(),
                    TotalCantidad = totalCantidad
                };

                _context.Salidas.Add(salida);

                await _context.SaveChangesAsync();

                // ======================================
                // 4. PROCESAR LOTES SELECCIONADOS
                // ======================================

                foreach (var item in items
                    .OrderBy(i => i.IdLote))
                {
                    // Descontar stock solo si existe
                    // cantidad suficiente en SQL Server

                    int filasAfectadas = await _context.Lotes
                        .Where(l =>
                            l.IdLote == item.IdLote &&
                            l.Stock >= item.Cantidad)
                        .ExecuteUpdateAsync(setters =>
                            setters.SetProperty(
                                l => l.Stock,
                                l => l.Stock - item.Cantidad));

                    if (filasAfectadas != 1)
                    {
                        throw new InvalidOperationException(
                            $"El lote con ID {item.IdLote} " +
                            "no existe o tiene stock insuficiente.");
                    }

                    // Obtener el stock posterior al descuento

                    var lote = await _context.Lotes
                        .AsNoTracking()
                        .SingleAsync(l =>
                            l.IdLote == item.IdLote);

                    decimal stockPosterior = lote.Stock;

                    decimal stockAnterior =
                        stockPosterior + item.Cantidad;

                    // Registrar detalle de la salida

                    var detalle = new SalidaDetalle
                    {
                        IdSalida = salida.IdSalida,
                        IdLote = item.IdLote,
                        Cantidad = item.Cantidad,
                        StockAnterior = stockAnterior,
                        StockPosterior = stockPosterior
                    };

                    _context.SalidaDetalles.Add(detalle);
                }

                // ======================================
                // 5. GUARDAR DETALLES
                // ======================================

                await _context.SaveChangesAsync();

                // ======================================
                // 6. COMMIT
                // ======================================

                await transaccion.CommitAsync();

                return salida.IdSalida;
            }
            catch
            {
                // ======================================
                // 7. ROLLBACK
                // ======================================

                await transaccion.RollbackAsync();

                _context.ChangeTracker.Clear();

                throw;
            }
        }
    }
}
