using System;
using MySql.Data.MySqlClient;

namespace examen
{
    internal class Conexion
    {
        private MySqlConnection conn;

        public Conexion()
        {
            string cadenaConexion = "Server=localhost;Database=examen;Uid=root;Pwd=;";
            conn = new MySqlConnection(cadenaConexion);
        }

        public void Abrir()
        {
            try
            {
                if (conn.State == System.Data.ConnectionState.Closed)
                {
                    conn.Open();
                    Console.WriteLine("✅ Conexión abierta correctamente.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Error al abrir la conexión: " + ex.Message);
            }
        }

        public void Cerrar()
        {
            try
            {
                if (conn.State == System.Data.ConnectionState.Open)
                {
                    conn.Close();
                    Console.WriteLine("🔒 Conexión cerrada correctamente.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Error al cerrar la conexión: " + ex.Message);
            }
        }

        public MySqlConnection ObtenerConexion()
        {
            return conn;
        }
    }
}
