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
    public class PrestamoService
    {
        public List<Prestamo> ObtenerTodos()
        {
            try
            {
                using (var context = new BancoContext())
                {
                    return context.Prestamos
                        .Include(p => p.Cliente)
                        .AsNoTracking()
                        .OrderByDescending(p => p.IdPrestamo)
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener la lista de préstamos: {ex.Message}");
            }
        }

        public Prestamo ObtenerPorId(int id)
        {
            try
            {
                using (var context = new BancoContext())
                {
                    return context.Prestamos
                        .Include(p => p.Cliente)
                        .AsNoTracking()
                        .FirstOrDefault(p => p.IdPrestamo == id);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al buscar el préstamo especificado: {ex.Message}");
            }
        }

        public void CrearPrestamo(Prestamo prestamo)
        {
            try
            {
                // VALIDACIONES DEFENSIVAS DE ENTRADA
                if (prestamo == null)
                    throw new ArgumentNullException(nameof(prestamo), "Los datos del préstamo no pueden estar vacíos.");

                if (prestamo.IdCliente <= 0)
                    throw new ArgumentException("Debe asociar un cliente legítimo al préstamo.");

                if (prestamo.Monto <= 0)
                    throw new ArgumentException("El monto del préstamo debe ser estrictamente mayor a cero.");

                if (prestamo.TasaInteres <= 0)
                    throw new ArgumentException("La tasa de interés configurada debe ser mayor al 0%.");

                if (prestamo.PlazoMeses <= 0)
                    throw new ArgumentException("El plazo en meses debe ser al menos de 1 mes.");

                if (prestamo.CuotaMensual <= 0)
                    throw new ArgumentException("El valor de la cuota mensual calculada debe ser mayor a cero.");

                using (var context = new BancoContext())
                {
                    // Invoca tu SP_CrearPrestamo (Mapeo explícito sin fallas de parámetros)
                    context.Database.ExecuteSqlRaw(
                        "EXEC SP_CrearPrestamo @Monto={0}, @TasaInteres={1}, @PlazoMeses={2}, @CuotaMensual={3}, @IdCliente={4}",
                        prestamo.Monto,
                        prestamo.TasaInteres,
                        prestamo.PlazoMeses,
                        prestamo.CuotaMensual,
                        prestamo.IdCliente
                    );
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error en la capa de datos al ejecutar SP_CrearPrestamo: {ex.Message}");
            }
        }

        public void Actualizar(Prestamo prestamoModificado)
        {
            try
            {
                if (prestamoModificado == null)
                    throw new ArgumentNullException(nameof(prestamoModificado), "El objeto préstamo no puede ser nulo.");

                using (var context = new BancoContext())
                {
                    // 1. Buscamos el registro real y original directamente de la BD
                    var prestamoDb = context.Prestamos.Find(prestamoModificado.IdPrestamo);

                    if (prestamoDb == null)
                        throw new Exception("El préstamo que intenta editar ya no existe en la base de datos.");

                    // 2. Modificamos ÚNICAMENTE los valores numéricos y el cliente
                    prestamoDb.Monto = prestamoModificado.Monto;
                    prestamoDb.TasaInteres = prestamoModificado.TasaInteres;
                    prestamoDb.PlazoMeses = prestamoModificado.PlazoMeses;
                    prestamoDb.CuotaMensual = prestamoModificado.CuotaMensual;
                    prestamoDb.IdCliente = prestamoModificado.IdCliente;
                    prestamoDb.Estado = prestamoModificado.Estado;

                    // 3. Guardamos los cambios de forma segura
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                // Esto romperá la cadena y te mostrará el verdadero error de SQL si persiste
                throw new Exception(ex.InnerException != null ? ex.InnerException.Message : ex.Message);
            }
        }

        public void Eliminar(int id)
        {
            try
            {
                using (var context = new BancoContext())
                {
                    var prestamo = context.Prestamos.Find(id);

                    if (prestamo == null)
                        throw new KeyNotFoundException("El código de préstamo seleccionado no existe en el sistema.");

                    context.Prestamos.Remove(prestamo);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al dar de baja el préstamo: {ex.Message}");
            }
        }

        public decimal TotalPrestado()
        {
            try
            {
                using (var context = new BancoContext())
                {
                    // Control analítico: Si la tabla no tiene filas, evita excepciones devolviendo 0 de inmediato
                    if (!context.Prestamos.Any())
                        return 0;

                    return context.Prestamos.Sum(p => p.Monto);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error en consulta analítica de saldo colocado: {ex.Message}");
            }
        }

        public int CantidadPrestamos()
        {
            try
            {
                using (var context = new BancoContext())
                {
                    return context.Prestamos.Count();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al contabilizar el volumen de préstamos: {ex.Message}");
            }
        }
    }
}
