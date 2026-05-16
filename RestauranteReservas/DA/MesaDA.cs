using System.Data.SqlClient;
using Model;
using System;
using System.Collections.Generic;

namespace DA
{
    public class MesaDA
    {
        private const string SelectTodos = @"
            SELECT Id, NumeroMesa, Estado, Capacidad, Seccion, PrecioPorPersona,
                   IdentificacionCliente, NombreCliente, FechaReserva, CantidadComensales, DepositoDeGarantia
            FROM Mesas";

        public List<Mesa> ObtenerTodas()
        {
            var lista = new List<Mesa>();
            using var conn = Conexion.ObtenerConexion();
            conn.Open();
            using var cmd = new SqlCommand(SelectTodos, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                lista.Add(Mapear(reader));
            return lista;
        }

        public List<Mesa> ObtenerPorEstado(int estado)
        {
            var lista = new List<Mesa>();
            using var conn = Conexion.ObtenerConexion();
            conn.Open();
            using var cmd = new SqlCommand(SelectTodos + " WHERE Estado = @Estado", conn);
            cmd.Parameters.AddWithValue("@Estado", estado);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                lista.Add(Mapear(reader));
            return lista;
        }

        public Mesa? ObtenerPorId(int id)
        {
            using var conn = Conexion.ObtenerConexion();
            conn.Open();
            using var cmd = new SqlCommand(SelectTodos + " WHERE Id = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            using var reader = cmd.ExecuteReader();
            return reader.Read() ? Mapear(reader) : null;
        }

        public void Agregar(Mesa mesa)
        {
            using var conn = Conexion.ObtenerConexion();
            conn.Open();
            using var cmd = new SqlCommand(@"
                INSERT INTO Mesas (NumeroMesa, Estado, Capacidad, Seccion, PrecioPorPersona)
                VALUES (@NumeroMesa, @Estado, @Capacidad, @Seccion, @PrecioPorPersona)", conn);
            cmd.Parameters.AddWithValue("@NumeroMesa", mesa.NumeroMesa);
            cmd.Parameters.AddWithValue("@Estado", 1); // Siempre Disponible al agregar
            cmd.Parameters.AddWithValue("@Capacidad", mesa.Capacidad);
            cmd.Parameters.AddWithValue("@Seccion", mesa.Seccion);
            cmd.Parameters.AddWithValue("@PrecioPorPersona", mesa.PrecioPorPersona);
            cmd.ExecuteNonQuery();
        }

        public void Actualizar(Mesa mesa)
        {
            using var conn = Conexion.ObtenerConexion();
            conn.Open();
            using var cmd = new SqlCommand(@"
                UPDATE Mesas SET
                    NumeroMesa       = @NumeroMesa,
                    Capacidad        = @Capacidad,
                    Seccion          = @Seccion,
                    PrecioPorPersona = @PrecioPorPersona
                WHERE Id = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", mesa.Id);
            cmd.Parameters.AddWithValue("@NumeroMesa", mesa.NumeroMesa);
            cmd.Parameters.AddWithValue("@Capacidad", mesa.Capacidad);
            cmd.Parameters.AddWithValue("@Seccion", mesa.Seccion);
            // Se lee siempre del parámetro para evitar bug al no modificar el campo
            cmd.Parameters.AddWithValue("@PrecioPorPersona", mesa.PrecioPorPersona);
            cmd.ExecuteNonQuery();
        }

        public void Reservar(Mesa mesa)
        {
            using var conn = Conexion.ObtenerConexion();
            conn.Open();
            using var cmd = new SqlCommand(@"
                UPDATE Mesas SET
                    Estado                 = 2,
                    IdentificacionCliente  = @IdentificacionCliente,
                    NombreCliente          = @NombreCliente,
                    FechaReserva           = @FechaReserva,
                    CantidadComensales     = @CantidadComensales,
                    DepositoDeGarantia     = @DepositoDeGarantia
                WHERE Id = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", mesa.Id);
            cmd.Parameters.AddWithValue("@IdentificacionCliente", mesa.IdentificacionCliente!);
            cmd.Parameters.AddWithValue("@NombreCliente", mesa.NombreCliente!);
            cmd.Parameters.AddWithValue("@FechaReserva", mesa.FechaReserva!);
            cmd.Parameters.AddWithValue("@CantidadComensales", mesa.CantidadComensales!);
            cmd.Parameters.AddWithValue("@DepositoDeGarantia", mesa.DepositoDeGarantia!);
            cmd.ExecuteNonQuery();
        }

        public void Liberar(int id)
        {
            using var conn = Conexion.ObtenerConexion();
            conn.Open();
            using var cmd = new SqlCommand(@"
                UPDATE Mesas SET
                    Estado                = 1,
                    IdentificacionCliente = NULL,
                    NombreCliente         = NULL,
                    FechaReserva          = NULL,
                    CantidadComensales    = NULL,
                    DepositoDeGarantia    = NULL
                WHERE Id = @Id", conn);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
        }

        private static Mesa Mapear(SqlDataReader r) => new Mesa
        {
            Id               = r.GetInt32(0),
            NumeroMesa       = r.GetInt32(1),
            Estado           = r.GetInt32(2),
            Capacidad        = r.GetInt32(3),
            Seccion          = r.GetString(4),
            PrecioPorPersona = r.GetDecimal(5),
            IdentificacionCliente = r.IsDBNull(6)  ? null : r.GetString(6),
            NombreCliente         = r.IsDBNull(7)  ? null : r.GetString(7),
            FechaReserva          = r.IsDBNull(8)  ? null : r.GetDateTime(8),
            CantidadComensales    = r.IsDBNull(9)  ? null : r.GetInt32(9),
            DepositoDeGarantia    = r.IsDBNull(10) ? null : r.GetDecimal(10)
        };
    }
}
