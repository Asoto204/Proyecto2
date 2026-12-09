using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Proyecto2.Entidades;

namespace Proyecto2.Datos
{
    public class AsignacionDAL
    {
        private readonly string _cadenaConexion;

        public AsignacionDAL()
        {
            _cadenaConexion = ConfigurationManager.ConnectionStrings["ConexionReparaciones"].ConnectionString;
        }

        public List<Asignacion> Listar()
        {
            List<Asignacion> lista = new List<Asignacion>();

            using (SqlConnection conn = new SqlConnection(_cadenaConexion))
            using (SqlCommand cmd = new SqlCommand("sp_Asignaciones_Listar", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Asignacion
                        {
                            AsignacionID = Convert.ToInt32(reader["AsignacionID"]),
                            ReparacionID = Convert.ToInt32(reader["ReparacionID"]),
                            TecnicoID = Convert.ToInt32(reader["TecnicoID"]),
                            NombreTecnico = reader["NombreTecnico"].ToString(),
                            Especialidad = reader["Especialidad"].ToString(),
                            FechaAsignacion = Convert.ToDateTime(reader["FechaAsignacion"])
                        });
                    }
                }
            }

            return lista;
        }

        public void Insertar(Asignacion asignacion)
        {
            using (SqlConnection conn = new SqlConnection(_cadenaConexion))
            using (SqlCommand cmd = new SqlCommand("sp_Asignaciones_Insertar", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ReparacionID", SqlDbType.Int).Value = asignacion.ReparacionID;
                cmd.Parameters.Add("@TecnicoID", SqlDbType.Int).Value = asignacion.TecnicoID;
                cmd.Parameters.Add("@FechaAsignacion", SqlDbType.DateTime).Value = asignacion.FechaAsignacion;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(Asignacion asignacion)
        {
            using (SqlConnection conn = new SqlConnection(_cadenaConexion))
            using (SqlCommand cmd = new SqlCommand("sp_Asignaciones_Actualizar", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@AsignacionID", SqlDbType.Int).Value = asignacion.AsignacionID;
                cmd.Parameters.Add("@ReparacionID", SqlDbType.Int).Value = asignacion.ReparacionID;
                cmd.Parameters.Add("@TecnicoID", SqlDbType.Int).Value = asignacion.TecnicoID;
                cmd.Parameters.Add("@FechaAsignacion", SqlDbType.DateTime).Value = asignacion.FechaAsignacion;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int asignacionID)
        {
            using (SqlConnection conn = new SqlConnection(_cadenaConexion))
            using (SqlCommand cmd = new SqlCommand("sp_Asignaciones_Eliminar", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@AsignacionID", SqlDbType.Int).Value = asignacionID;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
