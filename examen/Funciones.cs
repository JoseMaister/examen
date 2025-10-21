using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace examen
{
    public static class Funciones
    {
        public static List<Persona> ObtenerPersonas()
        {
            List<Persona> lista = new List<Persona>();
            Conexion c = new Conexion();
            c.Abrir();

            string query = "SELECT id, nombre, apellido FROM persona";
            MySqlCommand cmd = new MySqlCommand(query, c.ObtenerConexion());
            MySqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Persona
                {
                    PersonaID = reader.GetInt32("id"),
                    Nombre = reader.GetString("nombre"),
                    Apellido = reader.GetString("apellido")
                });
            }
            reader.Close();
            c.Cerrar();
            return lista;
        }


        public static bool AgregarPersona(string nombre, string apellido)
        {
            Conexion c = new Conexion();
            c.Abrir();

            string check = "SELECT COUNT(*) FROM persona WHERE nombre=@nombre AND apellido=@apellido";
            MySqlCommand cmdCheck = new MySqlCommand(check, c.ObtenerConexion());
            cmdCheck.Parameters.AddWithValue("@nombre", nombre);
            cmdCheck.Parameters.AddWithValue("@apellido", apellido);
            long count = (long)cmdCheck.ExecuteScalar();
            if (count > 0)
            {
                c.Cerrar();
                return false;
            }

            string insert = "INSERT INTO persona (nombre, apellido) VALUES (@nombre, @apellido)";
            MySqlCommand cmdInsert = new MySqlCommand(insert, c.ObtenerConexion());
            cmdInsert.Parameters.AddWithValue("@nombre", nombre);
            cmdInsert.Parameters.AddWithValue("@apellido", apellido);
            cmdInsert.ExecuteNonQuery();

            c.Cerrar();
            return true;
        }

        public static List<Coche> ObtenerCoches()
        {
            List<Coche> lista = new List<Coche>();
            Conexion c = new Conexion();
            c.Abrir();

            string query = @"SELECT co.id AS CocheID, co.marca, co.modelo, co.vin,
                            pc.persona_id, CONCAT(p.nombre,' ',p.apellido) AS Propietario
                     FROM coche co
                     LEFT JOIN propietario_coche pc ON co.id = pc.coche_id
                     LEFT JOIN persona p ON pc.persona_id = p.id";

            MySqlCommand cmd = new MySqlCommand(query, c.ObtenerConexion());
            MySqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Coche
                {
                    CocheID = reader.GetInt32("CocheID"),
                    Modelo = reader.GetString("modelo"),
                    Marca = reader.GetString("marca"),
                    VIN = reader.GetString("vin"),
                    PersonaID = reader.IsDBNull(reader.GetOrdinal("persona_id")) ? 0 : reader.GetInt32("persona_id"),
                    Propietario = reader.IsDBNull(reader.GetOrdinal("Propietario")) ? "" : reader.GetString("Propietario")
                });
            }

            reader.Close();
            c.Cerrar();
            return lista;
        }

        public static bool AgregarCoche(string marca, string modelo, string vin, int personaId)
        {
            Conexion c = new Conexion();
            c.Abrir();

            
            string check = "SELECT COUNT(*) FROM coche WHERE vin=@vin";
            MySqlCommand cmdCheck = new MySqlCommand(check, c.ObtenerConexion());
            cmdCheck.Parameters.AddWithValue("@vin", vin);
            long count = (long)cmdCheck.ExecuteScalar();
            if (count > 0)
            {
                c.Cerrar();
                return false;
            }

            string insert = "INSERT INTO coche (marca, modelo, vin) VALUES (@marca, @modelo, @vin)";
            MySqlCommand cmdInsert = new MySqlCommand(insert, c.ObtenerConexion());
            cmdInsert.Parameters.AddWithValue("@marca", marca);
            cmdInsert.Parameters.AddWithValue("@modelo", modelo);
            cmdInsert.Parameters.AddWithValue("@vin", vin);
            cmdInsert.ExecuteNonQuery();

            
            long cocheId = cmdInsert.LastInsertedId;

            
            string asignar = "INSERT INTO propietario_coche (persona_id, coche_id) VALUES (@personaId, @cocheId)";
            MySqlCommand cmdAsignar = new MySqlCommand(asignar, c.ObtenerConexion());
            cmdAsignar.Parameters.AddWithValue("@personaId", personaId);
            cmdAsignar.Parameters.AddWithValue("@cocheId", cocheId);
            cmdAsignar.ExecuteNonQuery();

            c.Cerrar();
            return true;
        }

    }
}
