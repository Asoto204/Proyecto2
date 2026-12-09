using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Proyecto2.Entidades;

namespace Proyecto2.Datos
{
    public class DetalleReparacionDAL
    {
        private readonly string _cadenaConexion;

        public DetalleReparacionDAL()
        {
            _cadenaConexion = ConfigurationManager.ConnectionStrings["ConexionReparaciones"].ConnectionString;
        }

        public List<DetalleReparacion> Listar()
        {
            List<DetalleReparacion> lista = new List<DetalleReparacion>();

            using (SqlConnection conn = new SqlConnection(_cadenaConexion))
            using (SqlCommand cmd = new SqlCommand("sp_DetallesReparacion_Listar", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new DetalleReparacion
                        {
                            DetalleID = Convert.ToInt32(reader["DetalleID"]),
                            ReparacionID = Convert.ToInt32(reader["ReparacionID"]),
                            Descripcion = reader["Descripcion"].ToString(),
                            FechaInicio = reader["FechaInicio"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["FechaInicio"]) : null,
                            FechaFin = reader["FechaFin"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["FechaFin"]) : null
                        });
                    }
                }
            }

            return lista;
        }

        public void Insertar(DetalleReparacion detalle)
        {
            using (SqlConnection conn = new SqlConnection(_cadenaConexion))
            using (SqlCommand cmd = new SqlCommand("sp_DetallesReparacion_Insertar", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ReparacionID", SqlDbType.Int).Value = detalle.ReparacionID;
                cmd.Parameters.Add("@Descripcion", SqlDbType.VarChar, 500).Value = detalle.Descripcion;
                cmd.Parameters.Add("@FechaInicio", SqlDbType.DateTime).Value = (object)detalle.FechaInicio ?? DBNull.Value;
                cmd.Parameters.Add("@FechaFin", SqlDbType.DateTime).Value = (object)detalle.FechaFin ?? DBNull.Value;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(DetalleReparacion detalle)
        {
            using (SqlConnection conn = new SqlConnection(_cadenaConexion))
            using (SqlCommand cmd = new SqlCommand("sp_DetallesReparacion_Actualizar", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@DetalleID", SqlDbType.Int).Value = detalle.DetalleID;
                cmd.Parameters.Add("@ReparacionID", SqlDbType.Int).Value = detalle.ReparacionID;
                cmd.Parameters.Add("@Descripcion", SqlDbType.VarChar, 500).Value = detalle.Descripcion;
                cmd.Parameters.Add("@FechaInicio", SqlDbType.DateTime).Value = (object)detalle.FechaInicio ?? DBNull.Value;
                cmd.Parameters.Add("@FechaFin", SqlDbType.DateTime).Value = (object)detalle.FechaFin ?? DBNull.Value;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int detalleID)
        {
            using (SqlConnection conn = new SqlConnection(_cadenaConexion))
            using (SqlCommand cmd = new SqlCommand("sp_DetallesReparacion_Eliminar", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@DetalleID", SqlDbType.Int).Value = detalleID;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
