using Microsoft.EntityFrameworkCore;
using SISTEMA_BANCARIO.Big_Dat.Data;
using SISTEMA_BANCARIO.Big_Dat.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SISTEMA_BANCARIO.Big_Dat.Servicios
{
    public class ClienteService
    {
        public List<Cliente> ObtenerTodos()
        {
            try
            {
                using (var context = new BancoContext())
                {
                    return context.Clientes
                                  .AsNoTracking()
                                  .OrderByDescending(c => c.IdCliente)
                                  .ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener clientes: {ex.Message}");
            }
        }

        public Cliente ObtenerPorId(int id)
        {
            try
            {
                using (var context = new BancoContext())
                {
                    return context.Clientes
                                  .AsNoTracking()
                                  .FirstOrDefault(c => c.IdCliente == id);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al buscar cliente: {ex.Message}");
            }
        }

        public void Agregar(Cliente cliente)
        {
            try
            {
                using (var context = new BancoContext())
                {
                    context.Database.ExecuteSqlRaw(
                        "EXEC SP_CrearCliente @Cedula={0}, @Nombre={1}, @Apellido={2}, @Telefono={3}",
                        cliente.Cedula,
                        cliente.Nombre,
                        cliente.Apellido,
                        cliente.Telefono
                    );
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al crear cliente: {ex.Message}");
            }
        }

        public void Actualizar(Cliente cliente)
        {
            try
            {
                using (var context = new BancoContext())
                {
                    context.Clientes.Update(cliente);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al actualizar cliente: {ex.Message}");
            }
        }

        public void Eliminar(int id)
        {
            try
            {
                using (var context = new BancoContext())
                {
                    var cliente = context.Clientes.Find(id);

                    if (cliente == null)
                        throw new Exception("Cliente no encontrado.");

                    context.Clientes.Remove(cliente);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al eliminar cliente: {ex.Message}");
            }
        }


        public List<Cuenta> ObtenerPorCliente(int idCliente)
        {
            try
            {
                using (var context = new BancoContext())
                {
                    return context.Cuentas
                        .AsNoTracking()
                        .Where(c => c.IdCliente == idCliente)
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener las cuentas del cliente: {ex.Message}");
            }
        }

        public void RegistrarDeposito(int idCuenta, decimal monto)
        {
            try
            {
                if (monto <= 0)
                    throw new Exception("El monto del depósito debe ser mayor a cero.");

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

        public void RegistrarTransferencia(int cuentaOrigen, int cuentaDestino, decimal monto)
        {
            try
            {
                if (monto <= 0)
                    throw new Exception("El monto a transferir debe ser mayor a cero.");

                if (cuentaOrigen == cuentaDestino)
                    throw new Exception("La cuenta de origen no puede ser igual a la de destino.");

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
                throw new Exception($"Error en la transacción bancaria: {ex.Message}");
            }
        }
    }
}

