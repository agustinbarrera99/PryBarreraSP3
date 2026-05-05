using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace PryBarreraSP3
{
    // ─── Modelos ────────────────────────────────────────────────────────────────

    public class Maquina
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int CapacidadInyeccion { get; set; }

        // Para mostrar en ComboBox
        public override string ToString()
        {
            return $"{Nombre}  ({CapacidadInyeccion} m³/h)";
        }
    }

    public class OrdenProduccion
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public int MaquinaId { get; set; }
        public string NombreMaquina { get; set; }
        public int HorasTrabajo { get; set; }
    }

    // ─── Acceso a datos ─────────────────────────────────────────────────────────

    public static class Database
    {
        private static readonly string ConnectionString =
            @"Server=.;Database=TodoPlast;Trusted_Connection=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        // ── Máquinas ────────────────────────────────────────────────────────────

        public static void InsertarMaquina(string nombre, int capacidad)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = "INSERT INTO Maquinas (Nombre, CapacidadInyeccion) VALUES (@nombre, @cap)";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    cmd.Parameters.AddWithValue("@cap", capacidad);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static List<Maquina> ObtenerMaquinas()
        {
            var lista = new List<Maquina>();
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = "SELECT Id, Nombre, CapacidadInyeccion FROM Maquinas ORDER BY Nombre";
                using (var cmd = new SqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Maquina
                        {
                            Id = reader.GetInt32(0),
                            Nombre = reader.GetString(1),
                            CapacidadInyeccion = reader.GetInt32(2)
                        });
                    }
                }
            }
            return lista;
        }

        public static bool EliminarMaquina(int id)
        {
            using (var conn = GetConnection())
            {
                conn.Open();

                // Verificar que no tenga órdenes asociadas antes de eliminar
                string sqlCheck = "SELECT COUNT(*) FROM OrdenesProducccion WHERE MaquinaId = @id";
                using (var cmdCheck = new SqlCommand(sqlCheck, conn))
                {
                    cmdCheck.Parameters.AddWithValue("@id", id);
                    int cantidad = (int)cmdCheck.ExecuteScalar();
                    if (cantidad > 0)
                        return false; // No se puede eliminar, tiene órdenes
                }

                string sql = "DELETE FROM Maquinas WHERE Id = @id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
            return true;
        }

        // ── Órdenes de producción ───────────────────────────────────────────────

        public static void InsertarOrden(string descripcion, int maquinaId, int horas)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO OrdenesProducccion (Descripcion, MaquinaId, HorasTrabajo)
                               VALUES (@desc, @maqId, @horas)";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@desc", descripcion);
                    cmd.Parameters.AddWithValue("@maqId", maquinaId);
                    cmd.Parameters.AddWithValue("@horas", horas);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static List<OrdenProduccion> ObtenerOrdenes()
        {
            var lista = new List<OrdenProduccion>();
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"SELECT o.Id, o.Descripcion, o.MaquinaId, m.Nombre, o.HorasTrabajo
                               FROM OrdenesProducccion o
                               INNER JOIN Maquinas m ON o.MaquinaId = m.Id
                               ORDER BY o.Id";
                using (var cmd = new SqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new OrdenProduccion
                        {
                            Id = reader.GetInt32(0),
                            Descripcion = reader.GetString(1),
                            MaquinaId = reader.GetInt32(2),
                            NombreMaquina = reader.GetString(3),
                            HorasTrabajo = reader.GetInt32(4)
                        });
                    }
                }
            }
            return lista;
        }

        public static List<OrdenProduccion> ObtenerOrdenesPorMaquina(int maquinaId)
        {
            var lista = new List<OrdenProduccion>();
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"SELECT o.Id, o.Descripcion, o.MaquinaId, m.Nombre, o.HorasTrabajo
                               FROM OrdenesProducccion o
                               INNER JOIN Maquinas m ON o.MaquinaId = m.Id
                               WHERE o.MaquinaId = @maqId
                               ORDER BY o.Id";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@maqId", maquinaId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new OrdenProduccion
                            {
                                Id = reader.GetInt32(0),
                                Descripcion = reader.GetString(1),
                                MaquinaId = reader.GetInt32(2),
                                NombreMaquina = reader.GetString(3),
                                HorasTrabajo = reader.GetInt32(4)
                            });
                        }
                    }
                }
            }
            return lista;
        }

        public static int ObtenerTotalHorasPorMaquina(int maquinaId)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string sql = @"SELECT ISNULL(SUM(HorasTrabajo), 0)
                               FROM OrdenesProducccion
                               WHERE MaquinaId = @maqId";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@maqId", maquinaId);
                    return (int)cmd.ExecuteScalar();
                }
            }
        }
    }
}