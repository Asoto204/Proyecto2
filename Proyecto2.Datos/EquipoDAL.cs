using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Proyecto2.Entidades;

namespace Proyecto2.Datos
{
    public class EquipoDAL
    {
        private readonly string _cadenaConexion;

        public EquipoDAL()
        {
            _cadenaConexion = ConfigurationManager.ConnectionStrings["ConexionReparaciones"].ConnectionString;
        }

        public List<Equipo> Listar()
        {
            List<Equipo> lista = new List<Equipo>();

            using (SqlConnection conn = new SqlConnection(_cadenaConexion))
            using (SqlCommand cmd = new SqlCommand("sp_Equipos_Listar", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Equipo
                        {
                            EquipoID = Convert.ToInt32(reader["EquipoID"]),
                            TipoEquipo = reader["TipoEquipo"].ToString(),
                            Modelo = reader["Modelo"].ToString(),
                            UsuarioID = Convert.ToInt32(reader["UsuarioID"]),
                            NombreUsuario = reader["NombreUsuario"].ToString()
                        });
                    }
                }
            }

            return lista;
        }

        public void Insertar(Equipo equipo)
        {
            using (SqlConnection conn = new SqlConnection(_cadenaConexion))
            using (SqlCommand cmd = new SqlCommand("sp_Equipos_Insertar", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@TipoEquipo", SqlDbType.VarChar, 80).Value = equipo.TipoEquipo;
                cmd.Parameters.Add("@Modelo", SqlDbType.VarChar, 100).Value = equipo.Modelo;
                cmd.Parameters.Add("@UsuarioID", SqlDbType.Int).Value = equipo.UsuarioID;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(Equipo equipo)
        {
            using (SqlConnection conn = new SqlConnection(_cadenaConexion))
            using (SqlCommand cmd = new SqlCommand("sp_Equipos_Actualizar", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@EquipoID", SqlDbType.Int).Value = equipo.EquipoID;
                cmd.Parameters.Add("@TipoEquipo", SqlDbType.VarChar, 80).Value = equipo.TipoEquipo;
                cmd.Parameters.Add("@Modelo", SqlDbType.VarChar, 100).Value = equipo.Modelo;
                cmd.Parameters.Add("@UsuarioID", SqlDbType.Int).Value = equipo.UsuarioID;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int equipoID)
        {
            using (SqlConnection conn = new SqlConnection(_cadenaConexion))
            using (SqlCommand cmd = new SqlCommand("sp_Equipos_Eliminar", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@EquipoID", SqlDbType.Int).Value = equipoID;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
