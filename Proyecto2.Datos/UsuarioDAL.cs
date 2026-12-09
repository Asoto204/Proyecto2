using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Proyecto2.Entidades;

namespace Proyecto2.Datos
{
    public class UsuarioDAL
    {
        private readonly string _cadenaConexion;

        public UsuarioDAL()
        {
            _cadenaConexion = ConfigurationManager.ConnectionStrings["ConexionReparaciones"].ConnectionString;
        }

        public Usuario ObtenerPorCorreo(string correoElectronico)
        {
            using (SqlConnection conn = new SqlConnection(_cadenaConexion))
            {
                using (SqlCommand cmd = new SqlCommand("sp_Usuarios_ObtenerPorCorreo", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@CorreoElectronico", SqlDbType.VarChar, 150).Value = correoElectronico;

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Usuario
                            {
                                UsuarioID = reader["UsuarioID"] != DBNull.Value ? Convert.ToInt32(reader["UsuarioID"]) : 0,
                                Nombre = reader["Nombre"] != DBNull.Value ? reader["Nombre"].ToString() : string.Empty,
                                CorreoElectronico = reader["CorreoElectronico"] != DBNull.Value ? reader["CorreoElectronico"].ToString() : string.Empty,
                                Telefono = reader["Telefono"] != DBNull.Value ? reader["Telefono"].ToString() : string.Empty,
                                ClaveHash = reader["ClaveHash"] != DBNull.Value ? reader["ClaveHash"].ToString() : string.Empty,
                                Activo = reader["Activo"] != DBNull.Value && Convert.ToBoolean(reader["Activo"]),
                                Rol = reader["Rol"] != DBNull.Value ? reader["Rol"].ToString() : Usuario.RolUsuario
                            };
                        }
                    }
                }
            }

            return null;
        }
    }
}
