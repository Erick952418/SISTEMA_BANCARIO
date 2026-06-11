using SISTEMA_BANCARIO.Big_Dat.Data;
using SISTEMA_BANCARIO.Big_Dat.Entidades;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SISTEMA_BANCARIO.Big_Dat.Servicios
{
    public class MovimientoService
    {
        // PROTEGIDO PARA BIG DATA: Evita traer el millón de registros
        public List<Movimiento> ObtenerTodos()
        {
            try
            {
                using (var context = new BancoContext())
                {
                    return context.Movimientos
                        .Include(m => m.Cuenta)
                        .AsNoTracking()
                        .OrderByDescending(m => m.IdMovimiento) // Ordenación veloz por llave primaria
                        .Take(100) // BLINDAJE: Solo muestra las últimas 100 operaciones globales en el UI
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error de rendimiento al recuperar auditoría visual de movimientos: {ex.Message}");
            }
        }

        public Movimiento ObtenerPorId(long id)
        {
            try
            {
                if (id <= 0)
                    throw new ArgumentException("El código de movimiento proporcionado no es válido.");

                using (var context = new BancoContext())
                {
                    return context.Movimientos
                        .Include(m => m.Cuenta)
                        .AsNoTracking()
                        .FirstOrDefault(m => m.IdMovimiento == id);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al localizar la transacción financiera: {ex.Message}");
            }
        }

        // OPTIMIZADO: Evita saturar la memoria si una cuenta registra alta actividad
        public List<Movimiento> ObtenerPorCuenta(int idCuenta)
        {
            try
            {
                if (idCuenta <= 0)
                    throw new ArgumentException("Debe ingresar un código de cuenta válido.");

                using (var context = new BancoContext())
                {
                    return context.Movimientos
                        .Where(m => m.IdCuenta == idCuenta)
                        .AsNoTracking()
                        .OrderByDescending(m => m.FechaMovimiento)
                        .Take(100) // BLINDAJE: Límite de extracto bancario estándar
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al compilar el estado de cuenta: {ex.Message}");
            }
        }

        // OPTIMIZADO: Filtro por rango de tiempo para aprovechar los índices de SQL Server
        public List<Movimiento> ObtenerPorFecha(DateTime fecha)
        {
            try
            {
                // Define los límites exactos del día consultado
                DateTime inicioDia = fecha.Date;
                DateTime finDia = fecha.Date.AddDays(1).AddTicks(-1);

                using (var context = new BancoContext())
                {
                    return context.Movimientos
                        .Where(m => m.FechaMovimiento >= inicioDia && m.FechaMovimiento <= finDia)
                        .AsNoTracking()
                        .OrderByDescending(m => m.FechaMovimiento)
                        .Take(200) // Pone un techo para proteger el DataGridView
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al filtrar transacciones por rango cronológico: {ex.Message}");
            }
        }

        public List<Movimiento> ObtenerUltimos(int cantidad)
        {
            try
            {
                if (cantidad <= 0)
                    throw new ArgumentException("La cantidad solicitada debe ser mayor a cero.");

                if (cantidad > 500)
                    throw new ArgumentException("Por seguridad visual, no se permite renderizar más de 500 filas simultáneas.");

                using (var context = new BancoContext())
                {
                    return context.Movimientos
                        .AsNoTracking()
                        .OrderByDescending(m => m.FechaMovimiento)
                        .Take(cantidad)
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error en paginación a demanda: {ex.Message}");
            }
        }

        // OPTIMIZADO: Suma directa en el motor de SQL Server sin descarga de datos
        public decimal TotalMovidoHoy()
        {
            try
            {
                DateTime inicioHoy = DateTime.Today;
                DateTime finHoy = DateTime.Today.AddDays(1).AddTicks(-1);

                using (var context = new BancoContext())
                {
                    return context.Movimientos
                        .Where(m => m.FechaMovimiento >= inicioHoy && m.FechaMovimiento <= finHoy)
                        .Sum(m => (decimal?)m.Monto) ?? 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al computar el arqueo de caja de hoy: {ex.Message}");
            }
        }

        public int CantidadMovimientosHoy()
        {
            try
            {
                DateTime inicioHoy = DateTime.Today;
                DateTime finHoy = DateTime.Today.AddDays(1).AddTicks(-1);

                using (var context = new BancoContext())
                {
                    return context.Movimientos
                        .Count(m => m.FechaMovimiento >= inicioHoy && m.FechaMovimiento <= finHoy);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error analítico en el conteo de actividad diaria: {ex.Message}");
            }
        }

        public decimal MontoMaximo()
        {
            try
            {
                using (var context = new BancoContext())
                {
                    if (!context.Movimientos.Any())
                        return 0;

                    return context.Movimientos.Max(m => m.Monto);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al consultar el techo transaccional: {ex.Message}");
            }
        }

        public decimal MontoMinimo()
        {
            try
            {
                using (var context = new BancoContext())
                {
                    if (!context.Movimientos.Any())
                        return 0;

                    return context.Movimientos.Min(m => m.Monto);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al consultar el suelo transaccional: {ex.Message}");
            }
        }

        public decimal PromedioMovimientos()
        {
            try
            {
                using (var context = new BancoContext())
                {
                    if (!context.Movimientos.Any())
                        return 0;

                    return context.Movimientos.Average(m => m.Monto);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error analítico en el cálculo del ticket promedio: {ex.Message}");
            }
        }

        public int TotalMovimientos()
        {
            try
            {
                using (var context = new BancoContext())
                {
                    return context.Movimientos.Count();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error de infraestructura al computar el tamaño de la tabla: {ex.Message}");
            }
        }
    }
}
