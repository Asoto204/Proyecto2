using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Proyecto2.Entidades;

namespace Proyecto2.Datos
{
    public class TecnicoDAL
    {
        private readonly string _cadenaConexion;

        public TecnicoDAL()
        {
            _cadenaConexion = ConfigurationManager.ConnectionStrings["ConexionReparaciones"].ConnectionString;
        }

        public List<Tecnico> Listar()
        {
            List<Tecnico> lista = new List<Tecnico>();

            using (SqlConnection conn = new SqlConnection(_cadenaConexion))
            using (SqlCommand cmd = new SqlCommand("sp_Tecnicos_Listar", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Tecnico
                        {
                            TecnicoID = Convert.ToInt32(reader["TecnicoID"]),
                            Nombre = reader["Nombre"].ToString(),
                            Especialidad = reader["Especialidad"].ToString()
                        });
                    }
                }
            }

            return lista;
        }

        public void Insertar(Tecnico tecnico)
        {
            using (SqlConnection conn = new SqlConnection(_cadenaConexion))
            using (SqlCommand cmd = new SqlCommand("sp_Tecnicos_Insertar", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = tecnico.Nombre;
                cmd.Parameters.Add("@Especialidad", SqlDbType.VarChar, 100).Value = tecnico.Especialidad;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(Tecnico tecnico)
        {
            using (SqlConnection conn = new SqlConnection(_cadenaConexion))
            using (SqlCommand cmd = new SqlCommand("sp_Tecnicos_Actualizar", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@TecnicoID", SqlDbType.Int).Value = tecnico.TecnicoID;
                cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = tecnico.Nombre;
                cmd.Parameters.Add("@Especialidad", SqlDbType.VarChar, 100).Value = tecnico.Especialidad;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int tecnicoID)
        {
            using (SqlConnection conn = new SqlConnection(_cadenaConexion))
            using (SqlCommand cmd = new SqlCommand("sp_Tecnicos_Eliminar", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@TecnicoID", SqlDbType.Int).Value = tecnicoID;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
