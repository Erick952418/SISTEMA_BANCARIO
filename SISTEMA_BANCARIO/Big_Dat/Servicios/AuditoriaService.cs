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
    public class AuditoriaService
    {
        // BLINDADO PARA BIG DATA: Pone un techo defensivo al histórico global
        public List<Auditoria> ObtenerTodas()
        {
            try
            {
                using (var context = new BancoContext())
                {
                    return context.Auditorias
                        .AsNoTracking()
                        .OrderByDescending(a => a.IdAuditoria) // Ordenación ultra veloz por PK
                        .Take(100) // Muestra solo el rastro más reciente en la UI
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error de infraestructura al cargar el registro histórico: {ex.Message}");
            }
        }

        public Auditoria ObtenerPorId(long id)
        {
            try
            {
                if (id <= 0)
                    throw new ArgumentException("El código de auditoría proporcionado no es válido.");

                using (var context = new BancoContext())
                {
                    return context.Auditorias
                        .AsNoTracking()
                        .FirstOrDefault(a => a.IdAuditoria == id);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al buscar el registro de auditoría: {ex.Message}");
            }
        }

        // OPTIMIZADO: Acota la búsqueda de cadenas de texto para evitar congelar el sistema
        public List<Auditoria> ObtenerPorUsuario(string usuario)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(usuario))
                    return new List<Auditoria>();

                using (var context = new BancoContext())
                {
                    return context.Auditorias
                        .Where(a => a.UsuarioSistema.Contains(usuario))
                        .AsNoTracking()
                        .OrderByDescending(a => a.Fecha)
                        .Take(250) // BLINDAJE: Evita colapsar la RAM si el usuario tiene miles de registros
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al filtrar auditorías por credencial de usuario: {ex.Message}");
            }
        }

        // OPTIMIZADO: Filtro indexado y controlado por tabla
        public List<Auditoria> ObtenerPorTabla(string tabla)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tabla))
                    return new List<Auditoria>();

                using (var context = new BancoContext())
                {
                    return context.Auditorias
                        .Where(a => a.TablaAfectada.Contains(tabla))
                        .AsNoTracking()
                        .OrderByDescending(a => a.Fecha)
                        .Take(250) // BLINDAJE: Techo de filas en pantalla
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al rastrear operaciones sobre la tabla {tabla}: {ex.Message}");
            }
        }

        // OPTIMIZADO: Filtro controlado por tipo de operación (INSERT, UPDATE, DELETE)
        public List<Auditoria> ObtenerPorOperacion(string operacion)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(operacion))
                    return new List<Auditoria>();

                using (var context = new BancoContext())
                {
                    return context.Auditorias
                        .Where(a => a.Operacion.Contains(operacion))
                        .AsNoTracking()
                        .OrderByDescending(a => a.Fecha)
                        .Take(250)
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al filtrar acciones de tipo ({operacion}): {ex.Message}");
            }
        }

        // OPTIMIZADO: Eliminado el uso de .Date ineficiente; cambiado por rango cronológico directo
        public List<Auditoria> ObtenerOperacionesHoy()
        {
            try
            {
                DateTime inicioHoy = DateTime.Today;
                DateTime finHoy = DateTime.Today.AddDays(1).AddTicks(-1);

                using (var context = new BancoContext())
                {
                    return context.Auditorias
                        .Where(a => a.Fecha >= inicioHoy && a.Fecha <= finHoy)
                        .AsNoTracking()
                        .OrderByDescending(a => a.Fecha)
                        .Take(500) // Protege el rendimiento del grid visual
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al compilar las bitácoras generadas el día de hoy: {ex.Message}");
            }
        }

        public int TotalOperaciones()
        {
            try
            {
                using (var context = new BancoContext())
                {
                    return context.Auditorias.Count();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al calcular la volumetría de la bitácora: {ex.Message}");
            }
        }

        // OPTIMIZADO: Conteo por rango de fechas rápido
        public int TotalOperacionesHoy()
        {
            try
            {
                DateTime inicioHoy = DateTime.Today;
                DateTime finHoy = DateTime.Today.AddDays(1).AddTicks(-1);

                using (var context = new BancoContext())
                {
                    return context.Auditorias
                        .Count(a => a.Fecha >= inicioHoy && a.Fecha <= finHoy);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al procesar el conteo de eventos de hoy: {ex.Message}");
            }
        }

        public Dictionary<string, int> OperacionesPorTabla()
        {
            try
            {
                using (var context = new BancoContext())
                {
                    return context.Auditorias
                        .GroupBy(a => a.TablaAfectada)
                        .Select(g => new { Tabla = g.Key, Conteo = g.Count() }) // Mapeo intermedio optimizado para SQL
                        .ToDictionary(x => x.Tabla ?? "Desconocida", x => x.Conteo);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al procesar métricas de auditoría por tabla: {ex.Message}");
            }
        }

        public Dictionary<string, int> OperacionesPorUsuario()
        {
            try
            {
                using (var context = new BancoContext())
                {
                    return context.Auditorias
                        .GroupBy(a => a.UsuarioSistema)
                        .Select(g => new { Usuario = g.Key, Conteo = g.Count() })
                        .ToDictionary(x => x.Usuario ?? "Sistema", x => x.Conteo);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al procesar métricas de auditoría por usuario: {ex.Message}");
            }
        }

        public Dictionary<string, int> OperacionesPorTipo()
        {
            try
            {
                using (var context = new BancoContext())
                {
                    return context.Auditorias
                        .GroupBy(a => a.Operacion)
                        .Select(g => new { Operacion = g.Key, Conteo = g.Count() })
                        .ToDictionary(x => x.Operacion ?? "Otros", x => x.Conteo);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al agrupar logs por tipo de DML: {ex.Message}");
            }
        }
    }
}
