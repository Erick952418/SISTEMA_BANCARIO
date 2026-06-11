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
    public class CuentaService
    {
        public List<Cuenta> ObtenerTodas()
        {
            try
            {
                using (var context = new BancoContext())
                {
                    return context.Cuentas
                        .Include(c => c.Cliente)
                        .AsNoTracking()
                        .OrderByDescending(c => c.IdCuenta)
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener la lista global de cuentas: {ex.Message}");
            }
        }

        public Cuenta ObtenerPorId(int id)
        {
            try
            {
                using (var context = new BancoContext())
                {
                    return context.Cuentas
                        .Include(c => c.Cliente)
                        .AsNoTracking()
                        .FirstOrDefault(c => c.IdCuenta == id);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al buscar la cuenta especificada: {ex.Message}");
            }
        }

        public void CrearCuenta(Cuenta cuenta)
        {
            try
            {
                // VALIDACIÓN DEFENSIVA: Evita parámetros nulos
                if (cuenta == null)
                    throw new ArgumentNullException(nameof(cuenta), "Los datos de la cuenta no pueden estar vacíos.");

                if (string.IsNullOrWhiteSpace(cuenta.NumeroCuenta))
                    throw new ArgumentException("El número de cuenta es un campo obligatorio.");

                if (cuenta.IdCliente <= 0)
                    throw new ArgumentException("Debe asignar un cliente válido a la cuenta.");

                using (var context = new BancoContext())
                {
                    context.Database.ExecuteSqlRaw(
                        "EXEC SP_CrearCuenta @NumeroCuenta={0}, @TipoCuenta={1}, @IdCliente={2}",
                        cuenta.NumeroCuenta,
                        cuenta.TipoCuenta ?? "Ahorros", // Valor por defecto seguro si viene nulo
                        cuenta.IdCliente
                    );
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al ejecutar SP_CrearCuenta: {ex.Message}");
            }
        }

        public void Depositar(int idCuenta, decimal monto)
        {
            try
            {
                // VALIDACIÓN DE NEGOCIO: Impide montos inválidos en el flujo de efectivo
                if (monto <= 0)
                    throw new ArgumentException("El monto a depositar debe ser estrictamente mayor a cero.");

                using (var context = new BancoContext())
                {
                    context.Database.ExecuteSqlRaw(
                        "EXEC SP_Deposito @IdCuenta={0}, @Monto={1}",
                        idCuenta,
                        monto
                    );
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al procesar el depósito: {ex.Message}");
            }
        }

        public void Retirar(int idCuenta, decimal monto)
        {
            try
            {
                // VALIDACIÓN DE NEGOCIO: Evita que se altere el saldo negativamente
                if (monto <= 0)
                    throw new ArgumentException("El monto a retirar debe ser estrictamente mayor a cero.");

                using (var context = new BancoContext())
                {
                    context.Database.ExecuteSqlRaw(
                        "EXEC SP_Retiro @IdCuenta={0}, @Monto={1}",
                        idCuenta,
                        monto
                    );
                }
            }
            catch (Exception ex)
            {
                // Si tu SP lanza un RAISERROR por fondos insuficientes, se atrapará limpiamente aquí
                throw new Exception($"Operación de retiro rechazada: {ex.Message}");
            }
        }

        public void Transferir(int cuentaOrigen, int cuentaDestino, decimal monto)
        {
            try
            {
                // VALIDACIONES DE SEGURIDAD BANCARIA
                if (monto <= 0)
                    throw new ArgumentException("El monto a transferir debe ser estrictamente mayor a cero.");

                if (cuentaOrigen == cuentaDestino)
                    throw new ArgumentException("Operación inválida: La cuenta de origen no puede ser igual a la cuenta de destino.");

                using (var context = new BancoContext())
                {
                    context.Database.ExecuteSqlRaw(
                        "EXEC SP_Transferencia @CuentaOrigen={0}, @CuentaDestino={1}, @Monto={2}",
                        cuentaOrigen,
                        cuentaDestino,
                        monto
                    );
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Transacción bancaria fallida: {ex.Message}");
            }
        }

        public void DesactivarCuenta(int idCuenta)
        {
            try
            {
                using (var context = new BancoContext())
                {
                    context.Database.ExecuteSqlRaw(
                        "EXEC SP_DesactivarCuenta @IdCuenta={0}",
                        idCuenta
                    );
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al cambiar el estado de la cuenta: {ex.Message}");
            }
        }

        public decimal ConsultarSaldo(int idCuenta)
        {
            try
            {
                using (var context = new BancoContext())
                {
                    var cuenta = context.Cuentas
                        .AsNoTracking()
                        .FirstOrDefault(c => c.IdCuenta == idCuenta);

                    if (cuenta == null)
                        throw new KeyNotFoundException("La cuenta solicitada no existe en los registros de Finanzas Atlanta.");

                    return cuenta.Saldo;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error de consulta analítica de saldo: {ex.Message}");
            }
        }

        // OPTIMIZADO PARA BIG DATA: Paginación inteligente integrada
        public List<Movimiento> ObtenerMovimientos(int idCuenta)
        {
            try
            {
                using (var context = new BancoContext())
                {
                    return context.Movimientos
                        .Where(m => m.IdCuenta == idCuenta)
                        .OrderByDescending(m => m.FechaMovimiento)
                        .AsNoTracking()
                        .Take(100) // BLINDAJE CRÍTICO: Máximo carga los últimos 100 del millón de filas para no saturar el UI
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al recuperar el extracto de movimientos: {ex.Message}");
            }
        }
    }
}
