using SISTEMA_BANCARIO.Big_Dat.Data;
using SISTEMA_BANCARIO.Big_Dat.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace SISTEMA_BANCARIO.Big_Dat.Servicios
{
    public class TarjetaService
    {
        public List<Tarjeta> ObtenerTodas()
        {
            try
            {
                using (var context = new BancoContext())
                {
                    return context.Tarjetas
                        .Include(t => t.Cliente)
                        .AsNoTracking()
                        .OrderByDescending(t => t.IdTarjeta)
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener el catálogo general de tarjetas: {ex.Message}");
            }
        }

        public Tarjeta ObtenerPorId(int id)
        {
            try
            {
                using (var context = new BancoContext())
                {
                    return context.Tarjetas
                        .Include(t => t.Cliente)
                        .AsNoTracking()
                        .FirstOrDefault(t => t.IdTarjeta == id);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al buscar la tarjeta especificada: {ex.Message}");
            }
        }

        public void CrearTarjeta(Tarjeta tarjeta)
        {
            try
            {
                // VALIDACIONES DEFENSIVAS DE ENTRADA
                if (tarjeta == null)
                    throw new ArgumentNullException(nameof(tarjeta), "Los datos de la tarjeta no pueden ser nulos.");

                if (string.IsNullOrWhiteSpace(tarjeta.NumeroTarjeta))
                    throw new ArgumentException("El número físico de la tarjeta es un campo obligatorio.");

                if (tarjeta.IdCliente <= 0)
                    throw new ArgumentException("Debe asignar un cliente válido para poder emitir el plástico.");

                if (tarjeta.LimiteCredito <= 0)
                    throw new ArgumentException("El límite de crédito asignado debe ser estrictamente superior a cero.");

                using (var context = new BancoContext())
                {
                    // Invoca tu SP_CrearTarjeta con mapeo posicional seguro
                    context.Database.ExecuteSqlRaw(
                        "EXEC SP_CrearTarjeta @NumeroTarjeta={0}, @TipoTarjeta={1}, @LimiteCredito={2}, @IdCliente={3}",
                        tarjeta.NumeroTarjeta,
                        tarjeta.TipoTarjeta ?? "Clásica", // Valor por defecto seguro si el combo visual viene vacío
                        tarjeta.LimiteCredito,
                        tarjeta.IdCliente
                    );
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al ejecutar SP_CrearTarjeta en el servidor: {ex.Message}");
            }
        }

        public void Actualizar(Tarjeta tarjetaModificada)
        {
            try
            {
                if (tarjetaModificada == null)
                    throw new ArgumentNullException(nameof(tarjetaModificada), "El objeto tarjeta a actualizar no puede ser nulo.");

                using (var context = new BancoContext())
                {
                    // 1. Buscamos el registro real guardado en la base de datos
                    var tarjetaDb = context.Tarjetas.Find(tarjetaModificada.IdTarjeta);

                    if (tarjetaDb == null)
                        throw new KeyNotFoundException("La tarjeta que intenta modificar ya no existe en la base de datos.");

                    // 2. Actualizamos de manera controlada y segura SOLO las propiedades permitidas
                    tarjetaDb.TipoTarjeta = tarjetaModificada.TipoTarjeta ?? "Clásica";
                    tarjetaDb.LimiteCredito = tarjetaModificada.LimiteCredito;
                    tarjetaDb.SaldoUtilizado = tarjetaModificada.SaldoUtilizado;
                    tarjetaDb.Estado = tarjetaModificada.Estado;
                    tarjetaDb.IdCliente = tarjetaModificada.IdCliente; // Mantenemos la relación correcta del cliente

                    // Nota: No tocamos el NumeroTarjeta para evitar que alteren la identidad física del plástico.

                    // 3. Guardamos los cambios de manera limpia
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                // Si hay un error interno en la BD, desglosamos el InnerException para que te diga el motivo real
                throw new Exception(ex.InnerException != null ? ex.InnerException.Message : ex.Message);
            }
        }

        public void Eliminar(int id)
        {
            try
            {
                using (var context = new BancoContext())
                {
                    var tarjeta = context.Tarjetas.Find(id);

                    if (tarjeta == null)
                        throw new KeyNotFoundException("La tarjeta que intenta dar de baja no existe en los registros.");

                    context.Tarjetas.Remove(tarjeta);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al eliminar la tarjeta de crédito: {ex.Message}");
            }
        }

        public decimal ObtenerCreditoDisponible(int idTarjeta)
        {
            try
            {
                using (var context = new BancoContext())
                {
                    var tarjeta = context.Tarjetas
                        .AsNoTracking()
                        .FirstOrDefault(t => t.IdTarjeta == idTarjeta);

                    if (tarjeta == null)
                        throw new KeyNotFoundException("Tarjeta no encontrada para el cálculo de fondos disponibles.");

                    return tarjeta.LimiteCredito - tarjeta.SaldoUtilizado;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al calcular crédito disponible: {ex.Message}");
            }
        }

        public decimal ObtenerPorcentajeUso(int idTarjeta)
        {
            try
            {
                using (var context = new BancoContext())
                {
                    var tarjeta = context.Tarjetas
                        .AsNoTracking()
                        .FirstOrDefault(t => t.IdTarjeta == idTarjeta);

                    if (tarjeta == null)
                        throw new KeyNotFoundException("Tarjeta no encontrada para el cálculo de porcentaje de uso.");

                    if (tarjeta.LimiteCredito <= 0)
                        return 0;

                    return (tarjeta.SaldoUtilizado * 100) / tarjeta.LimiteCredito;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al calcular porcentaje de uso: {ex.Message}");
            }
        }

        public int CantidadTarjetas()
        {
            try
            {
                using (var context = new BancoContext())
                {
                    return context.Tarjetas.Count();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al contabilizar el inventario de tarjetas: {ex.Message}");
            }
        }

        public decimal TotalCreditoOtorgado()
        {
            try
            {
                using (var context = new BancoContext())
                {
                    if (!context.Tarjetas.Any())
                        return 0;

                    return context.Tarjetas.Sum(t => t.LimiteCredito);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error analítico en la suma de límites de riesgo otorgados: {ex.Message}");
            }
        }
    }
}
