using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Proyecto2.Entidades;

namespace Proyecto2.Datos
{
    public class ReparacionDAL
    {
        private readonly string _cadenaConexion;

        public ReparacionDAL()
        {
            _cadenaConexion = ConfigurationManager.ConnectionStrings["ConexionReparaciones"].ConnectionString;
        }

        public List<Reparacion> Listar()
        {
            List<Reparacion> lista = new List<Reparacion>();

            using (SqlConnection conn = new SqlConnection(_cadenaConexion))
            using (SqlCommand cmd = new SqlCommand("sp_Reparaciones_Listar", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Reparacion
                        {
                            ReparacionID = Convert.ToInt32(reader["ReparacionID"]),
                            EquipoID = Convert.ToInt32(reader["EquipoID"]),
                            TipoEquipo = reader["TipoEquipo"].ToString(),
                            Modelo = reader["Modelo"].ToString(),
                            FechaSolicitud = Convert.ToDateTime(reader["FechaSolicitud"]),
                            Estado = reader["Estado"].ToString()
                        });
                    }
                }
            }

            return lista;
        }

        public void Insertar(Reparacion reparacion)
        {
            using (SqlConnection conn = new SqlConnection(_cadenaConexion))
            using (SqlCommand cmd = new SqlCommand("sp_Reparaciones_Insertar", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@EquipoID", SqlDbType.Int).Value = reparacion.EquipoID;
                cmd.Parameters.Add("@FechaSolicitud", SqlDbType.DateTime).Value = reparacion.FechaSolicitud;
                cmd.Parameters.Add("@Estado", SqlDbType.VarChar, 40).Value = reparacion.Estado;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(Reparacion reparacion)
        {
            using (SqlConnection conn = new SqlConnection(_cadenaConexion))
            using (SqlCommand cmd = new SqlCommand("sp_Reparaciones_Actualizar", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ReparacionID", SqlDbType.Int).Value = reparacion.ReparacionID;
                cmd.Parameters.Add("@EquipoID", SqlDbType.Int).Value = reparacion.EquipoID;
                cmd.Parameters.Add("@FechaSolicitud", SqlDbType.DateTime).Value = reparacion.FechaSolicitud;
                cmd.Parameters.Add("@Estado", SqlDbType.VarChar, 40).Value = reparacion.Estado;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int reparacionID)
        {
            using (SqlConnection conn = new SqlConnection(_cadenaConexion))
            using (SqlCommand cmd = new SqlCommand("sp_Reparaciones_Eliminar", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ReparacionID", SqlDbType.Int).Value = reparacionID;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
